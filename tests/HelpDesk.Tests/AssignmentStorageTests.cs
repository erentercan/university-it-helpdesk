using System.Net;
using HelpDesk.Web.Data;
using Microsoft.Data.Sqlite;
using Xunit;

namespace HelpDesk.Tests;

public sealed class AssignmentStorageTests
{
    [Fact]
    public async Task ExistingTicketSurvivesUpgradeAndOnlyOneConcurrentStartWins()
    {
        using var db = new TemporaryTicketDatabase();
        var id = Guid.NewGuid();
        using (var connection = new SqliteConnection($"Data Source={db.DatabasePath};Pooling=False"))
        {
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                CREATE TABLE Tickets (Id TEXT PRIMARY KEY, Title TEXT, Description TEXT,
                    Category TEXT, Status TEXT, CreatedAtUtc TEXT, RequesterId TEXT);
                INSERT INTO Tickets VALUES ($id, 'Printer', 'Offline', 'Hardware',
                    'Open', '2026-12-27T09:00:00.0000000+00:00', 'student-01');
                """;
            command.Parameters.AddWithValue("$id", id.ToString("D"));
            command.ExecuteNonQuery();
        }

        var repository = new TicketRepository(db.DatabasePath);
        var workflow = new TicketWorkflow(repository);
        Assert.Null(repository.FindById(id)!.AssigneeId);
        Assert.Equal(HttpStatusCode.NoContent, workflow.Assign(id, "Manager", "tech-01"));
        Task<HttpStatusCode> Start() => Task.Run(() => workflow.Move(id, "Technician", "In Progress"));
        var results = await Task.WhenAll(Start(), Start());
        Assert.Contains(HttpStatusCode.NoContent, results);
        Assert.Contains(HttpStatusCode.Conflict, results);

        var ticket = new TicketRepository(db.DatabasePath).FindById(id)!;
        Assert.Equal("In Progress", ticket.Status);
        Assert.Equal("tech-01", ticket.AssigneeId);
        Assert.Equal("student-01", ticket.RequesterId);
    }
}
