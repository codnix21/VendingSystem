namespace VendingSystem.Web.Services;

public interface IApiService
{
    Task<T?> GetAsync<T>(string endpoint, string? token = null) where T : class;
    Task<T?> PostAsync<T>(string endpoint, object data, string? token = null) where T : class;
    Task<bool> PostAsync(string endpoint, object data, string? token = null);
    Task<bool> PutAsync(string endpoint, object data, string? token = null);
    Task<bool> DeleteAsync(string endpoint, string? token = null);
    string? GetToken(HttpContext context);
    void SetToken(HttpContext context, string token);
}

