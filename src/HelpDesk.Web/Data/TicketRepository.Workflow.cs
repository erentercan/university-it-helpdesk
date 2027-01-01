namespace HelpDesk.Web.Data;

internal enum WriteResult { Updated, NotFound, Conflict }

public sealed partial class TicketRepository
{
    internal WriteResult TryAssign(Guid id, string assignee) =>
        Update(id, "UPDATE Tickets SET AssigneeId = $value WHERE Id = $id AND Status = 'Open'", assignee);

    internal WriteResult TryMove(Guid id, string previous, string target) =>
        Update(id, """
            UPDATE Tickets SET Status = $value
            WHERE Id = $id AND Status = $previous
              AND AssigneeId IN ($firstTech, $secondTech)
            """, target, previous);

    // Guard the write itself so two concurrent requests cannot both advance the same step.
    private WriteResult Update(Guid id, string sql, string value, string? previous = null)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.AddWithValue("$id", id.ToString("D"));
        command.Parameters.AddWithValue("$value", value);
        if (previous != null)
        {
            command.Parameters.AddWithValue("$previous", previous);
            command.Parameters.AddWithValue("$firstTech", TechnicianIds.First);
            command.Parameters.AddWithValue("$secondTech", TechnicianIds.Second);
        }
        if (command.ExecuteNonQuery() == 1) return WriteResult.Updated;
        return FindById(id) == null ? WriteResult.NotFound : WriteResult.Conflict;
    }
}
