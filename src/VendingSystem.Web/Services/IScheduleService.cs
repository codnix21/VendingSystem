using VendingSystem.API.Models;

namespace VendingSystem.Web.Services;

public interface IScheduleService
{
    Task<List<ServiceRequest>> GetAssignedTasksAsync(int? engineerId, string? token = null);
    Task<bool> AssignTaskAsync(int taskId, int engineerId, string? token = null);
    Task<bool> ReassignTaskAsync(int taskId, int oldEngineerId, int newEngineerId, DateTime newDate, string? token = null);
    Task<bool> AutoAssignTasksAsync(string? token = null);
}

