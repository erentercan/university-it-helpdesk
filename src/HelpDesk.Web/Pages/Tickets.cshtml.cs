using HelpDesk.Web.Data;
using HelpDesk.Web.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HelpDesk.Web.Pages;

public sealed class TicketsModel(TicketRepository repository) : PageModel
{
    public static IReadOnlyList<string> Categories { get; } =
        Array.AsReadOnly(new[] { "Network", "Hardware", "Software", "Account" });

    public static IReadOnlyList<string> Statuses { get; } =
        Array.AsReadOnly(new[] { "Open", "In Progress", "Resolved", "Closed" });

    public string? Category { get; private set; }
    public string? Status { get; private set; }
    public IReadOnlyList<Ticket> Tickets { get; private set; } = [];

    public void OnGet(string? category, string? status)
    {
        Category = string.IsNullOrWhiteSpace(category) ? null : category;
        Status = string.IsNullOrWhiteSpace(status) ? null : status;
        Tickets = repository.List(Category, Status);
    }
}
