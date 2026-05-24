using AiTicketSystem.Application.DTOs;
using AiTicketSystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AiTicketSystem.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(
        IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        RegisterRequest request)
    {
        var token =
            await _authService
                .RegisterAsync(request);

        return Ok(new
        {
            token
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginRequest request)
    {
        var token =
            await _authService
                .LoginAsync(request);

        return Ok(new
        {
            token
        });
    }
}