using Cereal_API.src.models;
using Cereal_API.src.repositories.Interfaces;
using Cereal_API.src.services;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace Cereal_API_Test.Tests;

[TestClass]
public class UserServiceTests
{
    private Mock<IUserRepository> _repositoryMock = null!;
    private UserService _userService = null!;
    private readonly PasswordHasher<User> _passwordHasher = new();

    [TestInitialize]
    public void TestInitialize()
    {
        _repositoryMock = new Mock<IUserRepository>();
        _userService = new UserService(_repositoryMock.Object);
    }

    [TestMethod]
    public async Task GetByUsernameAsync_ShouldReturnUserFromRepository()
    {
        // Arrange
        var user = new User { Id = 1, Username = "admin", Role = "Admin" };

        _repositoryMock
            .Setup(repository => repository.GetByUsernameAsync("admin"))
            .ReturnsAsync(user);

        // Act
        var result = await _userService.GetByUsernameAsync("admin");

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual("admin", result.Username);

        _repositoryMock.Verify(
            repository => repository.GetByUsernameAsync("admin"),
            Times.Once
        );
    }

    [TestMethod]
    public async Task GetByUsernameAsync_ShouldReturnNull_WhenUserDoesNotExist()
    {
        // Arrange
        _repositoryMock
            .Setup(repository => repository.GetByUsernameAsync("unknown"))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _userService.GetByUsernameAsync("unknown");

        // Assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task GetByIdAsync_ShouldReturnUserFromRepository()
    {
        // Arrange
        var user = new User { Id = 1, Username = "admin" };

        _repositoryMock
            .Setup(repository => repository.GetUserByIdAsync(1))
            .ReturnsAsync(user);

        // Act
        var result = await _userService.GetByIdAsync(1);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(1, result.Id);
    }

    [TestMethod]
    public async Task GetByIdAsync_ShouldReturnNull_WhenUserDoesNotExist()
    {
        // Arrange
        _repositoryMock
            .Setup(repository => repository.GetUserByIdAsync(999))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _userService.GetByIdAsync(999);

        // Assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task GetAllUsersAsync_ShouldReturnUsersFromRepository()
    {
        // Arrange
        var users = new List<User>
        {
            new() { Id = 1, Username = "admin", Role = "Admin" },
            new() { Id = 2, Username = "editor", Role = "Editor" },
            new() { Id = 3, Username = "user", Role = "User" }
        };

        _repositoryMock
            .Setup(repository => repository.GetAllUsersAsync())
            .ReturnsAsync(users);

        // Act
        var result = await _userService.GetAllUsersAsync();

        // Assert
        Assert.AreEqual(3, result.Count());

        _repositoryMock.Verify(
            repository => repository.GetAllUsersAsync(),
            Times.Once
        );
    }

    [TestMethod]
    public async Task CreateAsync_ShouldCreateUserWithHashedPassword()
    {
        // Arrange
        User? createdUser = null;

        _repositoryMock
            .Setup(repository => repository.CreateUserAsync(It.IsAny<User>()))
            .Callback<User>(user => createdUser = user)
            .ReturnsAsync(1);

        _repositoryMock
            .Setup(repository => repository.GetUserByIdAsync(1))
            .Returns(() => Task.FromResult(createdUser));

        // Act
        var result = await _userService.CreateAsync(
            "admin",
            "Password123!",
            "Admin"
        );

        // Assert
        Assert.IsNotNull(createdUser);
        Assert.AreEqual(1, result.Id);
        Assert.AreEqual("admin", result.Username);
        Assert.AreEqual("Admin", result.Role);

        Assert.AreNotEqual("Password123!", result.PasswordHash);

        var passwordResult = _passwordHasher.VerifyHashedPassword(
            result,
            result.PasswordHash,
            "Password123!"
        );

        Assert.AreNotEqual(
            PasswordVerificationResult.Failed,
            passwordResult
        );

        _repositoryMock.Verify(
            repository => repository.CreateUserAsync(It.IsAny<User>()),
            Times.Once
        );
    }

    [TestMethod]
    public async Task CreateAsync_ShouldTrimUsername()
    {
        // Arrange
        User? createdUser = null;

        _repositoryMock
            .Setup(repository => repository.CreateUserAsync(It.IsAny<User>()))
            .Callback<User>(user => createdUser = user)
            .ReturnsAsync(1);

        _repositoryMock
            .Setup(repository => repository.GetUserByIdAsync(1))
            .Returns(() => Task.FromResult(createdUser));

        // Act
        await _userService.CreateAsync(
            "  testuser  ",
            "Password123!",
            "User"
        );

        // Assert
        Assert.IsNotNull(createdUser);
        Assert.AreEqual("testuser", createdUser.Username);
    }

    [TestMethod]
    public async Task CreateAsync_ShouldThrowException_WhenUsernameIsEmpty()
    {
        // Act & Assert
        await AssertArgumentExceptionAsync(
            () => _userService.CreateAsync("", "Password123!", "User")
        );
    }

    [TestMethod]
    public async Task CreateAsync_ShouldThrowException_WhenUsernameExceeds50Characters()
    {
        // Arrange
        var username = new string('a', 51);

        // Act & Assert
        await AssertArgumentExceptionAsync(
            () => _userService.CreateAsync(username, "Password123!", "User")
        );
    }

    [TestMethod]
    public async Task CreateAsync_ShouldThrowException_WhenPasswordIsTooShort()
    {
        // Act & Assert
        await AssertArgumentExceptionAsync(
            () => _userService.CreateAsync("testuser", "short", "User")
        );
    }

    [TestMethod]
    public async Task CreateAsync_ShouldThrowException_WhenRoleIsInvalid()
    {
        // Act & Assert
        await AssertArgumentExceptionAsync(
            () => _userService.CreateAsync("testuser", "Password123!", "Manager")
        );
    }

    [TestMethod]
    public async Task UpdateAsync_ShouldUpdateUserSuccessfully()
    {
        // Arrange
        var user = CreateUser(1, "oldname", "User");

        _repositoryMock
            .Setup(repository => repository.GetUserByIdAsync(1))
            .ReturnsAsync(user);

        _repositoryMock
            .Setup(repository => repository.UpdateUserAsync(user))
            .ReturnsAsync(true);

        // Act
        var result = await _userService.UpdateAsync(
            1,
            "newname",
            "Editor",
            null
        );

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual("newname", result.Username);
        Assert.AreEqual("Editor", result.Role);

        _repositoryMock.Verify(
            repository => repository.UpdateUserAsync(user),
            Times.Once
        );
    }

    [TestMethod]
    public async Task UpdateAsync_ShouldReturnNull_WhenUserDoesNotExist()
    {
        // Arrange
        _repositoryMock
            .Setup(repository => repository.GetUserByIdAsync(999))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _userService.UpdateAsync(
            999,
            "newname",
            "User",
            null
        );

        // Assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task UpdateAsync_ShouldChangePassword_WhenNewPasswordIsProvided()
    {
        // Arrange
        var user = CreateUser(1, "testuser", "User");

        var oldPasswordHash = user.PasswordHash;

        _repositoryMock
            .Setup(repository => repository.GetUserByIdAsync(1))
            .ReturnsAsync(user);

        _repositoryMock
            .Setup(repository => repository.UpdateUserAsync(user))
            .ReturnsAsync(true);

        // Act
        var result = await _userService.UpdateAsync(
            1,
            "testuser",
            "User",
            "NewPassword123!"
        );

        // Assert
        Assert.IsNotNull(result);
        Assert.AreNotEqual(oldPasswordHash, result.PasswordHash);

        var passwordResult = _passwordHasher.VerifyHashedPassword(
            result,
            result.PasswordHash,
            "NewPassword123!"
        );

        Assert.AreNotEqual(
            PasswordVerificationResult.Failed,
            passwordResult
        );
    }

    [TestMethod]
    public async Task UpdateAsync_ShouldKeepOldPassword_WhenPasswordIsNotProvided()
    {
        // Arrange
        var user = CreateUser(1, "testuser", "User");

        var oldPasswordHash = user.PasswordHash;

        _repositoryMock
            .Setup(repository => repository.GetUserByIdAsync(1))
            .ReturnsAsync(user);

        _repositoryMock
            .Setup(repository => repository.UpdateUserAsync(user))
            .ReturnsAsync(true);

        // Act
        var result = await _userService.UpdateAsync(
            1,
            "testuser",
            "User",
            null
        );

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(oldPasswordHash, result.PasswordHash);
    }

    [TestMethod]
    public async Task UpdateAsync_ShouldThrowException_WhenLastAdminIsDemoted()
    {
        // Arrange
        var admin = CreateUser(1, "admin", "Admin");

        _repositoryMock
            .Setup(repository => repository.GetUserByIdAsync(1))
            .ReturnsAsync(admin);

        _repositoryMock
            .Setup(repository => repository.GetAllUsersAsync())
            .ReturnsAsync(new List<User> { admin });

        // Act & Assert
        await AssertInvalidOperationExceptionAsync(
            () => _userService.UpdateAsync(1, "admin", "User", null)
        );

        _repositoryMock.Verify(
            repository => repository.UpdateUserAsync(It.IsAny<User>()),
            Times.Never
        );
    }

    [TestMethod]
    public async Task UpdateAsync_ShouldReturnNull_WhenRepositoryUpdateFails()
    {
        // Arrange
        var user = CreateUser(1, "testuser", "User");

        _repositoryMock
            .Setup(repository => repository.GetUserByIdAsync(1))
            .ReturnsAsync(user);

        _repositoryMock
            .Setup(repository => repository.UpdateUserAsync(user))
            .ReturnsAsync(false);

        // Act
        var result = await _userService.UpdateAsync(
            1,
            "newname",
            "User",
            null
        );

        // Assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task DeleteAsync_ShouldReturnTrue_WhenDeleteSucceeds()
    {
        // Arrange
        var user = CreateUser(1, "testuser", "User");

        _repositoryMock
            .Setup(repository => repository.GetUserByIdAsync(1))
            .ReturnsAsync(user);

        _repositoryMock
            .Setup(repository => repository.DeleteUserAsync(1))
            .ReturnsAsync(true);

        // Act
        var result = await _userService.DeleteAsync(1);

        // Assert
        Assert.IsTrue(result);

        _repositoryMock.Verify(
            repository => repository.DeleteUserAsync(1),
            Times.Once
        );
    }

    [TestMethod]
    public async Task DeleteAsync_ShouldReturnFalse_WhenUserDoesNotExist()
    {
        // Arrange
        _repositoryMock
            .Setup(repository => repository.GetUserByIdAsync(999))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _userService.DeleteAsync(999);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public async Task DeleteAsync_ShouldThrowException_WhenDeletingLastAdmin()
    {
        // Arrange
        var admin = CreateUser(1, "admin", "Admin");

        _repositoryMock
            .Setup(repository => repository.GetUserByIdAsync(1))
            .ReturnsAsync(admin);

        _repositoryMock
            .Setup(repository => repository.GetAllUsersAsync())
            .ReturnsAsync(new List<User> { admin });

        // Act & Assert
        await AssertInvalidOperationExceptionAsync(
            () => _userService.DeleteAsync(1)
        );

        _repositoryMock.Verify(
            repository => repository.DeleteUserAsync(1),
            Times.Never
        );
    }

    [TestMethod]
    public async Task DeleteAsync_ShouldDeleteAdmin_WhenAnotherAdminExists()
    {
        // Arrange
        var admin = CreateUser(1, "admin1", "Admin");
        var secondAdmin = CreateUser(2, "admin2", "Admin");

        _repositoryMock
            .Setup(repository => repository.GetUserByIdAsync(1))
            .ReturnsAsync(admin);

        _repositoryMock
            .Setup(repository => repository.GetAllUsersAsync())
            .ReturnsAsync(new List<User> { admin, secondAdmin });

        _repositoryMock
            .Setup(repository => repository.DeleteUserAsync(1))
            .ReturnsAsync(true);

        // Act
        var result = await _userService.DeleteAsync(1);

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public async Task AuthenticateAsync_ShouldReturnUser_WhenCredentialsAreCorrect()
    {
        // Arrange
        var user = CreateUser(1, "admin", "Admin");

        _repositoryMock
            .Setup(repository => repository.GetByUsernameAsync("admin"))
            .ReturnsAsync(user);

        // Act
        var result = await _userService.AuthenticateAsync(
            "admin",
            "Password123!"
        );

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual("admin", result.Username);
    }

    [TestMethod]
    public async Task AuthenticateAsync_ShouldReturnNull_WhenPasswordIsIncorrect()
    {
        // Arrange
        var user = CreateUser(1, "admin", "Admin");

        _repositoryMock
            .Setup(repository => repository.GetByUsernameAsync("admin"))
            .ReturnsAsync(user);

        // Act
        var result = await _userService.AuthenticateAsync(
            "admin",
            "WrongPassword123!"
        );

        // Assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task AuthenticateAsync_ShouldReturnNull_WhenUserDoesNotExist()
    {
        // Arrange
        _repositoryMock
            .Setup(repository => repository.GetByUsernameAsync("unknown"))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _userService.AuthenticateAsync(
            "unknown",
            "Password123!"
        );

        // Assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task SetupFirstAdminAsync_ShouldCreateFirstAdmin()
    {
        // Arrange
        User? createdUser = null;

        _repositoryMock
            .Setup(repository => repository.CreateFirstAdminAsync(It.IsAny<User>()))
            .Callback<User>(user => createdUser = user)
            .ReturnsAsync(true);

        // Act
        var result = await _userService.SetupFirstAdminAsync(
            "admin",
            "Password123!"
        );

        // Assert
        Assert.IsTrue(result);
        Assert.IsNotNull(createdUser);
        Assert.AreEqual("admin", createdUser.Username);
        Assert.AreEqual("Admin", createdUser.Role);
        Assert.AreNotEqual("Password123!", createdUser.PasswordHash);
    }

    [TestMethod]
    public async Task SetupFirstAdminAsync_ShouldReturnFalse_WhenAdminAlreadyExists()
    {
        // Arrange
        _repositoryMock
            .Setup(repository => repository.CreateFirstAdminAsync(It.IsAny<User>()))
            .ReturnsAsync(false);

        // Act
        var result = await _userService.SetupFirstAdminAsync(
            "admin",
            "Password123!"
        );

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public async Task SetupFirstAdminAsync_ShouldThrowException_WhenPasswordIsTooShort()
    {
        // Act & Assert
        await AssertArgumentExceptionAsync(
            () => _userService.SetupFirstAdminAsync("admin", "short")
        );
    }

    private static async Task AssertArgumentExceptionAsync(Func<Task> action)
    {
        try
        {
            await action();
            Assert.Fail("Expected ArgumentException was not thrown.");
        }
        catch (ArgumentException)
        {
            // Expected exception.
        }
    }

    private static async Task AssertInvalidOperationExceptionAsync(Func<Task> action)
    {
        try
        {
            await action();
            Assert.Fail("Expected InvalidOperationException was not thrown.");
        }
        catch (InvalidOperationException)
        {
            // Expected exception.
        }
    }

    private User CreateUser(int id, string username, string role)
    {
        var user = new User
        {
            Id = id,
            Username = username,
            Role = role
        };

        user.PasswordHash = _passwordHasher.HashPassword(
            user,
            "Password123!"
        );

        return user;
    }
}