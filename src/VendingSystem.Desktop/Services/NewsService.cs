using VendingSystem.Desktop.Models;

namespace VendingSystem.Desktop.Services;

public class NewsService : ApiServiceBase
{
    public async Task<List<News>> GetAllAsync()
    {
        return await GetListAsync<News>("api/news");
    }

    public async Task<News?> GetByIdAsync(int id)
    {
        return await GetAsync<News>($"api/news/{id}");
    }
}

