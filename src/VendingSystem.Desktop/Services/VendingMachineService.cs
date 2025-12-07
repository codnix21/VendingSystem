using VendingSystem.Desktop.Models;

namespace VendingSystem.Desktop.Services;

public class VendingMachineService : ApiServiceBase
{
    public async Task<List<VendingMachine>> GetAllAsync()
    {
        return await GetListAsync<VendingMachine>("api/vendingmachines");
    }

    public async Task<VendingMachine?> GetByIdAsync(int id)
    {
        return await GetAsync<VendingMachine>($"api/vendingmachines/{id}");
    }

    public async Task<VendingMachine?> CreateAsync(VendingMachine machine)
    {
        return await PostAsync<VendingMachine>("api/vendingmachines", machine);
    }

    public async Task<bool> UpdateAsync(int id, VendingMachine machine)
    {
        return await PutAsync($"api/vendingmachines/{id}", machine);
    }

    public async Task<bool> DeleteMachineAsync(int id)
    {
        return await DeleteAsync($"api/vendingmachines/{id}");
    }

    public async Task<bool> UnbindModemAsync(int id)
    {
        try
        {
            var response = await _httpClient.PostAsync($"api/vendingmachines/{id}/unbind-modem", null);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in UnbindModemAsync: {ex.Message}");
            return false;
        }
    }
}

