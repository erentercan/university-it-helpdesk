using System.Net;
using System.Net.Http.Json;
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
        using var database = new TemporaryTicketDatabase();
        using var factory = database.CreateFactory();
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
