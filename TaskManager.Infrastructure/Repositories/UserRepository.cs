using Microsoft.Data.Sqlite;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Infrastructure.Repositories;

public class UserRepository(string connectionString) : IUserRepository
{
    public async Task<User?> GetByIdAsync(Guid id)
    {
        using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Id, Username, Email, PasswordHash, CreatedAt FROM Users WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", id.ToString());

        using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapFromReader(reader) : null;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Id, Username, Email, PasswordHash, CreatedAt FROM Users WHERE Email = $email";
        cmd.Parameters.AddWithValue("$email", email);

        using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapFromReader(reader) : null;
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Id, Username, Email, PasswordHash, CreatedAt FROM Users WHERE Username = $username";
        cmd.Parameters.AddWithValue("$username", username);

        using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapFromReader(reader) : null;
    }

    public async Task<User> CreateAsync(User user)
    {
        using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            INSERT INTO Users (Id, Username, Email, PasswordHash, CreatedAt)
            VALUES ($id, $username, $email, $hash, $createdAt)
            """;
        cmd.Parameters.AddWithValue("$id", user.Id.ToString());
        cmd.Parameters.AddWithValue("$username", user.Username);
        cmd.Parameters.AddWithValue("$email", user.Email);
        cmd.Parameters.AddWithValue("$hash", user.PasswordHash);
        cmd.Parameters.AddWithValue("$createdAt", user.CreatedAt.ToString("O"));
        await cmd.ExecuteNonQueryAsync();

        return user;
    }

    private static User MapFromReader(SqliteDataReader reader) => new()
    {
        Id = Guid.Parse(reader.GetString(0)),
        Username = reader.GetString(1),
        Email = reader.GetString(2),
        PasswordHash = reader.GetString(3),
        CreatedAt = DateTime.Parse(reader.GetString(4)).ToUniversalTime()
    };
}
