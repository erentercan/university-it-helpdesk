using HelpDesk.Web.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HelpDesk.Web.Pages;

public sealed class DashboardModel(TicketRepository repository) : PageModel
{
    public IReadOnlyDictionary<string, int> StatusCounts { get; private set; }
        = new Dictionary<string, int>();

    public int Open => StatusCounts.GetValueOrDefault("Open");
    public int InProgress => StatusCounts.GetValueOrDefault("In Progress");
    public int Resolved => StatusCounts.GetValueOrDefault("Resolved");
    public int Closed => StatusCounts.GetValueOrDefault("Closed");

    public void OnGet() => StatusCounts = repository.GetStatusCounts();
}
