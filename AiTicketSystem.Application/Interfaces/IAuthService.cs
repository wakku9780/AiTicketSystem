using AiTicketSystem.Application.DTOs;

namespace AiTicketSystem.Application.Interfaces;

public interface IAuthService
{
    Task<string> RegisterAsync(
        RegisterRequest request);

    Task<string> LoginAsync(
        LoginRequest request);
}