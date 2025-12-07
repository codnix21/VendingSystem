using VendingSystem.Mobile.Models;

namespace VendingSystem.Mobile.Services;

public class AuthService : IAuthService
{
    private readonly IApiService _apiService;
    private readonly ILocalStorageService _localStorage;
    private UserDto? _currentUser;
    private string? _token;

    public AuthService(IApiService apiService, ILocalStorageService localStorage)
    {
        _apiService = apiService;
        _localStorage = localStorage;
        LoadStoredCredentials();
    }

    public bool IsAuthenticated => !string.IsNullOrEmpty(_token) && _currentUser != null;
    public UserDto? CurrentUser => _currentUser;
    public string? Token => _token;

    private void LoadStoredCredentials()
    {
        _token = _localStorage.GetString("AuthToken");
        var userJson = _localStorage.GetString("CurrentUser");
        if (!string.IsNullOrEmpty(_token) && !string.IsNullOrEmpty(userJson))
        {
            try
            {
                _currentUser = System.Text.Json.JsonSerializer.Deserialize<UserDto>(userJson);
                _apiService.SetAuthToken(_token);
            }
            catch
            {
                // Ignore deserialization errors
            }
        }
    }

    public async Task<bool> LoginAsync(string email, string password)
    {
        var request = new LoginRequest { Email = email, Password = password };
        var response = await _apiService.LoginAsync(request);

        if (response != null && !string.IsNullOrEmpty(response.Token))
        {
            _token = response.Token;
            _currentUser = response.User;
            _apiService.SetAuthToken(_token);

            // Save to local storage
            _localStorage.SetString("AuthToken", _token);
            _localStorage.SetString("CurrentUser", System.Text.Json.JsonSerializer.Serialize(_currentUser));

            return true;
        }

        return false;
    }

    public void Logout()
    {
        _token = null;
        _currentUser = null;
        _apiService.SetAuthToken(string.Empty);
        _localStorage.Remove("AuthToken");
        _localStorage.Remove("CurrentUser");
    }
}

