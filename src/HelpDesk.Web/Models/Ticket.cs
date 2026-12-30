namespace HelpDesk.Web.Models;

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
    string Status,
    DateTimeOffset CreatedAtUtc,
    string? RequesterId,
    string? AssigneeId = null
);
