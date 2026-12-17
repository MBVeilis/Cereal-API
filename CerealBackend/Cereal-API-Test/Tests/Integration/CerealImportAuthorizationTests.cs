using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Cereal_API.src.database;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Cereal_API_Test.Tests.Integration;

[TestClass]
[DoNotParallelize]
public class CerealImportAuthorizationTests
{
    private CerealApiFactory _factory = null!;
    private HttpClient _client = null!;

    [TestInitialize]
    public async Task Initialize()
    {
        _factory = new CerealApiFactory();

        var database = _factory.Services
            .GetRequiredService<DatabaseConnection>();

        await using var connection = database.CreateConnection();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(
            "TRUNCATE TABLE cereals RESTART IDENTITY CASCADE;",
            connection);

        await command.ExecuteNonQueryAsync();

        _client = _factory.CreateClient();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _client?.Dispose();
        _factory?.Dispose();
    }

    private void SetToken(string role)
    {
        var token = JwtTestHelper.GenerateToken(
            1,
            "testuser",
            role);

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    [TestMethod]
    public async Task ImportCereals_WithoutToken_ReturnsUnauthorized()
    {
        var response = await _client.PostAsync(
            "/api/cereals/import", null);

        Assert.AreEqual(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [TestMethod]
    public async Task ImportCereals_WithUserRole_ReturnsForbidden()
    {
        SetToken("User");

        var response = await _client.PostAsync(
            "/api/cereals/import", null);

        Assert.AreEqual(
            HttpStatusCode.Forbidden,
            response.StatusCode);
    }

    [TestMethod]
    public async Task ImportCereals_WithEditorRole_ReturnsForbidden()
    {
        SetToken("Editor");

        var response = await _client.PostAsync(
            "/api/cereals/import", null);

        Assert.AreEqual(
            HttpStatusCode.Forbidden,
            response.StatusCode);
    }


    [TestMethod]
    public async Task ImportCereals_WithAdminRole_ImportsCereals()
    {
        SetToken("Admin");

        var response = await _client.PostAsync(
            "/api/cereals/import", null);

        Assert.AreEqual(
            HttpStatusCode.OK,
            response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<ImportResult>();

        Assert.IsNotNull(result);
        Assert.AreEqual(77, result.Imported);

        // Verify that the cereals were actually saved in the database.
        var database = _factory.Services
            .GetRequiredService<DatabaseConnection>();

        await using var connection = database.CreateConnection();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(
            "SELECT COUNT(*) FROM cereals",
            connection);

        var count = Convert.ToInt32(
            await command.ExecuteScalarAsync());

        Assert.AreEqual(77, count);
    }

    [TestMethod]
    public async Task ImportCereals_WithAdminRole_WhenDatabaseContainsData_ReturnsConflict()
    {
        SetToken("Admin");

        // First import should succeed.
        var firstResponse = await _client.PostAsync(
            "/api/cereals/import", null);

        Assert.AreEqual(
            HttpStatusCode.OK,
            firstResponse.StatusCode);

        // Second import should be rejected.
        var secondResponse = await _client.PostAsync(
            "/api/cereals/import", null);

        Assert.AreEqual(
            HttpStatusCode.Conflict,
            secondResponse.StatusCode);
    }

    private class ImportResult
    {
        public string Message { get; set; } = string.Empty;
        public int Imported { get; set; }
    }

}