using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using HelpDesk.Web.Data;
using HelpDesk.Web.Models;
using Xunit;

namespace HelpDesk.Tests;

public class TicketPriorityTests
{
    [Fact]
    public async Task OlderUrgentTicketAppearsBeforeNewerNormalTicket()
    {
        using var database = new TemporaryTicketDatabase();
        using var factory = database.CreateFactory();
        using var client = factory.CreateClient();

        using var created = await client.PostAsJsonAsync("/tickets", new
        {
            title = "Campus internet outage",
            description = "Synthetic urgent request",
            category = "Network",
            priority = "Urgent"
        });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var ticket = await created.Content.ReadFromJsonAsync<JsonElement>();
        var id = ticket.GetProperty("id").GetGuid();
        var createdAt = ticket.GetProperty("createdAtUtc").GetDateTimeOffset();

        // A deterministic later timestamp makes this a change to the old sort rule.
        var repository = new TicketRepository(database.DatabasePath);
        repository.Add(new Ticket(Guid.NewGuid(), "Newer routine request", "Synthetic",
            "Network", "Open", createdAt.AddMinutes(1), null));
        repository.Add(new Ticket(Guid.NewGuid(), "Unrelated hardware request", "Synthetic",
            "Hardware", "Open", createdAt.AddMinutes(2), null));

        using var list = await client.GetAsync("/Tickets?category=Network&status=Open");
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        var html = await list.Content.ReadAsStringAsync();
        var urgentPosition = html.IndexOf("Campus internet outage", StringComparison.Ordinal);
        var normalPosition = html.IndexOf("Newer routine request", StringComparison.Ordinal);
        Assert.True(urgentPosition >= 0 && normalPosition >= 0, "Both matching tickets must be visible.");
        Assert.True(urgentPosition < normalPosition,
            "An older urgent ticket must precede a newer normal ticket.");
        Assert.DoesNotContain("Unrelated hardware request", html);
        Assert.Contains("class=\"priority-urgent\"", html);
        Assert.Contains(">Urgent<", html);

        using var detail = await client.GetAsync($"/tickets/{id}");
        Assert.Equal(HttpStatusCode.OK, detail.StatusCode);
        var saved = await detail.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Urgent", saved.GetProperty("priority").GetString());
    }

    [Fact]
    public async Task UnknownPriorityIsRejectedWithoutSaving()
    {
        using var database = new TemporaryTicketDatabase();
        using var factory = database.CreateFactory();
        using var client = factory.CreateClient();
        using var response = await client.PostAsJsonAsync("/tickets", new
        {
            title = "Invalid priority",
            description = "Synthetic request",
            category = "Network",
            priority = "Unknown"
        });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(new TicketRepository(database.DatabasePath).List());
    }

    [Fact]
    public async Task OmittedPriorityDefaultsToNormal()
    {
        using var database = new TemporaryTicketDatabase();
        using var factory = database.CreateFactory();
        using var client = factory.CreateClient();
        using var response = await client.PostAsJsonAsync("/tickets", new
        {
            title = "Routine request",
            description = "Synthetic request",
            category = "Hardware"
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var ticket = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Normal", ticket.GetProperty("priority").GetString());
    }
}
