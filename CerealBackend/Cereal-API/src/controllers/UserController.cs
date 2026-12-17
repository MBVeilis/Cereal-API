using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using Cereal_API.src.models;
using Cereal_API.src.models.DTO;
using Cereal_API.src.services.Interfaces;

namespace Cereal_API.src.controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
public class UserController(IUserService userService) : ControllerBase
{
    // GET: api/users
    [HttpGet]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await userService.GetAllUsersAsync();

        return Ok(users.Select(MapToResponse));
    }

    // GET: api/users/1
    [HttpGet("{id}")]
    public async Task<IActionResult> GetUserById(int id)
    {
        var user = await userService.GetByIdAsync(id);

        if (user == null)
        {
            return NotFound(new
            {
                message = $"User with ID {id} was not found."
            });
        }

        return Ok(MapToResponse(user));
    }

    // POST: api/users
    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequestDTO request)
    {
        try
        {
            var user = await userService.CreateAsync(
                request.Username,
                request.Password,
                request.Role
            );

            return CreatedAtAction(
                nameof(GetUserById),
                new { id = user.Id },
                MapToResponse(user)
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    // PUT: api/users/1
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserRequestDTO request)
    {
        try
        {
            var user = await userService.UpdateAsync(
                id,
                request.Username,
                request.Role,
                request.Password
            );

            if (user == null)
            {
                return NotFound(new
                {
                    message = $"User with ID {id} was not found."
                });
            }

            return Ok(MapToResponse(user));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                message = ex.Message
            });
        }
    }

    // DELETE: api/users/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        // Prevent an Admin from deleting their own account.
        var currentUserId = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (int.TryParse(currentUserId, out var adminId) && adminId == id)
        {
            return BadRequest(new
            {
                message = "You cannot delete your own account."
            });
        }

        try
        {
            var deleted = await userService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = $"User with ID {id} was not found."
                });
            }

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                message = ex.Message
            });
        }
    }

    // Map User to UserResponse to prevent exposing PasswordHash.
    private static UserResponseDTO MapToResponse(User user)
    {
        return new UserResponseDTO
        {
            Id = user.Id,
            Username = user.Username,
            Role = user.Role,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
    }
}