using VendingSystem.Mobile.Models;

namespace VendingSystem.Mobile.Services;

public interface IApiService
{
    void SetAuthToken(string token);
    Task<LoginResponse?> LoginAsync(LoginRequest request);
    Task<List<ServiceRequest>> GetServiceRequestsAsync(int userId);
    Task<ServiceRequest?> GetServiceRequestAsync(int requestId);
    Task<bool> AcceptServiceRequestAsync(int requestId);
    Task<bool> RejectServiceRequestAsync(int requestId, string reason);
    Task<bool> SaveInspectionProtocolAsync(InspectionProtocol protocol);
    Task<InspectionProtocol?> GetInspectionProtocolAsync(int serviceRequestId);
}

