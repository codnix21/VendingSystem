using VendingSystem.API.Models;

namespace VendingSystem.Web.Services;

public class MaintenanceService : IMaintenanceService
{
    private readonly IApiService _apiService;

    public MaintenanceService(IApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<List<Maintenance>> GetUpcomingAsync(int days, string? token = null)
    {
        var all = await GetAllMaintenancesAsync(token);
        var today = DateTime.Today;
        var targetDate = today.AddDays(days);
        
        return all.Where(m => m.MaintenanceDate.Date >= today && 
                             m.MaintenanceDate.Date <= targetDate).ToList();
    }

    public async Task<List<Maintenance>> GetOverdueAsync(string? token = null)
    {
        var all = await GetAllMaintenancesAsync(token);
        var today = DateTime.Today;
        
        return all.Where(m => m.MaintenanceDate.Date < today).ToList();
    }

    public async Task<List<Maintenance>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, string? token = null)
    {
        var all = await GetAllMaintenancesAsync(token);
        
        return all.Where(m => m.MaintenanceDate.Date >= startDate.Date && 
                             m.MaintenanceDate.Date <= endDate.Date).ToList();
    }

    public async Task<bool> CreateAsync(Maintenance maintenance, string? token = null)
    {
        return await _apiService.PostAsync("Maintenance", maintenance, token);
    }

    public async Task<bool> UpdateAsync(int id, Maintenance maintenance, string? token = null)
    {
        return await _apiService.PutAsync($"Maintenance/{id}", maintenance, token);
    }

    private async Task<List<Maintenance>> GetAllMaintenancesAsync(string? token = null)
    {
        var result = await _apiService.GetAsync<List<Maintenance>>("Maintenance", token);
        return result ?? new List<Maintenance>();
    }
}

