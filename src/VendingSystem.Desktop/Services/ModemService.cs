using VendingSystem.Desktop.Models;

namespace VendingSystem.Desktop.Services;

public class ModemService : ApiServiceBase
{
    public async Task<List<Modem>> GetAllAsync()
    {
        return await GetListAsync<Modem>("api/modems");
    }

    public async Task<Modem?> GetByIdAsync(int id)
    {
        return await GetAsync<Modem>($"api/modems/{id}");
    }

    public async Task<Modem?> CreateAsync(Modem modem)
    {
        return await PostAsync<Modem>("api/modems", modem);
    }

    public async Task<bool> UpdateAsync(int id, Modem modem)
    {
        return await PutAsync($"api/modems/{id}", modem);
    }

    public async Task<bool> DeleteModemAsync(int id)
    {
        return await DeleteAsync($"api/modems/{id}");
    }
}

