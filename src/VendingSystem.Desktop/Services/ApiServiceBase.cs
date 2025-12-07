using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using VendingSystem.Desktop.Properties;

namespace VendingSystem.Desktop.Services;

public abstract class ApiServiceBase
{
    protected readonly HttpClient _httpClient;
    // Для локальной разработки используем HTTP (без SSL)
    protected const string ApiBaseUrl = "http://localhost:5000/";

    protected ApiServiceBase()
    {
        try
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(ApiBaseUrl),
                Timeout = TimeSpan.FromSeconds(30)
            };
            
            if (_httpClient == null)
            {
                System.Diagnostics.Debug.WriteLine("CRITICAL: Failed to create HttpClient");
                throw new InvalidOperationException("Не удалось создать HTTP клиент");
            }
            
            // Устанавливаем токен авторизации если он есть
            try
            {
                var token = Settings.Default?.AuthToken;
                if (!string.IsNullOrEmpty(token))
                {
                    SetAuthToken(token);
                }
            }
            catch (Exception tokenEx)
            {
                System.Diagnostics.Debug.WriteLine($"Warning: Could not set auth token: {tokenEx.Message}");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"CRITICAL ERROR in ApiServiceBase constructor: {ex.Message}\n{ex.StackTrace}");
            throw;
        }
    }

    public void SetAuthToken(string token)
    {
        if (_httpClient == null)
        {
            System.Diagnostics.Debug.WriteLine("ERROR: Cannot set auth token - HttpClient is null");
            return;
        }

        if (string.IsNullOrEmpty(token))
        {
            System.Diagnostics.Debug.WriteLine("WARNING: Auth token is null or empty");
            return;
        }

        try
        {
            _httpClient.DefaultRequestHeaders.Authorization = 
                new AuthenticationHeaderValue("Bearer", token);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"ERROR setting auth token: {ex.Message}");
        }
    }

    protected async Task<T?> GetAsync<T>(string endpoint)
    {
        try
        {
            var response = await _httpClient.GetAsync(endpoint);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<T>();
            }
        }
        catch (Exception ex)
        {
            // Логирование ошибок
            System.Diagnostics.Debug.WriteLine($"Error in GetAsync: {ex.Message}");
        }
        return default(T);
    }

    protected async Task<List<T>> GetListAsync<T>(string endpoint)
    {
        try
        {
            if (_httpClient == null)
            {
                System.Diagnostics.Debug.WriteLine("ERROR: HttpClient is null in GetListAsync");
                return new List<T>();
            }

            if (string.IsNullOrEmpty(endpoint))
            {
                System.Diagnostics.Debug.WriteLine("ERROR: endpoint is null or empty");
                return new List<T>();
            }

            System.Diagnostics.Debug.WriteLine($"GetListAsync: Calling {_httpClient.BaseAddress}{endpoint}");
            
            var response = await _httpClient.GetAsync(endpoint);
            
            if (response == null)
            {
                System.Diagnostics.Debug.WriteLine("ERROR: Response is null");
                return new List<T>();
            }

            if (response.IsSuccessStatusCode)
            {
                if (response.Content == null)
                {
                    System.Diagnostics.Debug.WriteLine("WARNING: Response content is null");
                    return new List<T>();
                }

                try
                {
                    var result = await response.Content.ReadFromJsonAsync<List<T>>();
                    System.Diagnostics.Debug.WriteLine($"GetListAsync: Successfully deserialized {result?.Count ?? 0} items");
                    return result ?? new List<T>();
                }
                catch (Exception jsonEx)
                {
                    System.Diagnostics.Debug.WriteLine($"ERROR deserializing JSON: {jsonEx.Message}\n{jsonEx.StackTrace}");
                    return new List<T>();
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"API returned status code: {response.StatusCode}");
                try
                {
                    var errorContent = response.Content != null ? await response.Content.ReadAsStringAsync() : "No content";
                    System.Diagnostics.Debug.WriteLine($"Error content: {errorContent}");
                }
                catch { }
            }
        }
        catch (NullReferenceException nullEx)
        {
            System.Diagnostics.Debug.WriteLine($"NULL REFERENCE in GetListAsync: {nullEx.Message}\n{nullEx.StackTrace}");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in GetListAsync: {ex.Message}\n{ex.StackTrace}");
        }
        return new List<T>();
    }

    protected async Task<T?> PostAsync<T>(string endpoint, object data)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(endpoint, data);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<T>();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in PostAsync: {ex.Message}");
        }
        return default(T);
    }

    protected async Task<bool> PutAsync(string endpoint, object data)
    {
        try
        {
            if (_httpClient == null)
            {
                System.Diagnostics.Debug.WriteLine("ERROR: HttpClient is null in PutAsync");
                return false;
            }

            System.Diagnostics.Debug.WriteLine($"PutAsync: Calling {_httpClient.BaseAddress}{endpoint}");
            var response = await _httpClient.PutAsJsonAsync(endpoint, data);
            
            if (response == null)
            {
                System.Diagnostics.Debug.WriteLine("ERROR: Response is null in PutAsync");
                return false;
            }

            if (response.IsSuccessStatusCode)
            {
                // API может вернуть объект или NoContent - оба считаются успехом
                System.Diagnostics.Debug.WriteLine($"PutAsync: Success - Status: {response.StatusCode}");
                return true;
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"PutAsync: Failed - Status: {response.StatusCode}");
                try
                {
                    var errorContent = response.Content != null ? await response.Content.ReadAsStringAsync() : "No content";
                    System.Diagnostics.Debug.WriteLine($"PutAsync: Error content: {errorContent}");
                }
                catch { }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in PutAsync: {ex.Message}\n{ex.StackTrace}");
        }
        return false;
    }

    protected async Task<bool> DeleteAsync(string endpoint)
    {
        try
        {
            var response = await _httpClient.DeleteAsync(endpoint);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in DeleteAsync: {ex.Message}");
            return false;
        }
    }
}

