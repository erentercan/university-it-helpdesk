namespace HelpDesk.Web.Models;

public record CreateTicketRequest(
    string Title,
    string Description,
    string Category,
    string Priority = TicketPriority.Normal
);

public record Ticket(
    Guid Id,
    string Title,
    string Description,
    string Category,
    string Status,
    DateTimeOffset CreatedAtUtc,
    string? RequesterId,
    string? AssigneeId = null,
    string Priority = TicketPriority.Normal
);

public static class TicketPriority
{
    public const string Normal = "Normal";
    public const string Urgent = "Urgent";

    public static bool IsValid(string? value) => value is Normal or Urgent;
}
