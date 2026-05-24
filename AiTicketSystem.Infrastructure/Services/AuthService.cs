using AiTicketSystem.Application.DTOs;
using AiTicketSystem.Application.Interfaces;
using AiTicketSystem.Domain.Entities;
using AiTicketSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AiTicketSystem.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;

    private readonly IConfiguration _configuration;

    public AuthService(
        AppDbContext context,
        IConfiguration configuration)
    {
        _context = context;

        _configuration = configuration;
    }

    public async Task<string> RegisterAsync(
        RegisterRequest request)
    {
        var exists =
            await _context.Users
                .AnyAsync(x =>
                    x.Email == request.Email);

        if (exists)
        {
            throw new Exception(
                "User already exists.");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),

            Name = request.Name,

            Email = request.Email,

            PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(
                    request.Password),

            Role = "User",

            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);

        await _context.SaveChangesAsync();

        return GenerateJwtToken(user);
    }

    public async Task<string> LoginAsync(
        LoginRequest request)
    {
        var user =
            await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.Email == request.Email);

        if (user == null)
        {
            throw new Exception(
                "Invalid credentials.");
        }

        var valid =
            BCrypt.Net.BCrypt.Verify(
                request.Password,
                user.PasswordHash);

        if (!valid)
        {
            throw new Exception(
                "Invalid credentials.");
        }

        return GenerateJwtToken(user);
    }

    private string GenerateJwtToken(
        User user)
    {
        var claims = new[]
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                user.Id.ToString()),

            new Claim(
                ClaimTypes.Email,
                user.Email),

            new Claim(
                ClaimTypes.Role,
                user.Role)
        };

        var key =
            new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["Jwt:Key"]));

        var creds =
            new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

        var token =
            new JwtSecurityToken(
                issuer:
                    _configuration["Jwt:Issuer"],

                audience:
                    _configuration["Jwt:Audience"],

                claims: claims,

                expires:
                    DateTime.UtcNow.AddDays(7),

                signingCredentials: creds);

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }
}