using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Cereal_API.src.database;
using Cereal_API.src.models;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Cereal_API_Test.Tests.Integration;

[TestClass]
[DoNotParallelize]
public class CerealAuthorizationTests
{
    private CerealApiFactory _factory = null!;
    private HttpClient _client = null!;

    [TestInitialize]
    public async Task TestInitialize()
    {
        _factory = new CerealApiFactory();
        _client = _factory.CreateClient();

        // Start each test with an empty cereal table.
        var database = _factory.Services
            .GetRequiredService<DatabaseConnection>();

        await using var connection = database.CreateConnection();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(
            "TRUNCATE TABLE cereals RESTART IDENTITY CASCADE;",
            connection);

        await command.ExecuteNonQueryAsync();
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _client?.Dispose();
        _factory?.Dispose();
    }

    private void SetToken(string role)
    {
        var token = JwtTestHelper.GenerateToken(
            1, "testuser", role);

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    private static Cereal CreateTestCereal()
    {
        return new Cereal
        {
            Name = "Integration Test Cereal",
            Mfr = "K",
            Type = "C",
            Calories = 100,
            Protein = 3,
            Fat = 2,
            Sodium = 150,
            Fiber = 2.5m,
            Carbo = 10m,
            Sugars = 5,
            Potass = 100,
            Vitamins = 25,
            Shelf = 2,
            Weight = 1m,
            Cups = 0.75m,
            Rating = 50m
        };
    }

    [TestMethod]
    public async Task GetCereals_ReturnsOk_WithoutToken()
    {
        // Act
        var response = await _client.GetAsync("/api/cereals");

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
    }

    [TestMethod]
    public async Task GetCerealById_ReturnsNotFound_WithoutToken()
    {
        // Act
        var response = await _client.GetAsync("/api/cereals/999");

        // Assert
        Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
    }

    [TestMethod]
    public async Task CreateCereal_ReturnsUnauthorized_WithoutToken()
    {
        // Arrange
        var cereal = CreateTestCereal();

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/cereals", cereal);

        // Assert
        Assert.AreEqual(
            HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [TestMethod]
    public async Task CreateCereal_ReturnsForbidden_WhenUserTokenIsProvided()
    {
        // Arrange
        SetToken("User");

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/cereals", CreateTestCereal());

        // Assert
        Assert.AreEqual(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [TestMethod]
    public async Task CreateCereal_ReturnsCreated_WhenEditorTokenIsProvided()
    {
        // Arrange
        SetToken("Editor");

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/cereals", CreateTestCereal());

        // Assert
        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
    }

    [TestMethod]
    public async Task CreateCereal_ReturnsCreated_WhenAdminTokenIsProvided()
    {
        // Arrange
        SetToken("Admin");

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/cereals", CreateTestCereal());

        // Assert
        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
    }

    [TestMethod]
    public async Task DeleteCereal_ReturnsUnauthorized_WithoutToken()
    {
        // Act
        var response = await _client.DeleteAsync("/api/cereals/999");

        // Assert
        Assert.AreEqual(
            HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [TestMethod]
    public async Task DeleteCereal_ReturnsForbidden_WhenUserTokenIsProvided()
    {
        // Arrange
        SetToken("User");

        // Act
        var response = await _client.DeleteAsync("/api/cereals/999");

        // Assert
        Assert.AreEqual(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [TestMethod]
    public async Task DeleteCereal_ReturnsNoContent_WhenEditorTokenIsProvided()
    {
        // Arrange
        SetToken("Editor");

        var createResponse = await _client.PostAsJsonAsync(
            "/api/cereals", CreateTestCereal());

        Assert.AreEqual(HttpStatusCode.Created, createResponse.StatusCode);

        var createdCereal = await createResponse.Content
            .ReadFromJsonAsync<Cereal>();

        Assert.IsNotNull(createdCereal);

        // Act
        var response = await _client.DeleteAsync(
            $"/api/cereals/{createdCereal.Id}");

        // Assert
        Assert.AreEqual(HttpStatusCode.NoContent, response.StatusCode);
    }

    [TestMethod]
    public async Task DeleteCereal_ReturnsNoContent_WhenAdminTokenIsProvided()
    {
        // Arrange
        SetToken("Admin");

        var createResponse = await _client.PostAsJsonAsync(
            "/api/cereals", CreateTestCereal());

        Assert.AreEqual(HttpStatusCode.Created, createResponse.StatusCode);

        var createdCereal = await createResponse.Content
            .ReadFromJsonAsync<Cereal>();

        Assert.IsNotNull(createdCereal);

        // Act
        var response = await _client.DeleteAsync(
            $"/api/cereals/{createdCereal.Id}");

        // Assert
        Assert.AreEqual(HttpStatusCode.NoContent, response.StatusCode);
    }

    [TestMethod]
    public async Task UpdateCereal_WithEditorRole_ReturnsOk()
    {
        SetToken("Editor");

        // Create a cereal first.
        var cereal = CreateTestCereal();
        cereal.Name = "Original Cereal";

        var createResponse = await _client.PostAsJsonAsync(
            "/api/cereals", cereal);

        Assert.AreEqual(
            HttpStatusCode.Created,
            createResponse.StatusCode);

        var createdCereal =
            await createResponse.Content.ReadFromJsonAsync<Cereal>();

        Assert.IsNotNull(createdCereal);

        // Update the existing cereal.
        createdCereal.Name = "Updated by Editor";
        createdCereal.Calories = 150;

        var updateResponse = await _client.PostAsJsonAsync(
            "/api/cereals", createdCereal);

        Assert.AreEqual(
            HttpStatusCode.OK,
            updateResponse.StatusCode);

        // Verify that the changes were saved.
        var getResponse = await _client.GetAsync(
            $"/api/cereals/{createdCereal.Id}");

        var updatedCereal =
            await getResponse.Content.ReadFromJsonAsync<Cereal>();

        Assert.IsNotNull(updatedCereal);
        Assert.AreEqual("Updated by Editor", updatedCereal.Name);
        Assert.AreEqual(150, updatedCereal.Calories);
    }

    [TestMethod]
    public async Task UpdateCereal_WithAdminRole_ReturnsOk()
    {
        SetToken("Admin");

        // Create a cereal first.
        var cereal = CreateTestCereal();
        cereal.Name = "Original Cereal";

        var createResponse = await _client.PostAsJsonAsync(
            "/api/cereals", cereal);

        Assert.AreEqual(
            HttpStatusCode.Created,
            createResponse.StatusCode);

        var createdCereal =
            await createResponse.Content.ReadFromJsonAsync<Cereal>();

        Assert.IsNotNull(createdCereal);

        // Update the existing cereal.
        createdCereal.Name = "Updated by Admin";
        createdCereal.Calories = 200;

        var updateResponse = await _client.PostAsJsonAsync(
            "/api/cereals", createdCereal);

        Assert.AreEqual(
            HttpStatusCode.OK,
            updateResponse.StatusCode);

        // Verify that the changes were saved.
        var getResponse = await _client.GetAsync(
            $"/api/cereals/{createdCereal.Id}");

        var updatedCereal =
            await getResponse.Content.ReadFromJsonAsync<Cereal>();

        Assert.IsNotNull(updatedCereal);
        Assert.AreEqual("Updated by Admin", updatedCereal.Name);
        Assert.AreEqual(200, updatedCereal.Calories);
    }

    [TestMethod]
    public async Task SaveCereal_WithNegativeId_ReturnsBadRequest()
    {
        SetToken("Admin");

        var cereal = CreateTestCereal();
        cereal.Id = -1;

        var response = await _client.PostAsJsonAsync(
            "/api/cereals", cereal);

        Assert.AreEqual(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [TestMethod]
    public async Task SaveCereal_WithNonExistingId_ReturnsBadRequest()
    {
        SetToken("Admin");

        var cereal = CreateTestCereal();
        cereal.Id = 99999;

        var response = await _client.PostAsJsonAsync(
            "/api/cereals", cereal);

        Assert.AreEqual(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [TestMethod]
    public async Task SaveCereal_WithIdZero_CreatesNewCereal()
    {
        SetToken("Admin");

        var cereal = CreateTestCereal();
        cereal.Id = 0;

        var response = await _client.PostAsJsonAsync(
            "/api/cereals", cereal);

        Assert.AreEqual(
            HttpStatusCode.Created,
            response.StatusCode);

        var createdCereal =
            await response.Content.ReadFromJsonAsync<Cereal>();

        Assert.IsNotNull(createdCereal);
        Assert.IsGreaterThan(0, createdCereal.Id);
        Assert.AreEqual(cereal.Name, createdCereal.Name);
    }

    [TestMethod]
    public async Task GetCerealImage_WithoutToken_ReturnsImage()
    {
        // Arrange
        SetToken("Admin");

        var cereal = CreateTestCereal();
        cereal.Mfr = "N";

        var createResponse = await _client.PostAsJsonAsync(
            "/api/cereals", cereal);

        Assert.AreEqual(
            HttpStatusCode.Created,
            createResponse.StatusCode);

        var createdCereal =
            await createResponse.Content.ReadFromJsonAsync<Cereal>();

        Assert.IsNotNull(createdCereal);

        // Remove authentication before requesting the image.
        _client.DefaultRequestHeaders.Authorization = null;

        // Act
        var imageResponse = await _client.GetAsync(
            $"/api/cereals/{createdCereal.Id}/image");

        // Assert
        Assert.AreEqual(
            HttpStatusCode.OK,
            imageResponse.StatusCode);

        Assert.AreEqual(
            "image/jpeg",
            imageResponse.Content.Headers.ContentType?.MediaType);
    }

    [TestMethod]
    public async Task GetCerealImage_WithNonExistingCereal_ReturnsNotFound()
    {
        // Act
        var response = await _client.GetAsync(
            "/api/cereals/99999/image");

        // Assert
        Assert.AreEqual(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }

    [TestMethod]
    public async Task GetCerealImage_WithUnknownManufacturer_ReturnsNotFound()
    {
        // Arrange
        SetToken("Admin");

        var cereal = CreateTestCereal();
        cereal.Mfr = "X";

        var createResponse = await _client.PostAsJsonAsync("/api/cereals", cereal);

        Assert.AreEqual(HttpStatusCode.Created, createResponse.StatusCode);

        var createdCereal = await createResponse.Content.ReadFromJsonAsync<Cereal>();
        Assert.IsNotNull(createdCereal);

        // GET image skal testes uden login
        _client.DefaultRequestHeaders.Authorization = null;

        // Act
        var imageResponse = await _client.GetAsync(
            $"/api/cereals/{createdCereal.Id}/image");

        // Assert
        Assert.AreEqual(HttpStatusCode.NotFound, imageResponse.StatusCode);
    }
}