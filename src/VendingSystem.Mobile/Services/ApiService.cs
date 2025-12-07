using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using VendingSystem.Mobile.Models;

namespace VendingSystem.Mobile.Services;

public class ApiService : IApiService
{
    private readonly HttpClient _httpClient;
    private const string ApiBaseUrl = "http://localhost:5000/api/";

    public ApiService()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(ApiBaseUrl),
            Timeout = TimeSpan.FromSeconds(30)
        };
    }

    public void SetAuthToken(string token)
    {
        if (string.IsNullOrEmpty(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }
        else
        {
            _httpClient.DefaultRequestHeaders.Authorization = 
                new AuthenticationHeaderValue("Bearer", token);
        }
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("auth/login", request);
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                return JsonSerializer.Deserialize<LoginResponse>(json, options);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Login error: {ex.Message}");
        }
        return null;
    }

    public async Task<List<ServiceRequest>> GetServiceRequestsAsync(int userId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"servicerequests/user/{userId}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var requests = JsonSerializer.Deserialize<List<ServiceRequest>>(json, options);
                return requests ?? new List<ServiceRequest>();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"GetServiceRequests error: {ex.Message}");
        }
        return new List<ServiceRequest>();
    }

    public async Task<ServiceRequest?> GetServiceRequestAsync(int requestId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"servicerequests/{requestId}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                return JsonSerializer.Deserialize<ServiceRequest>(json, options);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"GetServiceRequest error: {ex.Message}");
        }
        return null;
    }

    public async Task<bool> AcceptServiceRequestAsync(int requestId)
    {
        try
        {
            var response = await _httpClient.PostAsync($"servicerequests/{requestId}/accept", null);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"AcceptServiceRequest error: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> RejectServiceRequestAsync(int requestId, string reason)
    {
        try
        {
            var content = new StringContent(JsonSerializer.Serialize(new { reason }), 
                Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"servicerequests/{requestId}/reject", content);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"RejectServiceRequest error: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> SaveInspectionProtocolAsync(InspectionProtocol protocol)
    {
        try
        {
            var json = JsonSerializer.Serialize(protocol);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("inspectionprotocols", content);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"SaveInspectionProtocol error: {ex.Message}");
            return false;
        }
    }

    public async Task<InspectionProtocol?> GetInspectionProtocolAsync(int serviceRequestId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"inspectionprotocols/servicerequest/{serviceRequestId}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                return JsonSerializer.Deserialize<InspectionProtocol>(json, options);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"GetInspectionProtocol error: {ex.Message}");
        }
        return null;
    }
}

