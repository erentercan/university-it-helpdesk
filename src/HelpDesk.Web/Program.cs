
using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var app = builder.Build();

app.UseStaticFiles();
app.MapRazorPages();

app.MapGet("/health", () =>
    Results.Ok(new { status = "ok" }));

// Temporary in-memory storage for the first TDD cycle.
var tickets = new ConcurrentDictionary<Guid, Ticket>();

app.MapPost("/tickets", (CreateTicketRequest request) =>
{
    var ticket = new Ticket(
        Guid.NewGuid(),
        request.Title,
        request.Description,
        request.Category,
        "Open"
    );

    tickets[ticket.Id] = ticket;

    return Results.Created(
        $"/tickets/{ticket.Id}",
        ticket
    );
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
