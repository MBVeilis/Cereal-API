using System.Net;
using System.Net.Http.Headers;

namespace Cereal_API_Test.Tests.Integration;

[TestClass]
[DoNotParallelize]
public class UserAuthorizationTests
{
    private CerealApiFactory _factory = null!;
    private HttpClient _client = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _factory = new CerealApiFactory();
        _client = _factory.CreateClient();
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _client?.Dispose();
        _factory?.Dispose();
    }

    [TestMethod]
    public async Task GetUsers_ReturnsUnauthorized_WhenNoTokenIsProvided()
    {
        // Act
        var response = await _client.GetAsync("/api/users");

        // Assert
        Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [TestMethod]
    public async Task GetUsers_ReturnsForbidden_WhenUserTokenIsProvided()
    {
        // Arrange
        var token = JwtTestHelper.GenerateToken(1, "testuser", "User");

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/users");

        // Assert
        Assert.AreEqual(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [TestMethod]
    public async Task GetUsers_ReturnsForbidden_WhenEditorTokenIsProvided()
    {
        // Arrange
        var token = JwtTestHelper.GenerateToken(2, "testeditor", "Editor");

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/users");

        // Assert
        Assert.AreEqual(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [TestMethod]
    public async Task GetUsers_ReturnsOk_WhenAdminTokenIsProvided()
    {
        // Arrange
        var token = JwtTestHelper.GenerateToken(3, "testadmin", "Admin");

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/users");

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
    }
}