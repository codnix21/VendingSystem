using VendingSystem.API.DTOs;

namespace VendingSystem.API.Services;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request);
    Task<string?> RefreshTokenAsync(string refreshToken);
    Task<bool> LogoutAsync(string token);
}

