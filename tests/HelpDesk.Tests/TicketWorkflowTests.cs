using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Xunit;

namespace HelpDesk.Tests;

public sealed class TicketWorkflowTests : IDisposable
{
    private readonly TemporaryTicketDatabase db = new();

    public void Dispose() => db.Dispose();

    private async Task<Guid> Create()
    {
        using var host = db.CreateFactory();
        using var client = host.CreateClient();
        using var response = await client.PostAsJsonAsync("/tickets",
            new { title = "Offline", description = "Lab network down", category = "Network" });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }

    private async Task Change(Guid id, string action, string value,
        HttpStatusCode expected = HttpStatusCode.NoContent, string? role = "Technician",
        string environment = "Development")
    {
        using var factory = db.CreateFactory();
        using var host = factory.WithWebHostBuilder(b =>
        {
            b.UseEnvironment(environment);
            if (role != null) b.UseSetting("HelpDesk:DemoRole", role);
        });
        using var client = host.CreateClient();
        using var response = await client.PutAsJsonAsync($"/tickets/{id}/{action}",
            new { value, role = "Manager" }); // Client-supplied privileges must be ignored.
        Assert.Equal(expected, response.StatusCode);
    }

    private async Task Check(Guid id, string status, string? technician)
    {
        using var host = db.CreateFactory();
        using var client = host.CreateClient();
        var result = await client.GetFromJsonAsync<JsonElement>($"/tickets/{id}");
        Assert.Equal(status, result.GetProperty("status").GetString());
        Assert.Equal(technician, result.GetProperty("assigneeId").GetString());
    }

    [Fact]
    public async Task AssignedTicketFollowsWorkflowAcrossRestarts()
    {
        var id = await Create();
        await Change(id, "assignment", "tech-01");
        await Check(id, "Open", "tech-01");
        await Change(id, "status", "In Progress");
        await Check(id, "In Progress", "tech-01");
        await Change(id, "status", "Resolved");
        await Check(id, "Resolved", "tech-01");
        await Change(id, "status", "Closed", role: "Manager");
        await Change(id, "status", "In Progress", HttpStatusCode.Conflict);
        await Change(id, "assignment", "tech-02", HttpStatusCode.Conflict);
        await Check(id, "Closed", "tech-01");
    }

    [Fact]
    public async Task RequesterCannotCloseResolvedTicket()
    {
        var id = await Create();
        await Change(id, "assignment", "tech-02", role: "Manager");
        await Change(id, "status", "In Progress");
        await Change(id, "status", "Resolved");
        await Change(id, "status", "Closed", HttpStatusCode.Forbidden, "Requester");
        await Check(id, "Resolved", "tech-02");
    }

    [Fact]
    public async Task InvalidChangesPreserveOpenTicket()
    {
        var id = await Create();
        await Change(id, "assignment", "tech-01", HttpStatusCode.Forbidden, null);
        await Change(id, "assignment", "tech-01", HttpStatusCode.Forbidden, "Other");
        await Change(id, "assignment", "tech-01", HttpStatusCode.Forbidden, "Manager", "Production");
        await Change(id, "assignment", " ", HttpStatusCode.BadRequest);
        await Change(id, "assignment", "tech-03", HttpStatusCode.BadRequest);
        await Change(id, "status", "In Progress", HttpStatusCode.Conflict);
        await Change(Guid.NewGuid(), "assignment", "tech-01", HttpStatusCode.NotFound);
        await Check(id, "Open", null);
        await Change(id, "assignment", "tech-01");
        await Change(id, "status", "Closed", HttpStatusCode.Conflict);
        await Change(id, "status", "Open", HttpStatusCode.Conflict);
        await Check(id, "Open", "tech-01");
    }
}
