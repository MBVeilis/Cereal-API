namespace Cereal_API.src.models.DTO;

public class UpdateUserRequestDTO
{
    public string Username { get; set; } = string.Empty;

    public string Role { get; set; } = "User";

    public string? Password { get; set; }
}
