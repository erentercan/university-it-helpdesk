using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace HelpDesk.Tests;

public class TicketPersistenceTests
{
    [Fact]
    public async Task CreatedTicket_CanBeReadFromAnotherApplicationInstance()
    {
        var databasePath = Path.Combine(
            Path.GetTempPath(),
            $"helpdesk-{Guid.NewGuid():N}.db");

        try
        {
            Guid ticketId;

            // The first application creates the ticket.
            using (var firstFactory = CreateFactory(databasePath))
            using (var firstClient = firstFactory.CreateClient())
            {
                using var created = await firstClient.PostAsJsonAsync(
                    "/tickets",
                    new
                    {
                        Title = "Wi-Fi not working",
                        Description = "Cannot connect to campus Wi-Fi",
                        Category = "Network"
                    });

                Assert.Equal(HttpStatusCode.Created, created.StatusCode);

                using var json = JsonDocument.Parse(
                    await created.Content.ReadAsStringAsync());
                ticketId = json.RootElement.GetProperty("id").GetGuid();
            }

            // A new app instance must retrieve the same ticket from durable storage.
            using (var secondFactory = CreateFactory(databasePath))
            using (var secondClient = secondFactory.CreateClient())
            {
                using var retrieved = await secondClient.GetAsync(
                    $"/tickets/{ticketId}");

                Assert.Equal(HttpStatusCode.OK, retrieved.StatusCode);

                using var json = JsonDocument.Parse(
                    await retrieved.Content.ReadAsStringAsync());
                Assert.Equal(
                    "Wi-Fi not working",
                    json.RootElement.GetProperty("title").GetString());
                Assert.Equal(
                    "Open",
                    json.RootElement.GetProperty("status").GetString());
            }
        }
        finally
        {
            // Best-effort cleanup of the temporary SQLite test database.
            foreach (var path in new[]
                     { databasePath, databasePath + "-wal", databasePath + "-shm" })
            {
                try { File.Delete(path); }
                catch (IOException) { /* A pooled connection may still hold the file. */ }
            }
        }
    }

    private static WebApplicationFactory<Program> CreateFactory(string databasePath)
    {
        return new WebApplicationFactory<Program>().WithWebHostBuilder(
            webHost => webHost.UseSetting("HelpDesk:DatabasePath", databasePath));
    }
}
