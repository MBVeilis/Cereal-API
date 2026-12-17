using System.Reflection;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.TestHost;
using Npgsql;

namespace Cereal_API_Test.Tests.Integration;

public class CerealApiFactory : WebApplicationFactory<Program>
{
    private readonly Dictionary<string, string?> _originalEnvironmentVariables = new();

    private const string TestJwtKey =
        "0123456789ABCDEF0123456789ABCDEF";

    public CerealApiFactory()
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets(Assembly.GetExecutingAssembly())
            .AddEnvironmentVariables()
            .Build();

        var connectionString =
            configuration.GetConnectionString("CerealDatabase")
            ?? throw new InvalidOperationException(
                "Test database connection string is missing.");

        var connectionBuilder =
            new NpgsqlConnectionStringBuilder(connectionString);

        if (connectionBuilder.Database != "CerealDatabase_Test")
        {
            throw new InvalidOperationException(
                "Integration tests can only run against CerealDatabase_Test.");
        }

        // Set test configuration before WebApplicationFactory starts Program.cs.
        SetEnvironmentVariable(
            "ConnectionStrings__CerealDatabase", connectionString);

        SetEnvironmentVariable(
            "Jwt__Key",
            Convert.ToBase64String(Encoding.UTF8.GetBytes(TestJwtKey)));

        SetEnvironmentVariable(
            "Jwt__Issuer", "CerealApiIntegrationTests");

        SetEnvironmentVariable(
            "Jwt__Audience", "CerealApiIntegrationTestUsers");

        SetEnvironmentVariable(
            "Jwt__ExpiresInMinutes", "60");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.UseContentRoot(AppContext.BaseDirectory);

        var webRootPath = Path.GetFullPath(
            Path.Combine(
                AppContext.BaseDirectory,
                "../../../../Cereal-API/wwwroot"
            )
        );

        builder.UseWebRoot(webRootPath);
    }

    private void SetEnvironmentVariable(string name, string value)
    {
        _originalEnvironmentVariables[name] =
            Environment.GetEnvironmentVariable(name);

        Environment.SetEnvironmentVariable(name, value);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            foreach (var variable in _originalEnvironmentVariables)
            {
                Environment.SetEnvironmentVariable(
                    variable.Key, variable.Value);
            }
        }

        base.Dispose(disposing);
    }
}