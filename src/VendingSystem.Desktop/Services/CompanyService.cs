using VendingSystem.Desktop.Models;

namespace VendingSystem.Desktop.Services;

public class CompanyService : ApiServiceBase
{
    public async Task<List<Company>> GetAllAsync()
    {
        return await GetListAsync<Company>("api/companies");
    }

    public async Task<Company?> GetByIdAsync(int id)
    {
        return await GetAsync<Company>($"api/companies/{id}");
    }

    public async Task<Company?> CreateAsync(Company company)
    {
        return await PostAsync<Company>("api/companies", company);
    }

    public async Task<bool> UpdateAsync(int id, Company company)
    {
        return await PutAsync($"api/companies/{id}", company);
    }

    public async Task<bool> DeleteCompanyAsync(int id)
    {
        return await DeleteAsync($"api/companies/{id}");
    }
}

