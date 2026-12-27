using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var app = builder.Build();

app.UseStaticFiles();
app.MapRazorPages();

app.MapGet("/health", () =>
    Results.Ok(new { status = "ok" }));

// Temporary in-memory storage for this TDD cycle.
// SQLite persistence will be added after a separate failing test.
var tickets = new ConcurrentDictionary<Guid, Ticket>();

app.MapPost("/tickets", (CreateTicketRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Title))
    {
        return (IResult)Results.BadRequest(new { error = "Title is required." });
    }

    var ticket = new Ticket(
        Guid.NewGuid(),
        request.Title,
        request.Description,
        request.Category,
        "Open"
    );

    tickets[ticket.Id] = ticket;

    return Results.Created($"/tickets/{ticket.Id}", ticket);
});

app.Run();

public partial class Program { }

public record CreateTicketRequest(
    string Title,
    string Description,
    string Category
);

public record Ticket(
    Guid Id,
    string Title,
    string Description,
    string Category,
    string Status
);
