using Cereal_API.src.models;

namespace Cereal_API.src.services.Interfaces;

public interface IUserService
{
    // Used for the login function
    Task<User?> GetByUsernameAsync(string username);

    Task<User?> GetByIdAsync(int id);

    // used when Admin wants to see all users
    Task<IEnumerable<User>> GetAllUsersAsync();

    Task<User> CreateAsync(string username, string password, string role);

    Task<User?> UpdateAsync(
        int id,
        string username,
        string role,
        string? password);

    Task<bool> DeleteAsync(int id);

    Task<User?> AuthenticateAsync(string username, string password);

    Task<bool> SetupFirstAdminAsync(string username, string password);
}
