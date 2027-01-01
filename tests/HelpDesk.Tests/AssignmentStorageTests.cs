using System.Net;
using HelpDesk.Web.Data;
using HelpDesk.Web.Models;
using Microsoft.Data.Sqlite;
using Xunit;

namespace HelpDesk.Tests;

public sealed class AssignmentStorageTests
{
    [Theory]
    [InlineData("", "Open", "In Progress")]
    [InlineData("  ", "In Progress", "Resolved")]
    [InlineData("tech-03", "Resolved", "Closed")]
    public void InvalidStoredAssigneeCannotAdvance(string assignee, string status, string target)
    {
        using var db = new TemporaryTicketDatabase();
        var repository = new TicketRepository(db.DatabasePath);
        var id = Guid.NewGuid();
        // Seed inconsistent data directly. Normal assignment already rejects these IDs.
        repository.Add(new Ticket(id, "Printer", "Offline", "Hardware", status,
            DateTimeOffset.UtcNow, null, assignee));

        var result = new TicketWorkflow(repository).Move(id, "Technician", target);

        Assert.Equal(HttpStatusCode.Conflict, result);
        var saved = new TicketRepository(db.DatabasePath).FindById(id);
        Assert.NotNull(saved);
        Assert.Equal(status, saved.Status);
        Assert.Equal(assignee, saved.AssigneeId);
    }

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

    [Fact]
    public void AssignmentAndStatusAreConsistentAcrossDetailListAndDashboardCounts()
    {
        using var db = new TemporaryTicketDatabase();
        var id = Guid.NewGuid();
        var repository = new TicketRepository(db.DatabasePath);
        repository.Add(new Ticket(id, "Printer", "Offline", "Hardware", "Open",
            DateTimeOffset.UtcNow, "student-01"));
        var workflow = new TicketWorkflow(repository);

        Assert.Null(Assert.Single(repository.List()).AssigneeId);
        Assert.Equal(HttpStatusCode.NoContent, workflow.Assign(id, "Technician", "tech-01"));

        void Check(string status)
        {
            var reopened = new TicketRepository(db.DatabasePath);
            var detail = reopened.FindById(id);
            Assert.NotNull(detail);
            Assert.Equal("tech-01", detail.AssigneeId);
            Assert.Equal(status, detail.Status);
            Assert.Equal(detail, Assert.Single(reopened.List("Hardware", status)));
            Assert.Empty(reopened.List("Network", status));
            Assert.Equal(1, reopened.GetStatusCounts().GetValueOrDefault(status));
            Assert.Single(reopened.GetStatusCounts());
        }

        Check("Open");
        foreach (var status in new[] { "In Progress", "Resolved", "Closed" })
        {
            Assert.Equal(HttpStatusCode.NoContent, workflow.Move(id, "Technician", status));
            Check(status);
        }
        Assert.Equal(HttpStatusCode.Conflict, workflow.Move(id, "Manager", "In Progress"));
        Check("Closed");
    }
}
