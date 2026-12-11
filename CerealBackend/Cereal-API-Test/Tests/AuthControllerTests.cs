using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Cereal_API.src.controllers;
using Cereal_API.src.models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace Cereal_API_Test.Tests;

[TestClass]
public class AuthControllerTests
{
    private AuthController _controller = null!;

    private const string Username = "testuser";
    private const string Password = "testpassword";

    [TestInitialize]
    public void TestInitialize()
    {
        var key = Convert.ToBase64String(
            Encoding.UTF8.GetBytes("ThisIsATestSecretKeyWith32Bytes!")
        );

        var settings = new Dictionary<string, string?>
        {
            ["Jwt:Username"] = Username,
            ["Jwt:Password"] = Password,
            ["Jwt:Key"] = key,
            ["Jwt:Issuer"] = "CerealApiTests",
            ["Jwt:Audience"] = "CerealApiTestUsers",
            ["Jwt:ExpiresInMinutes"] = "60"
        };

        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();

        _controller = new AuthController(configuration);
    }

    [TestMethod]
    public void Login_ShouldReturnOk_WhenCredentialsAreCorrect()
    {
        // Arrange
        var request = new LoginRequest
        {
            Username = Username,
            Password = Password
        };

        // Act
        var result = _controller.Login(request);

        // Assert
        var okResult = result as OkObjectResult;

        Assert.IsNotNull(okResult);
        Assert.AreEqual(200, okResult.StatusCode);

        var response = okResult.Value!;

        var accessToken = response.GetType()
            .GetProperty("accessToken")!
            .GetValue(response) as string;

        var tokenType = response.GetType()
            .GetProperty("tokenType")!
            .GetValue(response) as string;

        Assert.IsFalse(string.IsNullOrWhiteSpace(accessToken));
        Assert.AreEqual("Bearer", tokenType);
    }

    [TestMethod]
    public void Login_ShouldReturnUnauthorized_WhenUsernameIsIncorrect()
    {
        // Arrange
        var request = new LoginRequest
        {
            Username = "wronguser",
            Password = Password
        };

        // Act
        var result = _controller.Login(request);

        // Assert
        Assert.IsInstanceOfType(result, typeof(UnauthorizedObjectResult));
    }

    [TestMethod]
    public void Login_ShouldReturnUnauthorized_WhenPasswordIsIncorrect()
    {
        // Arrange
        var request = new LoginRequest
        {
            Username = Username,
            Password = "wrongpassword"
        };

        // Act
        var result = _controller.Login(request);

        // Assert
        Assert.IsInstanceOfType(result, typeof(UnauthorizedObjectResult));
    }

    [TestMethod]
    public void Login_ShouldGenerateValidJwtToken_WhenCredentialsAreCorrect()
    {
        // Arrange
        var request = new LoginRequest
        {
            Username = Username,
            Password = Password
        };

        // Act
        var result = _controller.Login(request);

        // Assert
        var okResult = result as OkObjectResult;

        Assert.IsNotNull(okResult);

        var response = okResult.Value!;

        var accessToken = response.GetType()
            .GetProperty("accessToken")!
            .GetValue(response) as string;

        Assert.IsNotNull(accessToken);

        var handler = new JwtSecurityTokenHandler();
        var token = handler.ReadJwtToken(accessToken);

        Assert.AreEqual("CerealApiTests", token.Issuer);
        Assert.IsTrue(token.Audiences.Contains("CerealApiTestUsers"));

        Assert.IsTrue(
            token.Claims.Any(claim =>
                claim.Type == ClaimTypes.Name &&
                claim.Value == Username
            )
        );

        Assert.IsTrue(token.ValidTo > DateTime.UtcNow);
    }
}