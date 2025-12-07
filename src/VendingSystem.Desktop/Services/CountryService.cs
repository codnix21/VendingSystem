using VendingSystem.Desktop.Models;

namespace VendingSystem.Desktop.Services;

public class CountryService : ApiServiceBase
{
    public async Task<List<Country>> GetAllAsync()
    {
        return await GetListAsync<Country>("api/countries");
    }
}

