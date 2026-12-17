namespace Cereal_API.src.models.DTO;

public class CreateUserRequestDTO
{
    public string Username { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string Role { get; set; } = "User";
}
