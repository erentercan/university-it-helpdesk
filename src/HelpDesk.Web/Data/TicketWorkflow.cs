using System.Net;

namespace HelpDesk.Web.Data;

public record WorkflowChange(string? Value);

internal static class TechnicianIds
{
    public const string First = "tech-01";
    public const string Second = "tech-02";
}

public sealed class TicketWorkflow(TicketRepository repository)
{
    private static bool IsStaff(string? role) => role is "Technician" or "Manager";

    private static HttpStatusCode Response(WriteResult result) => result switch
    {
        WriteResult.Updated => HttpStatusCode.NoContent,
        WriteResult.NotFound => HttpStatusCode.NotFound,
        _ => HttpStatusCode.Conflict
    };

    public HttpStatusCode Assign(Guid id, string? role, string? assignee)
    {
        if (!IsStaff(role)) return HttpStatusCode.Forbidden;
        if (assignee is not (TechnicianIds.First or TechnicianIds.Second)) return HttpStatusCode.BadRequest;
        return Response(repository.TryAssign(id, assignee));
    }

    public HttpStatusCode Move(Guid id, string? role, string? target)
    {
        if (!IsStaff(role)) return HttpStatusCode.Forbidden;
        var previous = target switch
        {
            "In Progress" => "Open",
            "Resolved" => "In Progress",
            "Closed" => "Resolved",
            _ => null
        };
        if (previous == null) return HttpStatusCode.Conflict;
        return Response(repository.TryMove(id, previous, target!));
    }
}
