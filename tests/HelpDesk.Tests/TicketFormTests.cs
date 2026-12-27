using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace HelpDesk.Tests;

public class TicketFormTests
{
    [Fact]
    public async Task CreateTicketPage_RendersRequiredFields()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/CreateTicket");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var page = await response.Content.ReadAsStringAsync();
        Assert.Contains("Create Support Ticket", page);
        Assert.Contains("name=\"Input.Title\"", page);
        Assert.Contains("name=\"Input.Description\"", page);
        Assert.Contains("name=\"Input.Category\"", page);
    }

    [Fact]
    public async Task ValidFormSubmission_ShowsSavedTicketConfirmation()
    {
        var databasePath = Path.Combine(
            Path.GetTempPath(), $"helpdesk-form-{Guid.NewGuid():N}.db");

        try
        {
            using var factory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(host =>
                    host.UseSetting("HelpDesk:DatabasePath", databasePath));

            using var client = factory.CreateClient(
                new WebApplicationFactoryClientOptions
                {
                    AllowAutoRedirect = false
                });

            // Reading the form also establishes the antiforgery cookie.
            using var formResponse = await client.GetAsync("/CreateTicket");
            Assert.Equal(HttpStatusCode.OK, formResponse.StatusCode);

            var html = await formResponse.Content.ReadAsStringAsync();
            var inputTag = Regex.Match(
                html,
                @"<input\b[^>]*\bname=""__RequestVerificationToken""[^>]*>",
                RegexOptions.IgnoreCase);
            Assert.True(inputTag.Success, "Antiforgery token input was missing.");

            var token = Regex.Match(
                inputTag.Value,
                @"\bvalue=""([^""]+)""",
                RegexOptions.IgnoreCase);
            Assert.True(token.Success, "Antiforgery token value was missing.");

            using var submitted = await client.PostAsync(
                "/CreateTicket",
                new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["Input.Title"] = "Wi-Fi not working",
                    ["Input.Description"] = "Cannot connect to campus Wi-Fi",
                    ["Input.Category"] = "Network",
                    ["__RequestVerificationToken"] = token.Groups[1].Value
                }));

            Assert.Equal(HttpStatusCode.Redirect, submitted.StatusCode);
            Assert.NotNull(submitted.Headers.Location);

            using var confirmation = await client.GetAsync(
                submitted.Headers.Location);
            Assert.Equal(HttpStatusCode.OK, confirmation.StatusCode);

            var confirmationHtml = await confirmation.Content.ReadAsStringAsync();
            Assert.Contains("Ticket created successfully.", confirmationHtml);
            Assert.Contains("Wi-Fi not working", confirmationHtml);
            Assert.Contains("Open", confirmationHtml);
        }
        finally
        {
            foreach (var path in new[]
                     { databasePath, databasePath + "-wal", databasePath + "-shm" })
            {
                try { File.Delete(path); }
                catch (IOException) { /* A pooled connection may still hold the file. */ }
            }
        }
    }
}
