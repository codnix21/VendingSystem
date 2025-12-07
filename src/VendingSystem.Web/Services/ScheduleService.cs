using VendingSystem.API.Models;

namespace VendingSystem.Web.Services;

public class ScheduleService : IScheduleService
{
    private readonly IApiService _apiService;

    public ScheduleService(IApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<List<ServiceRequest>> GetAssignedTasksAsync(int? engineerId, string? token = null)
    {
        var result = await _apiService.GetAsync<List<ServiceRequest>>("servicerequests", token);
        if (result == null) return new List<ServiceRequest>();
        
        if (engineerId.HasValue)
        {
            return result.Where(r => r.AssignedToUserId == engineerId).ToList();
        }
        
        return result;
    }

    public async Task<bool> AssignTaskAsync(int taskId, int engineerId, string? token = null)
    {
        // Получаем задачу
        var task = await _apiService.GetAsync<ServiceRequest>($"servicerequests/{taskId}", token);
        if (task == null) return false;
        
        // Обновляем задачу
        task.AssignedToUserId = engineerId;
        return await _apiService.PutAsync($"servicerequests/{taskId}", task, token);
    }

    public async Task<bool> ReassignTaskAsync(int taskId, int oldEngineerId, int newEngineerId, DateTime newDate, string? token = null)
    {
        // Получаем задачу
        var task = await _apiService.GetAsync<ServiceRequest>($"servicerequests/{taskId}", token);
        if (task == null) return false;
        
        // Обновляем задачу
        task.AssignedToUserId = newEngineerId;
        task.ScheduledDate = newDate;
        return await _apiService.PutAsync($"servicerequests/{taskId}", task, token);
    }

    public async Task<bool> AutoAssignTasksAsync(string? token = null)
    {
        // Получаем все незанятые задачи
        var allTasks = await _apiService.GetAsync<List<ServiceRequest>>("servicerequests", token);
        if (allTasks == null) return false;
        
        var unassignedTasks = allTasks.Where(t => !t.AssignedToUserId.HasValue && (t.Status == "New" || t.Status == "Pending")).ToList();
        
        // Получаем всех инженеров
        var engineers = await _apiService.GetAsync<List<User>>("users", token);
        if (engineers == null) return false;
        
        var engineersList = engineers.Where(u => u.Role == "Engineer" && u.IsActive).ToList();
        if (!engineersList.Any()) return false;
        
        // Простое распределение по кругу
        int engineerIndex = 0;
        foreach (var task in unassignedTasks)
        {
            var engineer = engineersList[engineerIndex % engineersList.Count];
            await AssignTaskAsync(task.Id, engineer.Id, token);
            engineerIndex++;
        }
        
        return true;
    }
}

