using System.Net.Http.Json;
using VendingSystem.Desktop.Models;

namespace VendingSystem.Desktop.Services;

public class AuthService : ApiServiceBase
{
    public async Task<LoginResponse?> LoginAsync(string email, string password)
    {
        try
        {
            var request = new LoginRequest { Email = email, Password = password };
            var url = "api/auth/login";
            System.Diagnostics.Debug.WriteLine($"Login request URL: {_httpClient.BaseAddress}{url}");
            var response = await _httpClient.PostAsJsonAsync(url, request);
            
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
                System.Diagnostics.Debug.WriteLine($"Login successful: Token length={result?.Token?.Length ?? 0}");
                return result;
            }
            else
            {
                // Читаем сообщение об ошибке из ответа
                var errorContent = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"Login failed: Status={response.StatusCode}, Response={errorContent}");
                
                // Если это 401, возвращаем null (неверный email/пароль)
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return null;
                }
                
                // Для других ошибок пробрасываем исключение
                throw new System.Net.Http.HttpRequestException($"Ошибка входа: {response.StatusCode}. {errorContent}");
            }
        }
        catch (System.Net.Http.HttpRequestException ex)
        {
            System.Diagnostics.Debug.WriteLine($"Login error (HTTP): {ex.Message}");
            // Пробрасываем дальше для обработки в UI с понятным сообщением
            throw;
        }
        catch (TaskCanceledException ex) when (ex.InnerException is System.Net.Sockets.SocketException)
        {
            System.Diagnostics.Debug.WriteLine($"Login error (Connection): {ex.Message}");
            throw new System.Net.Http.HttpRequestException("Не удалось подключиться к API. Убедитесь, что API запущен на http://localhost:5000", ex);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Login error: {ex.Message}");
            throw; // Пробрасываем дальше для обработки в UI
        }
    }
}

