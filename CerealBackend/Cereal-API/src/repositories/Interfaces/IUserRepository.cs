using Cereal_API.src.models;

namespace Cereal_API.src.repositories.Interfaces;

public interface IUserRepository
{
    // Used for the login function
    Task<User?> GetByUsernameAsync(string username);

    Task<User?> GetUserByIdAsync(int id);

    // used when Admin wants to see all users
    Task<IEnumerable<User>> GetAllUsersAsync();

    Task<int> CreateUserAsync(User user);

    Task<bool> UpdateUserAsync(User user);

    Task<bool> DeleteUserAsync(int id);

    Task<bool> CreateFirstAdminAsync(User user);
}
