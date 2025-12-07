using VendingSystem.Desktop.Models;

namespace VendingSystem.Desktop.Services;

public class ProductService : ApiServiceBase
{
    public async Task<List<Product>> GetAllAsync()
    {
        return await GetListAsync<Product>("api/products");
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await GetAsync<Product>($"api/products/{id}");
    }

    public async Task<Product?> CreateAsync(Product product)
    {
        return await PostAsync<Product>("api/products", product);
    }

    public async Task<bool> UpdateAsync(int id, Product product)
    {
        return await PutAsync($"api/products/{id}", product);
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        return await DeleteAsync($"api/products/{id}");
    }
}

