using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace HelpDesk.Tests;

public sealed class TicketDatabaseIsolationTests
{
    [Fact]
    public async Task IndependentHosts_UseSeparateDatabases_AndCleanUp()
    {
        string firstPath;
        string secondPath;

        using (var firstDatabase = new TemporaryTicketDatabase())
        using (var secondDatabase = new TemporaryTicketDatabase())
        {
            firstPath = firstDatabase.DatabasePath;
            secondPath = secondDatabase.DatabasePath;
            Assert.NotEqual(firstPath, secondPath);

            using var firstFactory = firstDatabase.CreateFactory();
            using var firstClient = firstFactory.CreateClient();
            using var secondFactory = secondDatabase.CreateFactory();
            using var secondClient = secondFactory.CreateClient();

            using var created = await firstClient.PostAsJsonAsync(
                "/tickets", new
                {
                    Title = "Test-only ticket",
                    Description = "SQLite isolation regression test",
                    Category = "Network"
                });

            Assert.Equal(HttpStatusCode.Created, created.StatusCode);
            using var json = JsonDocument.Parse(
                await created.Content.ReadAsStringAsync());
            var id = json.RootElement.GetProperty("id").GetGuid();

            using var ownTicket = await firstClient.GetAsync($"/tickets/{id}");
            using var foreignTicket = await secondClient.GetAsync($"/tickets/{id}");

            Assert.Equal(HttpStatusCode.OK, ownTicket.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, foreignTicket.StatusCode);
            Assert.True(File.Exists(firstPath));
            Assert.True(File.Exists(secondPath));
        }

        Assert.False(Directory.Exists(Path.GetDirectoryName(firstPath)!));
        Assert.False(Directory.Exists(Path.GetDirectoryName(secondPath)!));
    }
}
