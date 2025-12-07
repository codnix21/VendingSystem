using VendingSystem.API.Models;

namespace VendingSystem.Web.Services;

public class VendingMachineService : IVendingMachineService
{
    private readonly IApiService _apiService;

    public VendingMachineService(IApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<List<VendingMachine>> GetAllAsync(string? token = null)
    {
        var result = await _apiService.GetAsync<List<VendingMachine>>("vendingmachines", token);
        return result ?? new List<VendingMachine>();
    }

    public async Task<VendingMachine?> GetByIdAsync(int id, string? token = null)
    {
        return await _apiService.GetAsync<VendingMachine>($"vendingmachines/{id}", token);
    }

    public async Task<bool> CreateAsync(VendingMachine machine, string? token = null)
    {
        return await _apiService.PostAsync("vendingmachines", machine, token);
    }

    public async Task<bool> UpdateAsync(int id, VendingMachine machine, string? token = null)
    {
        return await _apiService.PutAsync($"vendingmachines/{id}", machine, token);
    }

    public async Task<bool> DeleteAsync(int id, string? token = null)
    {
        return await _apiService.DeleteAsync($"vendingmachines/{id}", token);
    }
}

