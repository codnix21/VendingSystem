using Microsoft.Maui.Networking;
using VendingSystem.Mobile.Data;

namespace VendingSystem.Mobile.Services;

public class SyncService : ISyncService
{
    private readonly IApiService _apiService;
    private readonly LocalDatabase _localDatabase;
    private readonly IAuthService _authService;

    public SyncService(IApiService apiService, LocalDatabase localDatabase, IAuthService authService)
    {
        _apiService = apiService;
        _localDatabase = localDatabase;
        _authService = authService;
    }

    public bool IsOnline => Connectivity.NetworkAccess == NetworkAccess.Internet;

    public async Task<bool> SyncServiceRequestsAsync()
    {
        if (!IsOnline || _authService.CurrentUser == null)
            return false;

        try
        {
            var requests = await _apiService.GetServiceRequestsAsync(_authService.CurrentUser.Id);
            foreach (var request in requests)
            {
                await _localDatabase.SaveServiceRequestAsync(request);
            }
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> SyncInspectionProtocolsAsync()
    {
        if (!IsOnline)
            return false;

        try
        {
            var localProtocols = await _localDatabase.GetInspectionProtocolsAsync();
            foreach (var protocol in localProtocols)
            {
                if (protocol.Id == 0) // Not synced yet
                {
                    await _apiService.SaveInspectionProtocolAsync(protocol);
                }
            }
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> SyncAllAsync()
    {
        var requestsSuccess = await SyncServiceRequestsAsync();
        var protocolsSuccess = await SyncInspectionProtocolsAsync();
        return requestsSuccess && protocolsSuccess;
    }
}

