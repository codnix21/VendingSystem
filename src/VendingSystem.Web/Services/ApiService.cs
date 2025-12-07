using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace VendingSystem.Web.Services;

public class ApiService : IApiService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ApiService(IHttpClientFactory httpClientFactory, IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _httpContextAccessor = httpContextAccessor;
    }

    private HttpClient CreateClient(string? token = null)
    {
        var client = _httpClientFactory.CreateClient();
        var baseUrl = _configuration["ApiBaseUrl"] ?? "http://localhost:5000/api";
        // Убеждаемся, что BaseAddress заканчивается на /
        if (!baseUrl.EndsWith("/"))
        {
            baseUrl += "/";
        }
        client.BaseAddress = new Uri(baseUrl);
        
        if (!string.IsNullOrEmpty(token))
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        
        return client;
    }

    public async Task<T?> GetAsync<T>(string endpoint, string? token = null) where T : class
    {
        token ??= GetToken(_httpContextAccessor.HttpContext);
        var client = CreateClient(token);
        var response = await client.GetAsync(endpoint);
        
        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        
        return null;
    }

    public async Task<T?> PostAsync<T>(string endpoint, object data, string? token = null) where T : class
    {
        token ??= GetToken(_httpContextAccessor.HttpContext);
        var client = CreateClient(token);
        var json = JsonSerializer.Serialize(data);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await client.PostAsync(endpoint, content);
        
        if (response.IsSuccessStatusCode)
        {
            var responseJson = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(responseJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        
        return null;
    }

    public async Task<bool> PostAsync(string endpoint, object data, string? token = null)
    {
        token ??= GetToken(_httpContextAccessor.HttpContext);
        var client = CreateClient(token);
        var json = JsonSerializer.Serialize(data);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await client.PostAsync(endpoint, content);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> PutAsync(string endpoint, object data, string? token = null)
    {
        token ??= GetToken(_httpContextAccessor.HttpContext);
        var client = CreateClient(token);
        var json = JsonSerializer.Serialize(data);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await client.PutAsync(endpoint, content);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(string endpoint, string? token = null)
    {
        token ??= GetToken(_httpContextAccessor.HttpContext);
        var client = CreateClient(token);
        var response = await client.DeleteAsync(endpoint);
        return response.IsSuccessStatusCode;
    }

    public string? GetToken(HttpContext? context)
    {
        if (context == null) return null;
        return context.Session.GetString("JwtToken");
    }

    public void SetToken(HttpContext? context, string token)
    {
        if (context == null) return;
        context.Session.SetString("JwtToken", token);
    }

    public HttpContext? GetHttpContext()
    {
        return _httpContextAccessor.HttpContext;
    }
}

