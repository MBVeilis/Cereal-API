using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Cereal_API.src.controllers;
using Cereal_API.src.models;
using Cereal_API.src.services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;

namespace Cereal_API_Test.Tests;

[TestClass]
public class AuthControllerTests
{
    private AuthController _controller = null!;
    private Mock<IUserService> _userServiceMock = null!;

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
            ["Jwt:Key"] = key,
            ["Jwt:Issuer"] = "CerealApiTests",
            ["Jwt:Audience"] = "CerealApiTestUsers",
            ["Jwt:ExpiresInMinutes"] = "60",
            ["Setup:Key"] = "TestSetupKey"
        };

        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();

        _userServiceMock = new Mock<IUserService>();

        _userServiceMock
            .Setup(service => service.AuthenticateAsync(Username, Password))
            .ReturnsAsync(new User
            {
                Id = 1,
                Username = Username,
                Role = "Admin"
            });

        _controller = new AuthController(
            configuration,
            _userServiceMock.Object
        );
    }

    [TestMethod]
    public async Task Login_ShouldReturnOk_WhenCredentialsAreCorrect()
    {
        // Arrange
        var request = new LoginRequest
        {
            Username = Username,
            Password = Password
        };

        // Act
        var result = await _controller.Login(request);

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

        _userServiceMock.Verify(
            service => service.AuthenticateAsync(Username, Password),
            Times.Once
        );
    }

    [TestMethod]
    public async Task Login_ShouldReturnUnauthorized_WhenUsernameIsIncorrect()
    {
        // Arrange
        var request = new LoginRequest
        {
            Username = "wronguser",
            Password = Password
        };

        _userServiceMock
            .Setup(service => service.AuthenticateAsync("wronguser", Password))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _controller.Login(request);

        // Assert
        Assert.IsInstanceOfType<UnauthorizedObjectResult>(result);
    }

    [TestMethod]
    public async Task Login_ShouldReturnUnauthorized_WhenPasswordIsIncorrect()
    {
        // Arrange
        var request = new LoginRequest
        {
            Username = Username,
            Password = "wrongpassword"
        };

        _userServiceMock
            .Setup(service => service.AuthenticateAsync(Username, "wrongpassword"))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _controller.Login(request);

        // Assert
        Assert.IsInstanceOfType<UnauthorizedObjectResult>(result);
    }

    [TestMethod]
    public async Task Login_ShouldGenerateValidJwtToken_WhenCredentialsAreCorrect()
    {
        // Arrange
        var request = new LoginRequest
        {
            Username = Username,
            Password = Password
        };

        // Act
        var result = await _controller.Login(request);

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

        Assert.IsTrue(
            token.Claims.Any(claim =>
                claim.Type == ClaimTypes.NameIdentifier &&
                claim.Value == "1"
            )
        );

        Assert.IsTrue(
            token.Claims.Any(claim =>
                claim.Type == ClaimTypes.Role &&
                claim.Value == "Admin"
            )
        );

        Assert.IsTrue(token.ValidTo > DateTime.UtcNow);
    }
}