using Microsoft.Data.Sqlite;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Infrastructure.Repositories;

public class TaskRepository(string connectionString) : ITaskRepository
{
    public async Task<IEnumerable<TaskItem>> GetAllByUserIdAsync(Guid userId)
    {
        var tasks = new List<TaskItem>();
        using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            SELECT Id, Title, Description, Status, DueDate, UserId, CreatedAt, UpdatedAt
            FROM Tasks
            WHERE UserId = $userId
            ORDER BY CreatedAt DESC
            """;
        cmd.Parameters.AddWithValue("$userId", userId.ToString());

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            tasks.Add(MapFromReader(reader));

        return tasks;
    }

    public async Task<TaskItem?> GetByIdAsync(Guid id)
    {
        using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            SELECT Id, Title, Description, Status, DueDate, UserId, CreatedAt, UpdatedAt
            FROM Tasks WHERE Id = $id
            """;
        cmd.Parameters.AddWithValue("$id", id.ToString());

        using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapFromReader(reader) : null;
    }

    public async Task<TaskItem> CreateAsync(TaskItem task)
    {
        using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            INSERT INTO Tasks (Id, Title, Description, Status, DueDate, UserId, CreatedAt, UpdatedAt)
            VALUES ($id, $title, $desc, $status, $due, $userId, $createdAt, $updatedAt)
            """;
        cmd.Parameters.AddWithValue("$id", task.Id.ToString());
        cmd.Parameters.AddWithValue("$title", task.Title);
        cmd.Parameters.AddWithValue("$desc", task.Description);
        cmd.Parameters.AddWithValue("$status", (int)task.Status);
        cmd.Parameters.AddWithValue("$due", task.DueDate.ToString("O"));
        cmd.Parameters.AddWithValue("$userId", task.UserId.ToString());
        cmd.Parameters.AddWithValue("$createdAt", task.CreatedAt.ToString("O"));
        cmd.Parameters.AddWithValue("$updatedAt", task.UpdatedAt.ToString("O"));
        await cmd.ExecuteNonQueryAsync();

        return task;
    }

    public async Task<TaskItem?> UpdateAsync(TaskItem task)
    {
        using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            UPDATE Tasks
            SET Title = $title, Description = $desc, Status = $status,
                DueDate = $due, UpdatedAt = $updatedAt
            WHERE Id = $id
            """;
        cmd.Parameters.AddWithValue("$title", task.Title);
        cmd.Parameters.AddWithValue("$desc", task.Description);
        cmd.Parameters.AddWithValue("$status", (int)task.Status);
        cmd.Parameters.AddWithValue("$due", task.DueDate.ToString("O"));
        cmd.Parameters.AddWithValue("$updatedAt", task.UpdatedAt.ToString("O"));
        cmd.Parameters.AddWithValue("$id", task.Id.ToString());

        var rows = await cmd.ExecuteNonQueryAsync();
        return rows > 0 ? task : null;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM Tasks WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", id.ToString());

        var rows = await cmd.ExecuteNonQueryAsync();
        return rows > 0;
    }

    private static TaskItem MapFromReader(SqliteDataReader reader) => new()
    {
        Id = Guid.Parse(reader.GetString(0)),
        Title = reader.GetString(1),
        Description = reader.GetString(2),
        Status = (TaskItemStatus)reader.GetInt32(3),
        DueDate = DateTime.Parse(reader.GetString(4)).ToUniversalTime(),
        UserId = Guid.Parse(reader.GetString(5)),
        CreatedAt = DateTime.Parse(reader.GetString(6)).ToUniversalTime(),
        UpdatedAt = DateTime.Parse(reader.GetString(7)).ToUniversalTime()
    };
}
