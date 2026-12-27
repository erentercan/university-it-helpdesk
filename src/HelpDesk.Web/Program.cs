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

    var ticket = new Ticket(
        Guid.NewGuid(),
        request.Title.Trim(),
        request.Description,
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
