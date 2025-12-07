using VendingSystem.API.Models;

namespace VendingSystem.Web.Services;

public interface IVendingMachineService
{
    Task<List<VendingMachine>> GetAllAsync(string? token = null);
    Task<VendingMachine?> GetByIdAsync(int id, string? token = null);
    Task<bool> CreateAsync(VendingMachine machine, string? token = null);
    Task<bool> UpdateAsync(int id, VendingMachine machine, string? token = null);
    Task<bool> DeleteAsync(int id, string? token = null);
}

