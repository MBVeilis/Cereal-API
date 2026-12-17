using System.Security.Claims;
using Cereal_API.src.controllers;
using Cereal_API.src.models;
using Cereal_API.src.models.DTO;
using Cereal_API.src.services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Cereal_API_Test.Tests;

[TestClass]
public class UserControllerTests
{
    private Mock<IUserService> _userServiceMock = null!;
    private UserController _controller = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _userServiceMock = new Mock<IUserService>();
        _controller = new UserController(_userServiceMock.Object);
    }

    [TestMethod]
    public async Task GetAllUsers_ShouldReturnUsers()
    {
        // Arrange
        var users = new List<User>
        {
            CreateUser(1, "admin", "Admin"),
            CreateUser(2, "editor", "Editor")
        };

        _userServiceMock
            .Setup(service => service.GetAllUsersAsync())
            .ReturnsAsync(users);

        // Act
        var result = await _controller.GetAllUsers();

        // Assert
        var okResult = result as OkObjectResult;

        Assert.IsNotNull(okResult);

        var response = okResult.Value as IEnumerable<UserResponseDTO>;

        Assert.IsNotNull(response);
        Assert.AreEqual(2, response.Count());

        _userServiceMock.Verify(
            service => service.GetAllUsersAsync(),
            Times.Once
        );
    }

    [TestMethod]
    public async Task GetUserById_ShouldReturnUser_WhenUserExists()
    {
        // Arrange
        var user = CreateUser(1, "admin", "Admin");

        _userServiceMock
            .Setup(service => service.GetByIdAsync(1))
            .ReturnsAsync(user);

        // Act
        var result = await _controller.GetUserById(1);

        // Assert
        var okResult = result as OkObjectResult;

        Assert.IsNotNull(okResult);

        var response = okResult.Value as UserResponseDTO;

        Assert.IsNotNull(response);
        Assert.AreEqual(1, response.Id);
        Assert.AreEqual("admin", response.Username);
        Assert.AreEqual("Admin", response.Role);
    }

    [TestMethod]
    public async Task GetUserById_ShouldReturnNotFound_WhenUserDoesNotExist()
    {
        // Arrange
        _userServiceMock
            .Setup(service => service.GetByIdAsync(999))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _controller.GetUserById(999);

        // Assert
        Assert.IsInstanceOfType(
            result,
            typeof(NotFoundObjectResult)
        );
    }

    [TestMethod]
    public async Task CreateUser_ShouldReturnCreated_WhenUserIsCreated()
    {
        // Arrange
        var user = CreateUser(1, "newuser", "User");

        _userServiceMock
            .Setup(service => service.CreateAsync(
                "newuser",
                "Password123!",
                "User"
            ))
            .ReturnsAsync(user);

        var request = new CreateUserRequestDTO
        {
            Username = "newuser",
            Password = "Password123!",
            Role = "User"
        };

        // Act
        var result = await _controller.CreateUser(request);

        // Assert
        var createdResult = result as CreatedAtActionResult;

        Assert.IsNotNull(createdResult);
        Assert.AreEqual(nameof(UserController.GetUserById), createdResult.ActionName);

        var response = createdResult.Value as UserResponseDTO;

        Assert.IsNotNull(response);
        Assert.AreEqual("newuser", response.Username);
        Assert.AreEqual("User", response.Role);
    }

    [TestMethod]
    public async Task CreateUser_ShouldReturnBadRequest_WhenRequestIsInvalid()
    {
        // Arrange
        _userServiceMock
            .Setup(service => service.CreateAsync(
                "",
                "Password123!",
                "User"
            ))
            .ThrowsAsync(new ArgumentException("Username is required."));

        var request = new CreateUserRequestDTO
        {
            Username = "",
            Password = "Password123!",
            Role = "User"
        };

        // Act
        var result = await _controller.CreateUser(request);

        // Assert
        Assert.IsInstanceOfType(
            result,
            typeof(BadRequestObjectResult)
        );
    }

    [TestMethod]
    public async Task UpdateUser_ShouldReturnOk_WhenUserIsUpdated()
    {
        // Arrange
        var user = CreateUser(1, "updateduser", "Editor");

        _userServiceMock
            .Setup(service => service.UpdateAsync(
                1,
                "updateduser",
                "Editor",
                null
            ))
            .ReturnsAsync(user);

        var request = new UpdateUserRequestDTO
        {
            Username = "updateduser",
            Role = "Editor",
            Password = null
        };

        // Act
        var result = await _controller.UpdateUser(1, request);

        // Assert
        var okResult = result as OkObjectResult;

        Assert.IsNotNull(okResult);

        var response = okResult.Value as UserResponseDTO;

        Assert.IsNotNull(response);
        Assert.AreEqual("updateduser", response.Username);
        Assert.AreEqual("Editor", response.Role);
    }

    [TestMethod]
    public async Task UpdateUser_ShouldReturnNotFound_WhenUserDoesNotExist()
    {
        // Arrange
        _userServiceMock
            .Setup(service => service.UpdateAsync(
                999,
                "updateduser",
                "User",
                null
            ))
            .ReturnsAsync((User?)null);

        var request = new UpdateUserRequestDTO
        {
            Username = "updateduser",
            Role = "User"
        };

        // Act
        var result = await _controller.UpdateUser(999, request);

        // Assert
        Assert.IsInstanceOfType(
            result,
            typeof(NotFoundObjectResult)
        );
    }

    [TestMethod]
    public async Task UpdateUser_ShouldReturnBadRequest_WhenRequestIsInvalid()
    {
        // Arrange
        _userServiceMock
            .Setup(service => service.UpdateAsync(
                1,
                "",
                "User",
                null
            ))
            .ThrowsAsync(new ArgumentException("Username is required."));

        var request = new UpdateUserRequestDTO
        {
            Username = "",
            Role = "User"
        };

        // Act
        var result = await _controller.UpdateUser(1, request);

        // Assert
        Assert.IsInstanceOfType(
            result,
            typeof(BadRequestObjectResult)
        );
    }

    [TestMethod]
    public async Task UpdateUser_ShouldReturnConflict_WhenLastAdminIsDemoted()
    {
        // Arrange
        _userServiceMock
            .Setup(service => service.UpdateAsync(
                1,
                "admin",
                "User",
                null
            ))
            .ThrowsAsync(
                new InvalidOperationException("The last Admin cannot be demoted.")
            );

        var request = new UpdateUserRequestDTO
        {
            Username = "admin",
            Role = "User"
        };

        // Act
        var result = await _controller.UpdateUser(1, request);

        // Assert
        Assert.IsInstanceOfType(
            result,
            typeof(ConflictObjectResult)
        );
    }

    [TestMethod]
    public async Task DeleteUser_ShouldReturnNoContent_WhenUserIsDeleted()
    {
        // Arrange
        SetCurrentUser(1);

        _userServiceMock
            .Setup(service => service.DeleteAsync(2))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.DeleteUser(2);

        // Assert
        Assert.IsInstanceOfType(
            result,
            typeof(NoContentResult)
        );

        _userServiceMock.Verify(
            service => service.DeleteAsync(2),
            Times.Once
        );
    }

    [TestMethod]
    public async Task DeleteUser_ShouldReturnNotFound_WhenUserDoesNotExist()
    {
        // Arrange
        SetCurrentUser(1);

        _userServiceMock
            .Setup(service => service.DeleteAsync(999))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.DeleteUser(999);

        // Assert
        Assert.IsInstanceOfType(
            result,
            typeof(NotFoundObjectResult)
        );
    }

    [TestMethod]
    public async Task DeleteUser_ShouldReturnBadRequest_WhenAdminDeletesOwnAccount()
    {
        // Arrange
        SetCurrentUser(1);

        // Act
        var result = await _controller.DeleteUser(1);

        // Assert
        Assert.IsInstanceOfType(
            result,
            typeof(BadRequestObjectResult)
        );

        _userServiceMock.Verify(
            service => service.DeleteAsync(It.IsAny<int>()),
            Times.Never
        );
    }

    [TestMethod]
    public async Task DeleteUser_ShouldReturnConflict_WhenDeletingLastAdmin()
    {
        // Arrange
        SetCurrentUser(1);

        _userServiceMock
            .Setup(service => service.DeleteAsync(2))
            .ThrowsAsync(
                new InvalidOperationException("The last Admin cannot be deleted.")
            );

        // Act
        var result = await _controller.DeleteUser(2);

        // Assert
        Assert.IsInstanceOfType(
            result,
            typeof(ConflictObjectResult)
        );
    }

    [TestMethod]
    public async Task GetAllUsers_ShouldNotExposePasswordHash()
    {
        // Arrange
        var user = CreateUser(1, "admin", "Admin");

        _userServiceMock
            .Setup(service => service.GetAllUsersAsync())
            .ReturnsAsync(new List<User> { user });

        // Act
        var result = await _controller.GetAllUsers();

        // Assert
        var okResult = result as OkObjectResult;

        Assert.IsNotNull(okResult);

        var response = okResult.Value as IEnumerable<UserResponseDTO>;

        Assert.IsNotNull(response);

        var returnedUser = response.First();

        Assert.IsFalse(
            returnedUser.GetType().GetProperties()
                .Any(property => property.Name == "PasswordHash")
        );
    }

    private void SetCurrentUser(int userId)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString())
        };

        var identity = new ClaimsIdentity(claims, "TestAuthentication");

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
            }
        };
    }

    private static User CreateUser(int id, string username, string role)
    {
        return new User
        {
            Id = id,
            Username = username,
            Role = role,
            PasswordHash = "TestPasswordHash",
            CreatedAt = DateTime.UtcNow
        };
    }
}