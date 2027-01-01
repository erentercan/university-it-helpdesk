using System.Globalization;
using HelpDesk.Web.Models;
using Microsoft.Data.Sqlite;

namespace HelpDesk.Web.Data;

public sealed partial class TicketRepository
{
    private readonly string _connectionString;

    public TicketRepository(string databasePath)
    {
        var fullPath = Path.GetFullPath(databasePath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = fullPath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Pooling = false
        }.ToString();

        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Tickets (
                Id TEXT PRIMARY KEY,
                Title TEXT NOT NULL,
                Description TEXT NOT NULL,
                Category TEXT NOT NULL,
                Status TEXT NOT NULL,
                CreatedAtUtc TEXT NOT NULL,
                RequesterId TEXT NULL
            );
            """;
        command.ExecuteNonQuery();

        // Existing REQ-01 databases do not yet have an assignee column.
        using var transaction = connection.BeginTransaction();
        command.Transaction = transaction;
        command.CommandText = "SELECT COUNT(*) FROM pragma_table_info('Tickets') WHERE name = 'AssigneeId'";
        if ((long)command.ExecuteScalar()! == 0)
        {
            command.CommandText = "ALTER TABLE Tickets ADD COLUMN AssigneeId TEXT NULL";
            command.ExecuteNonQuery();
        }
        command.CommandText = "SELECT COUNT(*) FROM pragma_table_info('Tickets') WHERE name = 'Priority'";
        if ((long)command.ExecuteScalar()! == 0)
        {
            command.CommandText = "ALTER TABLE Tickets ADD COLUMN Priority TEXT NOT NULL DEFAULT 'Normal'";
            command.ExecuteNonQuery();
        }
        transaction.Commit();
    }

    public void Add(Ticket ticket)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Tickets
                (Id, Title, Description, Category, Status, CreatedAtUtc, RequesterId, AssigneeId, Priority)
            VALUES
                ($id, $title, $description, $category, $status, $created, $requester, $assignee, $priority);
            """;

        command.Parameters.AddWithValue("$id", ticket.Id.ToString("D"));
        command.Parameters.AddWithValue("$assignee", (object?)ticket.AssigneeId ?? DBNull.Value);
        command.Parameters.AddWithValue("$priority", ticket.Priority);
        command.Parameters.AddWithValue("$title", ticket.Title);
        command.Parameters.AddWithValue("$description", ticket.Description);
        command.Parameters.AddWithValue("$category", ticket.Category);
        command.Parameters.AddWithValue("$status", ticket.Status);
        command.Parameters.AddWithValue(
            "$created", SerializeCreatedAtUtc(ticket.CreatedAtUtc));
        command.Parameters.AddWithValue(
            "$requester", (object?)ticket.RequesterId ?? DBNull.Value);

        command.ExecuteNonQuery();
    }

    public Ticket? FindById(Guid id)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, Title, Description, Category, Status, CreatedAtUtc, RequesterId, AssigneeId, Priority
            FROM Tickets
            WHERE Id = $id;
            """;
        command.Parameters.AddWithValue("$id", id.ToString("D"));

        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        return ReadTicket(reader);
    }

    public IReadOnlyList<Ticket> List(string? category = null, string? status = null)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, Title, Description, Category, Status, CreatedAtUtc, RequesterId, AssigneeId, Priority
            FROM Tickets
            WHERE ($category IS NULL OR Category = $category)
              AND ($status IS NULL OR Status = $status)
            ORDER BY CASE WHEN Priority = 'Urgent' THEN 0 ELSE 1 END, CreatedAtUtc DESC, Id DESC;
            """;
        command.Parameters.AddWithValue("$category", (object?)category ?? DBNull.Value);
        command.Parameters.AddWithValue("$status", (object?)status ?? DBNull.Value);

        using var reader = command.ExecuteReader();
        var tickets = new List<Ticket>();
        while (reader.Read())
        {
            tickets.Add(ReadTicket(reader));
        }

        return tickets;
    }

    public IReadOnlyDictionary<string, int> GetStatusCounts()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Status, COUNT(*) FROM Tickets GROUP BY Status;";
        using var reader = command.ExecuteReader();
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        while (reader.Read())
        {
            counts[reader.GetString(0)] = reader.GetInt32(1);
        }

        return counts;
    }

    private static Ticket ReadTicket(SqliteDataReader reader) => new(
        Guid.Parse(reader.GetString(0)),
        reader.GetString(1),
        reader.GetString(2),
        reader.GetString(3),
        reader.GetString(4),
        ParseStoredCreatedAt(reader.GetString(5)),
        reader.IsDBNull(6) ? null : reader.GetString(6),
        reader.IsDBNull(7) ? null : reader.GetString(7),
        reader.GetString(8));

    // Canonical new writes have one UTC offset and full round-trip precision,
    // so SQLite's existing lexical timestamp order matches chronological order.
    private static string SerializeCreatedAtUtc(DateTimeOffset timestamp) =>
        timestamp.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture);

    // Preserve round-trip reading of legacy values; normalization is on new writes only.
    private static DateTimeOffset ParseStoredCreatedAt(string timestamp) =>
        DateTimeOffset.Parse(timestamp, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);

    private SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }
}
