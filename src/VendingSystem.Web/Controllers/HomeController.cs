using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VendingSystem.Web.Services;

namespace VendingSystem.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly IApiService _apiService;

    public HomeController(IApiService apiService)
    {
        _apiService = apiService;
    }

    public IActionResult Index()
    {
        var userName = HttpContext.Session.GetString("UserFullName");
        var userRole = HttpContext.Session.GetString("UserRole");
        
        ViewBag.UserName = userName;
        ViewBag.UserRole = userRole;
        
        return View();
    }

    public IActionResult Error()
    {
        return View();
    }
}

