using Npgsql;
using Cereal_API.src.database;
using Cereal_API.src.models;
using Cereal_API.src.repositories.Interfaces;

namespace Cereal_API.src.repositories;

public class UserRepository(DatabaseConnection database) : IUserRepository
{
    private readonly DatabaseConnection _database = database;

    public async Task<User?> GetByUsernameAsync(string username)
    {
        const string sql = """
            SELECT id, username, password_hash, role, created_at, updated_at
            FROM users
            WHERE username = @username;
            """;

        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("username", username);

        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            return null;
        }

        return MapUser(reader);
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        const string sql = """
            SELECT id, username, password_hash, role, created_at, updated_at
            FROM users
            WHERE id = @id;
            """;

        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("id", id);

        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            return null;
        }

        return MapUser(reader);
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        const string sql = """
            SELECT id, username, password_hash, role, created_at, updated_at
            FROM users
            ORDER BY id;
            """;

        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        var users = new List<User>();

        while (await reader.ReadAsync())
        {
            users.Add(MapUser(reader));
        }

        return users;
    }

    public async Task<int> CreateUserAsync(User user)
    {
        const string sql = """
            INSERT INTO users (username, password_hash, role)
            VALUES (@username, @password_hash, @role)
            RETURNING id;
            """;

        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("username", user.Username);
        command.Parameters.AddWithValue("password_hash", user.PasswordHash);
        command.Parameters.AddWithValue("role", user.Role);

        var result = await command.ExecuteScalarAsync();

        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateUserAsync(User user)
    {
        const string sql = """
            UPDATE users
            SET username = @username,
                password_hash = @passwordHash,
                role = @role,
                updated_at = CURRENT_TIMESTAMP,
            WHERE id = @id;
            """;

        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("id", user.Id);
        command.Parameters.AddWithValue("username", user.Username);
        command.Parameters.AddWithValue("passwordHash", user.PasswordHash);
        command.Parameters.AddWithValue("role", user.Role);

        var affectedRows = await command.ExecuteNonQueryAsync();

        return affectedRows > 0;
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        const string sql = """
            DELETE FROM users
            WHERE id = @id;
            """;

        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("id", id);

        var affectedRows = await command.ExecuteNonQueryAsync();

        return affectedRows > 0;
    }

    public async Task<bool> CreateFirstAdminAsync(User user)
    {
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            // Prevent simultaneous first-admin creation.
            await using (var lockCommand = new NpgsqlCommand(
                "LOCK TABLE users IN EXCLUSIVE MODE;",
                connection,
                transaction))
            {
                await lockCommand.ExecuteNonQueryAsync();
            }

            // Check whether any users already exist.
            await using (var checkCommand = new NpgsqlCommand(
                "SELECT EXISTS (SELECT 1 FROM users);",
                connection,
                transaction))
            {
                var hasUsers = (bool)(await checkCommand.ExecuteScalarAsync())!;

                if (hasUsers)
                {
                    await transaction.RollbackAsync();
                    return false;
                }
            }

            // Create the first Admin.
            const string sql = """
            INSERT INTO users (username, password_hash, role)
            VALUES (@username, @passwordHash, 'Admin');
            """;

            await using (var insertCommand = new NpgsqlCommand(
                sql,
                connection,
                transaction))
            {
                insertCommand.Parameters.AddWithValue("username", user.Username);
                insertCommand.Parameters.AddWithValue("passwordHash", user.PasswordHash);

                await insertCommand.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();

            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    // This function is made to prevent repeating the same code in both GET-methods.
    private static User MapUser(NpgsqlDataReader reader)
    {
        return new User
        {
            Id = reader.GetInt32(0),
            Username = reader.GetString(1),
            PasswordHash = reader.GetString(2),
            Role = reader.GetString(3),
            CreatedAt = reader.GetDateTime(4),
            UpdatedAt = reader.IsDBNull(5)
                ? null
                : reader.GetDateTime(5)
        };
    }
}