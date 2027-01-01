using System.Globalization;
using System.Net;
using HelpDesk.Web.Data;
using HelpDesk.Web.Models;
using Microsoft.Data.Sqlite;
using Xunit;

namespace HelpDesk.Tests;

public sealed class TicketTimestampOrderingTests
{
    [Fact]
    public async Task TicketList_OrdersByUtcInstantWithinPriorityAndRetainsFilters()
    {
        using var database = new TemporaryTicketDatabase();
        var repository = new TicketRepository(database.DatabasePath);

        // 10:00 +03:00 is 07:00 UTC; 09:00 +00:00 is genuinely newer.
        repository.Add(NewTicket("Older offset request",
            new DateTimeOffset(2027, 1, 1, 10, 0, 0, TimeSpan.FromHours(3))));
        repository.Add(NewTicket("Newer UTC request",
            new DateTimeOffset(2027, 1, 1, 9, 0, 0, TimeSpan.Zero)));
        repository.Add(NewTicket("Matching older urgent",
            new DateTimeOffset(2027, 1, 1, 6, 0, 0, TimeSpan.Zero),
            priority: TicketPriority.Urgent));
        repository.Add(NewTicket("Unrelated hardware urgent",
            new DateTimeOffset(2027, 1, 1, 11, 0, 0, TimeSpan.Zero),
            category: "Hardware", priority: TicketPriority.Urgent));

        using var factory = database.CreateFactory();
        using var client = factory.CreateClient();
        using var response = await client.GetAsync("/Tickets?category=Network&status=Open");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();

        var urgent = html.IndexOf("Matching older urgent", StringComparison.Ordinal);
        var newer = html.IndexOf("Newer UTC request", StringComparison.Ordinal);
        var older = html.IndexOf("Older offset request", StringComparison.Ordinal);
        Assert.True(urgent >= 0 && newer >= 0 && older >= 0);
        Assert.DoesNotContain("Unrelated hardware urgent", html);
        Assert.True(urgent < newer && urgent < older,
            "Urgent requests must still precede either Normal request.");
        Assert.True(newer < older,
            "Within one priority, the later UTC instant must be listed first.");
    }

    [Fact]
    public async Task TicketList_UsesIdTieBreakForEqualInstantsWithDifferentOffsets()
    {
        using var database = new TemporaryTicketDatabase();
        var repository = new TicketRepository(database.DatabasePath);
        var highId = Guid.Parse("ffffffff-ffff-ffff-ffff-fffffffffff1");
        var lowId = Guid.Parse("00000000-0000-0000-0000-000000000001");

        // The coincident instants must compare equally after UTC normalization.
        repository.Add(NewTicket("High ID request",
            new DateTimeOffset(2027, 1, 1, 9, 0, 0, TimeSpan.Zero), id: highId));
        repository.Add(NewTicket("Low ID request",
            new DateTimeOffset(2027, 1, 1, 12, 0, 0, TimeSpan.FromHours(3)), id: lowId));

        using var factory = database.CreateFactory();
        using var client = factory.CreateClient();
        using var response = await client.GetAsync("/Tickets?category=Network&status=Open");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        var high = html.IndexOf("High ID request", StringComparison.Ordinal);
        var low = html.IndexOf("Low ID request", StringComparison.Ordinal);
        Assert.True(high >= 0 && low >= 0);
        Assert.True(high < low, "Equal UTC timestamps must retain descending ID tie-break.");
    }

    [Fact]
    public void NewWrite_PersistsCanonicalUtcWithoutLosingSubMillisecondPrecision()
    {
        using var database = new TemporaryTicketDatabase();
        var timestamp = new DateTimeOffset(2027, 1, 1, 12, 30, 0, TimeSpan.FromHours(3))
            .AddTicks(1234567);
        var ticket = NewTicket("Precise offset request", timestamp);
        new TicketRepository(database.DatabasePath).Add(ticket);

        var saved = new TicketRepository(database.DatabasePath).FindById(ticket.Id);
        Assert.NotNull(saved);
        Assert.Equal(timestamp.UtcTicks, saved.CreatedAtUtc.UtcTicks);
        Assert.Equal(TimeSpan.Zero, saved.CreatedAtUtc.Offset);

        using var connection = new SqliteConnection(
            $"Data Source={database.DatabasePath};Pooling=False");
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT CreatedAtUtc FROM Tickets WHERE Id = $id";
        command.Parameters.AddWithValue("$id", ticket.Id.ToString("D"));
        Assert.Equal(timestamp.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture),
            Assert.IsType<string>(command.ExecuteScalar()));
    }

    private static Ticket NewTicket(string title, DateTimeOffset timestamp,
        Guid? id = null, string category = "Network", string priority = TicketPriority.Normal)
        => new(id ?? Guid.NewGuid(), title, "Synthetic test only", category, "Open",
            timestamp, null, Priority: priority);
}
