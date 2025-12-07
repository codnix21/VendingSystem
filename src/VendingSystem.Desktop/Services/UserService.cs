using VendingSystem.Desktop.Models;

namespace VendingSystem.Desktop.Services;

public class UserService : ApiServiceBase
{
    public async Task<List<User>> GetAllAsync()
    {
        return await GetListAsync<User>("api/users");
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await GetAsync<User>($"api/users/{id}");
    }

    public async Task<User?> CreateAsync(User user)
    {
        return await PostAsync<User>("api/users", user);
    }

    public async Task<bool> UpdateAsync(int id, User user)
    {
        return await PutAsync($"api/users/{id}", user);
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        return await DeleteAsync($"api/users/{id}");
    }
}

