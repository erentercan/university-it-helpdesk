using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace HelpDesk.Tests;

public class TicketCreationTests
{
    [Fact]
    public async Task ValidTicket_ReturnsCreated()
    {
        using var database = new TemporaryTicketDatabase();
        using var factory = database.CreateFactory();
        using var client = factory.CreateClient();

        var ticket = new
        {
            Title = "Wi-Fi not working",
            Description = "Cannot connect to campus Wi-Fi",
            Category = "Network"
        };

        using var response = await client.PostAsJsonAsync(
            "/tickets", ticket);

        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);
        Assert.True(File.Exists(database.DatabasePath));
    }

    [Fact]
    public async Task EmptyTitle_ReturnsBadRequest()
    {
        using var database = new TemporaryTicketDatabase();
        using var factory = database.CreateFactory();
        using var client = factory.CreateClient();

        var ticket = new
        {
            Title = "",
            Description = "Campus Wi-Fi is not working",
            Category = "Network"
        };

        using var response = await client.PostAsJsonAsync(
            "/tickets", ticket);

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }
}
