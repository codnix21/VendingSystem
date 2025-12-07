using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VendingSystem.Web.Services;

namespace VendingSystem.Web.Controllers;

[Authorize]
public class MaintenanceController : Controller
{
    private readonly IMaintenanceService _maintenanceService;
    private readonly IApiService _apiService;

    public MaintenanceController(IMaintenanceService maintenanceService, IApiService apiService)
    {
        _maintenanceService = maintenanceService;
        _apiService = apiService;
    }

    [HttpGet]
    public async Task<IActionResult> Calendar(int? month, int? year)
    {
        var currentDate = DateTime.Now;
        var viewMonth = month ?? currentDate.Month;
        var viewYear = year ?? currentDate.Year;
        
        var startDate = new DateTime(viewYear, viewMonth, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);
        
        var token = _apiService.GetToken(HttpContext);
        var maintenances = await _maintenanceService.GetByDateRangeAsync(startDate, endDate, token);
        
        var overdue = await _maintenanceService.GetOverdueAsync(token);
        var upcoming = await _maintenanceService.GetUpcomingAsync(7, token);
        
        ViewBag.Month = viewMonth;
        ViewBag.Year = viewYear;
        ViewBag.Maintenances = maintenances;
        ViewBag.Overdue = overdue;
        ViewBag.Upcoming = upcoming;
        
        return View();
    }
}

