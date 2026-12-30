using HelpDesk.Web.Data;
using HelpDesk.Web.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// Resolve configuration when the service is first used so test-host
// overrides can supply a temporary SQLite file.
builder.Services.AddSingleton<TicketRepository>(services =>
{
    var configuration = services.GetRequiredService<IConfiguration>();
    var environment = services.GetRequiredService<IWebHostEnvironment>();
    var path = configuration["HelpDesk:DatabasePath"];

    if (string.IsNullOrWhiteSpace(path))
    {
        path = Path.Combine(
            environment.ContentRootPath, "data", "helpdesk.db");
    }

    return new TicketRepository(path);
});

var app = builder.Build();

app.UseStaticFiles();
app.MapRazorPages();

app.MapGet("/health", () =>
    Results.Ok(new { status = "ok" }));

app.MapPost("/tickets", (CreateTicketRequest request, TicketRepository tickets) =>
{
    if (string.IsNullOrWhiteSpace(request.Title))
    {
        return Results.BadRequest(new { error = "Title is required." });
    }

    if (string.IsNullOrWhiteSpace(request.Description))
    {
        return Results.BadRequest(new { error = "Description is required." });
    }

    var allowedCategories = new[] { "Network", "Hardware", "Software", "Account" };
    if (!allowedCategories.Contains(request.Category, StringComparer.Ordinal))
    {
        return Results.BadRequest(new { error = "Category must be Network, Hardware, Software, or Account." });
    }

    var ticket = new Ticket(
        Guid.NewGuid(),
        request.Title.Trim(),
        request.Description.Trim(),
        request.Category,
        "Open",
        DateTimeOffset.UtcNow,
        null // Requester identity will be introduced with role handling.
    );

    tickets.Add(ticket);
    return Results.Created($"/tickets/{ticket.Id}", ticket);
});

app.MapGet("/tickets/{id:guid}", (Guid id, TicketRepository tickets) =>
{
    var ticket = tickets.FindById(id);
    return ticket is null ? Results.NotFound() : Results.Ok(ticket);
});

app.Run();

// Public entry point for the integration-test web host.
public partial class Program { }
