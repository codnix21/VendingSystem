using SQLite;
using VendingSystem.Mobile.Models;

namespace VendingSystem.Mobile.Data;

public class LocalDatabase
{
    private readonly SQLiteAsyncConnection _database;

    public LocalDatabase(string dbPath)
    {
        _database = new SQLiteAsyncConnection(dbPath);
        _ = InitializeAsync(); // Fire and forget - initialization will complete asynchronously
    }

    private async Task InitializeAsync()
    {
        await _database.CreateTableAsync<ServiceRequest>();
        await _database.CreateTableAsync<InspectionProtocol>();
    }

    // ServiceRequests
    public async Task<List<ServiceRequest>> GetServiceRequestsAsync()
    {
        return await _database.Table<ServiceRequest>().ToListAsync();
    }

    public async Task<ServiceRequest?> GetServiceRequestAsync(int id)
    {
        return await _database.Table<ServiceRequest>()
            .Where(r => r.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<int> SaveServiceRequestAsync(ServiceRequest request)
    {
        if (request.Id != 0)
        {
            return await _database.UpdateAsync(request);
        }
        else
        {
            return await _database.InsertAsync(request);
        }
    }

    public async Task<int> DeleteServiceRequestAsync(ServiceRequest request)
    {
        return await _database.DeleteAsync(request);
    }

    // InspectionProtocols
    public async Task<List<InspectionProtocol>> GetInspectionProtocolsAsync()
    {
        return await _database.Table<InspectionProtocol>().ToListAsync();
    }

    public async Task<InspectionProtocol?> GetInspectionProtocolAsync(int serviceRequestId)
    {
        return await _database.Table<InspectionProtocol>()
            .Where(p => p.ServiceRequestId == serviceRequestId)
            .FirstOrDefaultAsync();
    }

    public async Task<int> SaveInspectionProtocolAsync(InspectionProtocol protocol)
    {
        if (protocol.Id != 0)
        {
            return await _database.UpdateAsync(protocol);
        }
        else
        {
            return await _database.InsertAsync(protocol);
        }
    }

    public async Task<int> DeleteInspectionProtocolAsync(InspectionProtocol protocol)
    {
        return await _database.DeleteAsync(protocol);
    }
}

