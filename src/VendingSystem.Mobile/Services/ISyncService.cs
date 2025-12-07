namespace VendingSystem.Mobile.Services;

public interface ISyncService
{
    Task<bool> SyncServiceRequestsAsync();
    Task<bool> SyncInspectionProtocolsAsync();
    Task<bool> SyncAllAsync();
    bool IsOnline { get; }
}

