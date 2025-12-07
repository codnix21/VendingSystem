using VendingSystem.Mobile.Models;

namespace VendingSystem.Mobile.Services;

public interface IAuthService
{
    Task<bool> LoginAsync(string email, string password);
    void Logout();
    bool IsAuthenticated { get; }
    UserDto? CurrentUser { get; }
    string? Token { get; }
}

