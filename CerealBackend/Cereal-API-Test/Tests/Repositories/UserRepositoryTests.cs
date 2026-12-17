using Cereal_API.src.models;

namespace Cereal_API_Test.Tests.Repositories;

[TestClass]
[DoNotParallelize]
public class UserRepositoryTests : RepositoryTestBase
{
    private static User CreateTestUser(string username, string role = "User")
    {
        return new User
        {
            Username = username,
            PasswordHash = "TestPasswordHash",
            Role = role
        };
    }

    [TestMethod]
    public async Task GetByUsernameAsync_ReturnsUser_WhenUsernameExists()
    {
        // Arrange
        var user = CreateTestUser("testuser");
        await UserRepository.CreateUserAsync(user);

        // Act
        var result = await UserRepository.GetByUsernameAsync("testuser");

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual("testuser", result.Username);
        Assert.AreEqual("TestPasswordHash", result.PasswordHash);
        Assert.AreEqual("User", result.Role);
    }

    [TestMethod]
    public async Task GetByUsernameAsync_ReturnsNull_WhenUsernameDoesNotExist()
    {
        // Act
        var result = await UserRepository.GetByUsernameAsync("unknown");

        // Assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task GetUserByIdAsync_ReturnsUser_WhenIdExists()
    {
        // Arrange
        var user = CreateTestUser("testuser");
        var id = await UserRepository.CreateUserAsync(user);

        // Act
        var result = await UserRepository.GetUserByIdAsync(id);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(id, result.Id);
        Assert.AreEqual("testuser", result.Username);
    }

    [TestMethod]
    public async Task GetUserByIdAsync_ReturnsNull_WhenIdDoesNotExist()
    {
        // Act
        var result = await UserRepository.GetUserByIdAsync(999);

        // Assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task GetAllUsersAsync_ReturnsAllUsers()
    {
        // Arrange
        await UserRepository.CreateUserAsync(CreateTestUser("user1"));
        await UserRepository.CreateUserAsync(CreateTestUser("user2"));
        await UserRepository.CreateUserAsync(CreateTestUser("user3"));

        // Act
        var result = (await UserRepository.GetAllUsersAsync()).ToList();

        // Assert
        Assert.HasCount(3, result);
        Assert.AreEqual("user1", result[0].Username);
        Assert.AreEqual("user2", result[1].Username);
        Assert.AreEqual("user3", result[2].Username);
    }

    [TestMethod]
    public async Task GetAllUsersAsync_ReturnsEmptyList_WhenNoUsersExist()
    {
        // Act
        var result = await UserRepository.GetAllUsersAsync();

        // Assert
        Assert.AreEqual(0, result.Count());
    }

    [TestMethod]
    public async Task CreateUserAsync_InsertsUserAndReturnsId()
    {
        // Arrange
        var user = CreateTestUser("newuser");

        // Act
        var id = await UserRepository.CreateUserAsync(user);
        var result = await UserRepository.GetUserByIdAsync(id);

        // Assert
        Assert.IsGreaterThan(0, id);
        Assert.IsNotNull(result);
        Assert.AreEqual("newuser", result.Username);
        Assert.AreEqual("TestPasswordHash", result.PasswordHash);
        Assert.AreEqual("User", result.Role);
    }

    [TestMethod]
    public async Task UpdateUserAsync_UpdatesExistingUser()
    {
        // Arrange
        var id = await UserRepository.CreateUserAsync(
            CreateTestUser("originaluser"));

        var updatedUser = new User
        {
            Id = id,
            Username = "updateduser",
            PasswordHash = "UpdatedPasswordHash",
            Role = "Editor"
        };

        // Act
        var result = await UserRepository.UpdateUserAsync(updatedUser);
        var updated = await UserRepository.GetUserByIdAsync(id);

        // Assert
        Assert.IsTrue(result);
        Assert.IsNotNull(updated);
        Assert.AreEqual("updateduser", updated.Username);
        Assert.AreEqual("UpdatedPasswordHash", updated.PasswordHash);
        Assert.AreEqual("Editor", updated.Role);
        Assert.IsNotNull(updated.UpdatedAt);
    }

    [TestMethod]
    public async Task UpdateUserAsync_ReturnsFalse_WhenUserDoesNotExist()
    {
        // Arrange
        var user = CreateTestUser("unknown");
        user.Id = 999;

        // Act
        var result = await UserRepository.UpdateUserAsync(user);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public async Task DeleteUserAsync_DeletesExistingUser()
    {
        // Arrange
        var id = await UserRepository.CreateUserAsync(
            CreateTestUser("userToDelete"));

        // Act
        var result = await UserRepository.DeleteUserAsync(id);
        var deleted = await UserRepository.GetUserByIdAsync(id);

        // Assert
        Assert.IsTrue(result);
        Assert.IsNull(deleted);
    }

    [TestMethod]
    public async Task DeleteUserAsync_ReturnsFalse_WhenUserDoesNotExist()
    {
        // Act
        var result = await UserRepository.DeleteUserAsync(999);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public async Task CreateFirstAdminAsync_CreatesAdmin_WhenNoUsersExist()
    {
        // Arrange
        var admin = CreateTestUser("admin", "Admin");

        // Act
        var result = await UserRepository.CreateFirstAdminAsync(admin);
        var created = await UserRepository.GetByUsernameAsync("admin");

        // Assert
        Assert.IsTrue(result);
        Assert.IsNotNull(created);
        Assert.AreEqual("Admin", created.Role);
        Assert.AreEqual("TestPasswordHash", created.PasswordHash);
    }

    [TestMethod]
    public async Task CreateFirstAdminAsync_ReturnsFalse_WhenUsersAlreadyExist()
    {
        // Arrange
        await UserRepository.CreateUserAsync(
            CreateTestUser("existinguser"));

        var admin = CreateTestUser("admin", "Admin");

        // Act
        var result = await UserRepository.CreateFirstAdminAsync(admin);

        // Assert
        Assert.IsFalse(result);
        Assert.IsNull(await UserRepository.GetByUsernameAsync("admin"));
    }
}