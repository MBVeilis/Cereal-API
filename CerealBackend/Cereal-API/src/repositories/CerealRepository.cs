using Npgsql;
using Cereal_API.src.database;
using Cereal_API.src.models;
using Cereal_API.src.repositories.Interfaces;

namespace Cereal_API.src.repositories;

public class CerealRepository(DatabaseConnection database) : ICerealRepository
{
    public async Task<IEnumerable<Cereal>> GetAllAsync(CerealFilter filter)
    {
        await using var connection = database.CreateConnection();
        await connection.OpenAsync();

        var conditions = new List<string>();

        await using var command = new NpgsqlCommand();
        command.Connection = connection;

        // Apply filters to the query.
        if (!string.IsNullOrWhiteSpace(filter.Type))
        {
            conditions.Add("type = @type");
            command.Parameters.AddWithValue("@type", filter.Type);
        }

        if (!string.IsNullOrWhiteSpace(filter.Mfr))
        {
            conditions.Add("mfr = @mfr");
            command.Parameters.AddWithValue("@mfr", filter.Mfr);
        }

        if (filter.Fat.HasValue)
        {
            conditions.Add("fat = @fat");
            command.Parameters.AddWithValue("@fat", filter.Fat.Value);
        }

        if (filter.Calories.HasValue)
        {
            conditions.Add("calories = @calories");
            command.Parameters.AddWithValue("@calories", filter.Calories.Value);
        }

        if (filter.Protein.HasValue)
        {
            conditions.Add("protein = @protein");
            command.Parameters.AddWithValue("@protein", filter.Protein.Value);
        }

        if (filter.Sodium.HasValue)
        {
            conditions.Add("sodium = @sodium");
            command.Parameters.AddWithValue("@sodium", filter.Sodium.Value);
        }

        if (filter.Sugars.HasValue)
        {
            conditions.Add("sugars = @sugars");
            command.Parameters.AddWithValue("@sugars", filter.Sugars.Value);
        }

        if (filter.MinRating.HasValue)
        {
            conditions.Add("rating >= @minRating");
            command.Parameters.AddWithValue("@minRating", filter.MinRating.Value);
        }

        if (filter.MaxRating.HasValue)
        {
            conditions.Add("rating <= @maxRating");
            command.Parameters.AddWithValue("@maxRating", filter.MaxRating.Value);
        }

        // Build WHERE clause.
        var sql = "SELECT * FROM cereals";

        if (conditions.Count > 0)
        {
            sql += " WHERE " + string.Join(" AND ", conditions);
        }

        // Only allow known column names for sorting.
        var sortColumns = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["name"] = "name",
            ["calories"] = "calories",
            ["fat"] = "fat",
            ["protein"] = "protein",
            ["rating"] = "rating",
            ["sugars"] = "sugars"
        };

        if (!string.IsNullOrWhiteSpace(filter.SortBy) &&
            sortColumns.TryGetValue(filter.SortBy, out var sortColumn))
        {
            var direction = filter.SortDirection?.ToUpperInvariant() == "DESC"
                ? "DESC"
                : "ASC";

            sql += $" ORDER BY {sortColumn} {direction}";
        }

        command.CommandText = sql;

        var cereals = new List<Cereal>();

        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            cereals.Add(ReadCereal(reader));
        }

        return cereals;
    }

    public async Task<Cereal?> GetByIdAsync(int id)
    {
        await using var connection = database.CreateConnection();
        await connection.OpenAsync();

        const string sql = "SELECT * FROM cereals WHERE id = @id";

        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            return null;
        }

        return ReadCereal(reader);
    }

    public async Task<int> CreateAsync(Cereal cereal)
    {
        await using var connection = database.CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            INSERT INTO cereals
            (
                name, mfr, type, calories, protein, fat, sodium,
                fiber, carbo, sugars, potass, vitamins, shelf,
                weight, cups, rating
            )
            VALUES
            (
                @name, @mfr, @type, @calories, @protein, @fat, @sodium,
                @fiber, @carbo, @sugars, @potass, @vitamins, @shelf,
                @weight, @cups, @rating
            )
            RETURNING id;
            """;

        await using var command = new NpgsqlCommand(sql, connection);

        AddCerealParameters(command, cereal);

        var result = await command.ExecuteScalarAsync();

        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateAsync(int id, Cereal cereal)
    {
        await using var connection = database.CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            UPDATE cereals SET
                name = @name,
                mfr = @mfr,
                type = @type,
                calories = @calories,
                protein = @protein,
                fat = @fat,
                sodium = @sodium,
                fiber = @fiber,
                carbo = @carbo,
                sugars = @sugars,
                potass = @potass,
                vitamins = @vitamins,
                shelf = @shelf,
                weight = @weight,
                cups = @cups,
                rating = @rating
            WHERE id = @id;
            """;

        await using var command = new NpgsqlCommand(sql, connection);

        AddCerealParameters(command, cereal);
        command.Parameters.AddWithValue("@id", id);

        var affectedRows = await command.ExecuteNonQueryAsync();

        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var connection = database.CreateConnection();
        await connection.OpenAsync();

        const string sql = "DELETE FROM cereals WHERE id = @id";

        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        var affectedRows = await command.ExecuteNonQueryAsync();

        return affectedRows > 0;
    }

    public async Task<int> ImportIfEmptyAsync(IEnumerable<Cereal> cereals)
    {
        var cerealList = cereals.ToList();

        await using var connection = database.CreateConnection();
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        // Prevent simultaneous imports.
        await using var lockCommand = new NpgsqlCommand(
            "LOCK TABLE cereals IN EXCLUSIVE MODE",
            connection,
            transaction);
        await lockCommand.ExecuteNonQueryAsync();

        // Check whether the table already contains data.
        await using var countCommand = new NpgsqlCommand(
            "SELECT COUNT(*) FROM cereals",
            connection,
            transaction);
        var count = Convert.ToInt64(await countCommand.ExecuteScalarAsync());

        if (count > 0)
            throw new InvalidOperationException("Import cancelled. The cereals table already contains data.");

        const string sql = """
            INSERT INTO cereals
            (
                name, mfr, type, calories, protein, fat, sodium,
                fiber, carbo, sugars, potass, vitamins, shelf,
                weight, cups, rating
            )
            VALUES
            (
                @name, @mfr, @type, @calories, @protein, @fat, @sodium,
                @fiber, @carbo, @sugars, @potass, @vitamins, @shelf,
                @weight, @cups, @rating
            );
            """;

        foreach (var cereal in cerealList)
        {
            await using var command = new NpgsqlCommand(
                sql,
                connection,
                transaction);

            AddCerealParameters(command, cereal);

            await command.ExecuteNonQueryAsync();
        }

        await transaction.CommitAsync();

        return cerealList.Count;
    }

    private static void AddCerealParameters(
        NpgsqlCommand command,
        Cereal cereal)
    {
        command.Parameters.AddWithValue("@name", cereal.Name);
        command.Parameters.AddWithValue("@mfr", cereal.Mfr);
        command.Parameters.AddWithValue("@type", cereal.Type);
        command.Parameters.AddWithValue("@calories", cereal.Calories);
        command.Parameters.AddWithValue("@protein", cereal.Protein);
        command.Parameters.AddWithValue("@fat", cereal.Fat);
        command.Parameters.AddWithValue("@sodium", cereal.Sodium);
        command.Parameters.AddWithValue("@fiber", cereal.Fiber);
        command.Parameters.AddWithValue("@carbo", cereal.Carbo);
        command.Parameters.AddWithValue("@sugars", cereal.Sugars);
        command.Parameters.AddWithValue("@potass", cereal.Potass);
        command.Parameters.AddWithValue("@vitamins", cereal.Vitamins);
        command.Parameters.AddWithValue("@shelf", cereal.Shelf);
        command.Parameters.AddWithValue("@weight", cereal.Weight);
        command.Parameters.AddWithValue("@cups", cereal.Cups);
        command.Parameters.AddWithValue("@rating", cereal.Rating);
    }

    private static Cereal ReadCereal(NpgsqlDataReader reader)
    {
        return new Cereal
        {
            Id = Convert.ToInt32(reader["id"]),
            Name = Convert.ToString(reader["name"])!,
            Mfr = Convert.ToString(reader["mfr"])!,
            Type = Convert.ToString(reader["type"])!,
            Calories = Convert.ToInt32(reader["calories"]),
            Protein = Convert.ToInt32(reader["protein"]),
            Fat = Convert.ToInt32(reader["fat"]),
            Sodium = Convert.ToInt32(reader["sodium"]),
            Fiber = Convert.ToDecimal(reader["fiber"]),
            Carbo = Convert.ToDecimal(reader["carbo"]),
            Sugars = Convert.ToInt32(reader["sugars"]),
            Potass = Convert.ToInt32(reader["potass"]),
            Vitamins = Convert.ToInt32(reader["vitamins"]),
            Shelf = Convert.ToInt32(reader["shelf"]),
            Weight = Convert.ToDecimal(reader["weight"]),
            Cups = Convert.ToDecimal(reader["cups"]),
            Rating = Convert.ToDecimal(reader["rating"])
        };
    }
}
