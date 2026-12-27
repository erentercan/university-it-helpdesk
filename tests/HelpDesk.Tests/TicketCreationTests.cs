using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace HelpDesk.Tests;

public class TicketCreationTests
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public TicketCreationTests(
        WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task ValidTicket_ReturnsCreated()
    {
        var ticket = new
        {
            Title = "Wi-Fi not working",
            Description = "Cannot connect to campus Wi-Fi",
            Category = "Network"
        };

        var response = await _client.PostAsJsonAsync(
            "/tickets", ticket);

        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);
    }

    [Fact]
    public async Task EmptyTitle_ReturnsBadRequest()
    {
        var ticket = new
        {
            Title = "",
            Description = "Campus Wi-Fi is not working",
            Category = "Network"
        };

        var response = await _client.PostAsJsonAsync(
            "/tickets", ticket);

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }
}
