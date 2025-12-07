using VendingSystem.API.Models;

namespace VendingSystem.API.Services;

public interface IVendingMachineService
{
    Task<List<VendingMachine>> GetAllAsync();
    Task<VendingMachine?> GetByIdAsync(int id);
    Task<VendingMachine> CreateAsync(VendingMachine machine);
    Task<VendingMachine?> UpdateAsync(int id, VendingMachine machine);
    Task<bool> DeleteAsync(int id);
    Task<bool> UnbindModemAsync(int id);
}

