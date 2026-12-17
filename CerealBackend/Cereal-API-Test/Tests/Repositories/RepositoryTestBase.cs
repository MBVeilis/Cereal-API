using System.Reflection;
using Microsoft.Extensions.Configuration;
using Npgsql;
using Cereal_API.src.database;
using Cereal_API.src.repositories;

namespace Cereal_API_Test.Tests.Repositories;

public abstract class RepositoryTestBase
{
    protected CerealRepository Repository { get; private set; } = null!;
    protected UserRepository UserRepository { get; private set; } = null!;

    [TestInitialize]
    public async Task InitializeRepositoryTest()
    {
        // Load User Secrets from the test project.
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets(Assembly.GetExecutingAssembly())
            .AddEnvironmentVariables()
            .Build();

        var connectionString =
            configuration.GetConnectionString("CerealDatabase");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Test database connection string is missing.");
        }

        // Safety check: Never allow tests to modify the production database.
        var connectionBuilder =
            new NpgsqlConnectionStringBuilder(connectionString);

        if (connectionBuilder.Database != "CerealDatabase_Test")
        {
            throw new InvalidOperationException(
                "Repository tests can only run against CerealDatabase_Test.");
        }

        var database = new DatabaseConnection(configuration);

        // Clear both test tables before every test.
        await using var connection = database.CreateConnection();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(
            "TRUNCATE TABLE cereals, users RESTART IDENTITY CASCADE;",
            connection);

        await command.ExecuteNonQueryAsync();

        Repository = new CerealRepository(database);
        UserRepository = new UserRepository(database);
    }
}