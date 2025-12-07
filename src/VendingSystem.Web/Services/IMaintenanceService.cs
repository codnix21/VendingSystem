using VendingSystem.API.Models;

namespace VendingSystem.Web.Services;

public interface IMaintenanceService
{
    Task<List<Maintenance>> GetUpcomingAsync(int days, string? token = null);
    Task<List<Maintenance>> GetOverdueAsync(string? token = null);
    Task<List<Maintenance>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, string? token = null);
    Task<bool> CreateAsync(Maintenance maintenance, string? token = null);
    Task<bool> UpdateAsync(int id, Maintenance maintenance, string? token = null);
}

