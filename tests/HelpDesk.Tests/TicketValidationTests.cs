using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace HelpDesk.Tests;

public class TicketValidationTests
{
    [Theory]
    [InlineData("", "Network")]
    [InlineData("   ", "Network")]
    [InlineData("Cannot connect to campus Wi-Fi", "Unknown")]
    public async Task InvalidDescriptionOrCategory_ReturnsBadRequest(
        string description,
        string category)
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync(
            "/tickets",
            new
            {
                Title = "Wi-Fi not working",
                Description = description,
                Category = category
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
