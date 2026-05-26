using Microsoft.Data.Sqlite;

namespace TaskManager.Infrastructure.Persistence;

public class DatabaseInitializer(string connectionString)
{
    public void Initialize()
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS Users (
                Id TEXT PRIMARY KEY,
                Username TEXT NOT NULL UNIQUE,
                Email TEXT NOT NULL UNIQUE,
                PasswordHash TEXT NOT NULL,
                CreatedAt TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Tasks (
                Id TEXT PRIMARY KEY,
                Title TEXT NOT NULL,
                Description TEXT NOT NULL,
                Status INTEGER NOT NULL DEFAULT 0,
                DueDate TEXT NOT NULL,
                UserId TEXT NOT NULL,
                CreatedAt TEXT NOT NULL,
                UpdatedAt TEXT NOT NULL,
                FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
            );

            CREATE INDEX IF NOT EXISTS idx_tasks_userid ON Tasks(UserId);
            """;
        cmd.ExecuteNonQuery();
    }

    public async Task SeedAsync()
    {
        using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync();

        using var checkCmd = connection.CreateCommand();
        checkCmd.CommandText = "SELECT COUNT(*) FROM Users WHERE Email = 'demo@taskmanager.com'";
        var count = (long)(await checkCmd.ExecuteScalarAsync() ?? 0L);
        if (count > 0) return;

        var userId = "a1b2c3d4-e5f6-7890-abcd-ef1234567890";
        var passwordHash = BCrypt.Net.BCrypt.HashPassword("Demo@1234");

        using var userCmd = connection.CreateCommand();
        userCmd.CommandText = """
            INSERT INTO Users (Id, Username, Email, PasswordHash, CreatedAt)
            VALUES ($id, $username, $email, $hash, $createdAt)
            """;
        userCmd.Parameters.AddWithValue("$id", userId);
        userCmd.Parameters.AddWithValue("$username", "demo");
        userCmd.Parameters.AddWithValue("$email", "demo@taskmanager.com");
        userCmd.Parameters.AddWithValue("$hash", passwordHash);
        userCmd.Parameters.AddWithValue("$createdAt", DateTime.UtcNow.ToString("O"));
        await userCmd.ExecuteNonQueryAsync();

        var tasks = new[]
        {
            (Guid.NewGuid().ToString(), "Set up CI/CD pipeline", "Configure GitHub Actions for automated builds and deployments.", 1, DateTime.UtcNow.AddDays(3).ToString("O")),
            (Guid.NewGuid().ToString(), "Write unit tests", "Achieve 80% code coverage across all layers.", 1, DateTime.UtcNow.AddDays(7).ToString("O")),
            (Guid.NewGuid().ToString(), "Deploy to production", "Deploy the application to the cloud environment.", 0, DateTime.UtcNow.AddDays(14).ToString("O")),
            (Guid.NewGuid().ToString(), "Code review", "Review pull requests from teammates.", 2, DateTime.UtcNow.AddDays(-1).ToString("O")),
        };

        foreach (var (id, title, desc, status, due) in tasks)
        {
            using var taskCmd = connection.CreateCommand();
            taskCmd.CommandText = """
                INSERT INTO Tasks (Id, Title, Description, Status, DueDate, UserId, CreatedAt, UpdatedAt)
                VALUES ($id, $title, $desc, $status, $due, $userId, $now, $now)
                """;
            taskCmd.Parameters.AddWithValue("$id", id);
            taskCmd.Parameters.AddWithValue("$title", title);
            taskCmd.Parameters.AddWithValue("$desc", desc);
            taskCmd.Parameters.AddWithValue("$status", status);
            taskCmd.Parameters.AddWithValue("$due", due);
            taskCmd.Parameters.AddWithValue("$userId", userId);
            taskCmd.Parameters.AddWithValue("$now", DateTime.UtcNow.ToString("O"));
            await taskCmd.ExecuteNonQueryAsync();
        }
    }
}
