using System.Net;
using HelpDesk.Web.Data;
using HelpDesk.Web.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace HelpDesk.Tests;

public class TicketListDashboardTests
{
    [Fact]
    public async Task TicketList_ShowsStoredTicketsNewestFirstWithRequiredFields()
    {
        using var fixture = new TicketFixture();
        using var client = fixture.CreateClient();

        using var response = await client.GetAsync("/Tickets");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();

        var previousPosition = -1;
        foreach (var ticket in fixture.Tickets.OrderByDescending(t => t.CreatedAtUtc))
        {
            var position = html.IndexOf(ticket.Title, StringComparison.Ordinal);
            Assert.True(position > previousPosition, $"Ticket {ticket.Title} missing or out of order.");
            previousPosition = position;
            Assert.Contains(ticket.Id.ToString(), html);
        }

        Assert.Contains("Category", html);
        Assert.Contains("Status", html);
        Assert.Contains("2026-12-27", html);
    }

    [Theory]
    [InlineData("/Tickets?category=Network", "Router replacement", "Printer setup")]
    [InlineData("/Tickets?status=In%20Progress", "Printer setup", "Router replacement")]
    [InlineData("/Tickets?category=Network&status=Closed", "Network cable repair", "Router replacement")]
    public async Task TicketList_RespectsCategoryAndStatusFilters(string url, string expected, string excluded)
    {
        using var fixture = new TicketFixture();
        using var client = fixture.CreateClient();

        using var response = await client.GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();

        Assert.Contains(expected, html);
        Assert.DoesNotContain(excluded, html);
    }

    [Theory]
    [InlineData("/Tickets?category=Hardware&status=Closed")]
    [InlineData("/Tickets?category=Network%27%20OR%201%3D1--")]
    public async Task TicketList_NoMatchDisplaysClearEmptyState(string url)
    {
        using var fixture = new TicketFixture();
        using var client = fixture.CreateClient();

        using var response = await client.GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();

        Assert.Contains("No tickets match", html);
        foreach (var ticket in fixture.Tickets)
            Assert.DoesNotContain(ticket.Title, html);
    }

    [Fact]
    public async Task TicketList_EmptyDatabaseDisplaysClearEmptyState()
    {
        using var fixture = new TicketFixture(seed: false);
        using var client = fixture.CreateClient();

        using var response = await client.GetAsync("/Tickets");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("No tickets match", await response.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData(true, 2, 1, 1, 1)]
    [InlineData(false, 0, 0, 0, 0)]
    public async Task Dashboard_ReportsExactPersistedStatusCounts(
        bool seed, int open, int inProgress, int resolved, int closed)
    {
        using var fixture = new TicketFixture(seed);
        using var client = fixture.CreateClient();

        using var response = await client.GetAsync("/Dashboard");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains($"id=\"count-open\">{open}<", html);
        Assert.Contains($"id=\"count-in-progress\">{inProgress}<", html);
        Assert.Contains($"id=\"count-resolved\">{resolved}<", html);
        Assert.Contains($"id=\"count-closed\">{closed}<", html);
    }

    private sealed class TicketFixture : IDisposable
    {
        private readonly string _databasePath = Path.Combine(
            Path.GetTempPath(), $"helpdesk-list-{Guid.NewGuid():N}.db");
        private readonly WebApplicationFactory<Program> _factory;

        public Ticket[] Tickets { get; }

        public TicketFixture(bool seed = true)
        {
            var baseTime = new DateTimeOffset(2026, 12, 27, 9, 0, 0, TimeSpan.Zero);
            Tickets = seed
                ? [
                    NewTicket("Router replacement", "Network", "Open", baseTime.AddMinutes(5)),
                    NewTicket("Printer setup", "Hardware", "In Progress", baseTime.AddMinutes(4)),
                    NewTicket("Account unlock", "Account", "Open", baseTime.AddMinutes(3)),
                    NewTicket("Software install", "Software", "Resolved", baseTime.AddMinutes(2)),
                    NewTicket("Network cable repair", "Network", "Closed", baseTime.AddMinutes(1))
                  ]
                : [];

            // Seed the existing repository, then the application opens the same SQLite file.
            var repository = new TicketRepository(_databasePath);
            // Intentionally write in reverse chronological order to exercise DB sort.
            foreach (var ticket in Tickets.Reverse())
                repository.Add(ticket);

            _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(
                host => host.UseSetting("HelpDesk:DatabasePath", _databasePath));
        }

        public HttpClient CreateClient() => _factory.CreateClient();

        private static Ticket NewTicket(string title, string category, string status, DateTimeOffset created)
            => new(Guid.NewGuid(), title, "Synthetic fixture only.", category, status, created, null);

        public void Dispose()
        {
            _factory.Dispose();
            foreach (var path in new[] { _databasePath, _databasePath + "-wal", _databasePath + "-shm" })
            {
                try { File.Delete(path); }
                catch (IOException) { /* Best-effort cleanup of isolated synthetic data. */ }
            }
        }
    }
}
