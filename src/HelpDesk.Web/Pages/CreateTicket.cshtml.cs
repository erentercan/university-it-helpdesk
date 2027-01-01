using HelpDesk.Web.Data;
using HelpDesk.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HelpDesk.Web.Pages;

public sealed class CreateTicketModel : PageModel
{
    private static readonly string[] AllowedCategories =
        ["Network", "Hardware", "Software", "Account"];

    private readonly TicketRepository _tickets;

    public CreateTicketModel(TicketRepository tickets)
    {
        _tickets = tickets;
    }

    [BindProperty]
    public TicketFormInput Input { get; set; } = new();

    public Ticket? CreatedTicket { get; private set; }

    public void OnGet(Guid? createdId)
    {
        if (createdId.HasValue)
        {
            CreatedTicket = _tickets.FindById(createdId.Value);
        }
    }

    public IActionResult OnPost()
    {
        if (string.IsNullOrWhiteSpace(Input.Title))
        {
            ModelState.AddModelError("Input.Title", "Title is required.");
        }

        if (string.IsNullOrWhiteSpace(Input.Description))
        {
            ModelState.AddModelError("Input.Description", "Description is required.");
        }

        if (!AllowedCategories.Contains(Input.Category, StringComparer.Ordinal))
        {
            ModelState.AddModelError("Input.Category", "Please choose a valid category.");
        }

        if (!TicketPriority.IsValid(Input.Priority))
        {
            ModelState.AddModelError("Input.Priority", "Please choose Normal or Urgent.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var ticket = new Ticket(
            Guid.NewGuid(),
            Input.Title.Trim(),
            Input.Description.Trim(),
            Input.Category,
            "Open",
            DateTimeOffset.UtcNow,
            null,
            Priority: Input.Priority
        );

        _tickets.Add(ticket);

        // Redirect avoids creating duplicate tickets when a page is refreshed.
        return RedirectToPage("/CreateTicket", new { createdId = ticket.Id });
    }
}

public sealed class TicketFormInput
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Category { get; set; } = "";
    public string Priority { get; set; } = TicketPriority.Normal;
}
