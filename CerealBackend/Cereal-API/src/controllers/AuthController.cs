using Cereal_API.src.models;
using Cereal_API.src.services.Interfaces;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using LoginRequest = Cereal_API.src.models.LoginRequest;

namespace Cereal_API.src.controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IConfiguration configuration, IUserService userService) : ControllerBase
{
    // Only used once when setting up the project from the start, as you need at least one admin user to log in and manage users.
    [HttpPost("setup")]
    public async Task<IActionResult> Setup([FromBody] SetupRequest request)
    {
        var configuredKey = configuration["Setup:Key"];

        if (string.IsNullOrWhiteSpace(configuredKey))
        {
            return StatusCode(503, new
            {
                message = "Initial setup is not configured."
            });
        }

        if (string.IsNullOrWhiteSpace(request.SetupKey))
        {
            return Unauthorized(new
            {
                message = "Invalid setup key."
            });
        }

        var suppliedKeyBytes = Encoding.UTF8.GetBytes(request.SetupKey);
        var configuredKeyBytes = Encoding.UTF8.GetBytes(configuredKey);

        if (!CryptographicOperations.FixedTimeEquals(suppliedKeyBytes, configuredKeyBytes))
        {
            return Unauthorized(new
            {
                message = "Invalid setup key."
            });
        }

        try
        {
            var created = await userService.SetupFirstAdminAsync(request.Username, request.Password);

            if (!created)
            {
                return Conflict(new
                {
                    message = "Setup has already been completed."
                });
            }

            return Ok(new
            {
                message = "Initial Admin user created successfully."
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await userService.AuthenticateAsync(request.Username, request.Password);

        // Validate login credentials
        if (user == null)
        {
            return Unauthorized(new
            {
                message = "Invalid username or password."
            });
        }

        var jwtKey = configuration["Jwt:Key"]!;
        var jwtIssuer = configuration["Jwt:Issuer"]!;
        var jwtAudience = configuration["Jwt:Audience"]!;

        var signingKey = new SymmetricSecurityKey(Convert.FromBase64String(jwtKey));

        var credentials = new SigningCredentials(
            signingKey,
            SecurityAlgorithms.HmacSha256
        );

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var expires = DateTime.UtcNow.AddMinutes(
            double.Parse(configuration["Jwt:ExpiresInMinutes"] ?? "60")
        );

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: expires,
            signingCredentials: credentials
        );

        var tokenString = new JwtSecurityTokenHandler()
            .WriteToken(token);

        return Ok(new
        {
            accessToken = tokenString,
            tokenType = "Bearer",
            expireAt = expires
        });
    }
}