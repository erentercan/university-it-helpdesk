using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace HelpDesk.Tests;

/// <summary>Owns one isolated SQLite database for an integration test.</summary>
internal sealed class TemporaryTicketDatabase : IDisposable
{
    private readonly string _directory = Path.Combine(
        Path.GetTempPath(), $"helpdesk-tests-{Guid.NewGuid():N}");

    public TemporaryTicketDatabase()
    {
        Directory.CreateDirectory(_directory);
    }

    public string DatabasePath => Path.Combine(_directory, "tickets.db");

    // Dispose clients and factories before disposing this database.
    // Persistence tests may create multiple hosts using the same file.
    public WebApplicationFactory<Program> CreateFactory() =>
        new IsolatedApplicationFactory(DatabasePath);

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            // Includes SQLite journal/WAL/SHM files, if present.
            Directory.Delete(_directory, recursive: true);
        }
    }

    private sealed class IsolatedApplicationFactory(string databasePath)
        : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((_, configuration) =>
                configuration.AddInMemoryCollection(
                    new Dictionary<string, string?>
                    {
                        ["HelpDesk:DatabasePath"] = databasePath
                    }));
        }
    }
}
