using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VendingSystem.API.DTOs;
using VendingSystem.Web.Services;

namespace VendingSystem.Web.Controllers;

[AllowAnonymous]
public class AccountController : Controller
{
    private readonly IApiService _apiService;
    private readonly IConfiguration _configuration;

    public AccountController(IApiService apiService, IConfiguration configuration)
    {
        _apiService = apiService;
        _configuration = configuration;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginRequest model, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var response = await _apiService.PostAsync<LoginResponse>("auth/login", model);
        
        if (response == null || string.IsNullOrEmpty(response.Token))
        {
            ModelState.AddModelError("", "Неверный email или пароль");
            return View(model);
        }

        // Сохраняем токен в сессии
        _apiService.SetToken(HttpContext, response.Token);
        
        // Сохраняем информацию о пользователе в сессии
        HttpContext.Session.SetString("UserId", response.User.Id.ToString());
        HttpContext.Session.SetString("UserFullName", response.User.FullName);
        HttpContext.Session.SetString("UserEmail", response.User.Email);
        HttpContext.Session.SetString("UserRole", response.User.Role);

        // Создаем claims для cookie authentication
        var claims = new List<System.Security.Claims.Claim>
        {
            new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, response.User.Id.ToString()),
            new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Name, response.User.FullName),
            new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Email, response.User.Email),
            new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, response.User.Role)
        };

        var claimsIdentity = new System.Security.Claims.ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var authProperties = new AuthenticationProperties
        {
            IsPersistent = false,
            ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(60)
        };

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, 
            new System.Security.Claims.ClaimsPrincipal(claimsIdentity), authProperties);

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        var token = _apiService.GetToken(HttpContext);
        if (!string.IsNullOrEmpty(token))
        {
            await _apiService.PostAsync("auth/logout", new { }, token);
        }

        HttpContext.Session.Clear();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        
        return RedirectToAction("Login", "Account");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}

