using System.Net;

namespace HelpDesk.Web.Data;

public sealed partial class TicketRepository
{
    internal HttpStatusCode TryAssign(Guid id, string assignee) =>
        Update(id, "UPDATE Tickets SET AssigneeId = $value WHERE Id = $id AND Status = 'Open'", assignee);

    internal HttpStatusCode TryMove(Guid id, string previous, string target) =>
        Update(id, """
            UPDATE Tickets SET Status = $value
            WHERE Id = $id AND Status = $previous AND AssigneeId IS NOT NULL
            """, target, previous);

    // Guard the write itself so two concurrent requests cannot both advance the same step.
    private HttpStatusCode Update(Guid id, string sql, string value, string? previous = null)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.AddWithValue("$id", id.ToString("D"));
        command.Parameters.AddWithValue("$value", value);
        if (previous != null) command.Parameters.AddWithValue("$previous", previous);
        if (command.ExecuteNonQuery() == 1) return HttpStatusCode.NoContent;
        return FindById(id) == null ? HttpStatusCode.NotFound : HttpStatusCode.Conflict;
    }
}
