using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VendingSystem.API.Models;
using VendingSystem.Web.Services;

namespace VendingSystem.Web.Controllers;

[Authorize]
public class ScheduleController : Controller
{
    private readonly IScheduleService _scheduleService;
    private readonly IApiService _apiService;

    public ScheduleController(IScheduleService scheduleService, IApiService apiService)
    {
        _scheduleService = scheduleService;
        _apiService = apiService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? engineerId)
    {
        var token = _apiService.GetToken(HttpContext);
        var tasks = await _scheduleService.GetAssignedTasksAsync(engineerId, token);
        
        // Получаем всех инженеров
        var engineers = await _apiService.GetAsync<List<User>>("users", token);
        var engineersList = engineers?.Where(u => u.Role == "Engineer" && u.IsActive).ToList() ?? new List<User>();
        
        ViewBag.Engineers = engineersList;
        ViewBag.SelectedEngineerId = engineerId;
        
        return View(tasks);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AutoAssign()
    {
        var token = _apiService.GetToken(HttpContext);
        var success = await _scheduleService.AutoAssignTasksAsync(token);
        
        if (success)
        {
            TempData["Success"] = "Задачи успешно распределены";
        }
        else
        {
            TempData["Error"] = "Ошибка при распределении задач";
        }
        
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reassign(int taskId, int newEngineerId, string newDate)
    {
        var token = _apiService.GetToken(HttpContext);
        
        // Получаем текущую задачу
        var task = await _apiService.GetAsync<ServiceRequest>($"servicerequests/{taskId}", token);
        if (task == null)
        {
            TempData["Error"] = "Задача не найдена";
            return RedirectToAction("Index");
        }
        
        // Парсим дату
        if (!DateTime.TryParse(newDate, out DateTime parsedDate))
        {
            TempData["Error"] = "Неверный формат даты";
            return RedirectToAction("Index");
        }
        
        var oldEngineerId = task.AssignedToUserId ?? 0;
        var success = await _scheduleService.ReassignTaskAsync(taskId, oldEngineerId, newEngineerId, parsedDate, token);
        
        if (success)
        {
            TempData["Success"] = "Задача успешно переназначена";
        }
        else
        {
            TempData["Error"] = "Ошибка при переназначении задачи";
        }
        
        return RedirectToAction("Index");
    }
}

