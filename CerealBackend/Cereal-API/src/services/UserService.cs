using Cereal_API.src.models;
using Cereal_API.src.repositories.Interfaces;
using Cereal_API.src.services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Cereal_API.src.services;

public class UserService(IUserRepository userRepository) : IUserService
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly PasswordHasher<User> _passwordHasher = new();

    private static readonly string[] AllowedRoles =
    [
        "Admin",
        "Editor",
        "User"
    ];

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _userRepository.GetByUsernameAsync(username);
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _userRepository.GetUserByIdAsync(id);
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return await _userRepository.GetAllUsersAsync();
    }

    public async Task<User> CreateAsync(string username, string password, string role)
    {
        ValidateUsername(username);
        ValidatePassword(password);
        ValidateRole(role);

        var user = new User
        {
            Username = username.Trim(),
            Role = role
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, password);

        user.Id = await _userRepository.CreateUserAsync(user);

        return await _userRepository.GetUserByIdAsync(user.Id)
            ?? throw new InvalidOperationException(
                "The user could not be retrieved after creation."
            );
    }

    public async Task<User?> UpdateAsync(int id, string username, string role, string? password)
    {
        ValidateUsername(username);
        ValidateRole(role);

        var user = await _userRepository.GetUserByIdAsync(id);

        if (user == null)
            return null;

        // Prevent changing the role of the last Admin
        if (user.Role == "Admin" && role != "Admin")
        {
            var users = await _userRepository.GetAllUsersAsync();

            var adminCount = users.Count(u => u.Role == "Admin");

            if (adminCount <= 1)
            {
                throw new InvalidOperationException(
                    "The last Admin cannot be demoted."
                );
            }
        }

        if (!string.IsNullOrWhiteSpace(password))
        {
            ValidatePassword(password);

            user.PasswordHash = _passwordHasher.HashPassword(user, password);
        }

        user.Username = username.Trim();
        user.Role = role;

        var updated = await _userRepository.UpdateUserAsync(user);

        if (!updated)
            return null;

        return await _userRepository.GetUserByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var user = await _userRepository.GetUserByIdAsync(id);

        if (user == null)
            return false;

        if (user.Role == "Admin")
        {
            var users = await _userRepository.GetAllUsersAsync();

            var adminCount = users.Count(u => u.Role == "Admin");

            if (adminCount <= 1)
            {
                throw new InvalidOperationException(
                    "The last Admin cannot be deleted."
                );
            }
        }

        return await _userRepository.DeleteUserAsync(id);
    }

    public async Task<User?> AuthenticateAsync(string username, string password)
    {
        var user = await _userRepository.GetByUsernameAsync(username);

        if (user == null)
            return null;

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);

        if (result == PasswordVerificationResult.Failed)
            return null;

        return user;
    }

    public async Task<bool> SetupFirstAdminAsync(string username, string password)
    {
        ValidateUsername(username);
        ValidatePassword(password);

        var user = new User
        {
            Username = username.Trim(),
            Role = "Admin"
        };

        user.PasswordHash = _passwordHasher.HashPassword(
            user,
            password
        );

        return await _userRepository.CreateFirstAdminAsync(user);
    }

    private static void ValidateUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username is required.");

        if (username.Trim().Length > 50)
        {
            throw new ArgumentException(
                "Username cannot exceed 50 characters."
            );
        }
    }

    private static void ValidatePassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Password is required.");

        if (password.Length < 8)
            throw new ArgumentException(
                "Password must be at least 8 characters."
            );
    }

    private static void ValidateRole(string role)
    {
        if (!AllowedRoles.Contains(role))
            throw new ArgumentException("Invalid user role.");
    }
}
