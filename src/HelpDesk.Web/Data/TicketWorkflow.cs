using System.Net;

namespace HelpDesk.Web.Data;

public record WorkflowChange(string? Value);

public sealed class TicketWorkflow(TicketRepository repository)
{
    public HttpStatusCode Assign(Guid id, string? role, string? assignee)
    {
        if (role is not ("Technician" or "Manager")) return HttpStatusCode.Forbidden;
        if (assignee is not ("tech-01" or "tech-02")) return HttpStatusCode.BadRequest;
        return repository.TryAssign(id, assignee);
    }

    public HttpStatusCode Move(Guid id, string? role, string? target)
    {
        if (role is not ("Technician" or "Manager")) return HttpStatusCode.Forbidden;
        var previous = target switch
        {
            "In Progress" => "Open",
            "Resolved" => "In Progress",
            "Closed" => "Resolved",
            _ => null
        };
        if (previous == null) return HttpStatusCode.Conflict;
        return repository.TryMove(id, previous, target!);
    }
}
