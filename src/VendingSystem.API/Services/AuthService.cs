using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using VendingSystem.API.Data;
using VendingSystem.API.DTOs;
using VendingSystem.API.Models;
using BCrypt.Net;

namespace VendingSystem.API.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthService> _logger;

    public AuthService(ApplicationDbContext context, IConfiguration configuration, ILogger<AuthService> logger)
    {
        _context = context;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        _logger.LogInformation("Login attempt: Email={Email}", request.Email);

        var user = await _context.Users
            .Include(u => u.Company)
            .FirstOrDefaultAsync(u => u.Email == request.Email && u.IsActive);

        if (user == null)
        {
            _logger.LogWarning("User not found or inactive: {Email}", request.Email);
            return null;
        }

        _logger.LogInformation("User found: Email={Email}, IsActive={IsActive}, PasswordHashLength={Length}, PasswordHashStart={Start}", 
            user.Email, user.IsActive, 
            user.PasswordHash?.Length ?? 0,
            user.PasswordHash != null ? user.PasswordHash.Substring(0, Math.Min(20, user.PasswordHash.Length)) : "NULL");

        // Проверка пароля
        if (string.IsNullOrEmpty(user.PasswordHash))
        {
            _logger.LogWarning("PasswordHash is null or empty for user: {Email}", user.Email);
            return null;
        }

        // Для тестирования: если хеш начинается с "test:", проверяем как простую строку
        // Иначе используем BCrypt
        bool passwordValid = false;
        if (user.PasswordHash.StartsWith("test:"))
        {
            // Простая проверка для тестирования (хеш хранится как "test:Password123!")
            var expectedHash = $"test:{request.Password}";
            passwordValid = user.PasswordHash == expectedHash;
            _logger.LogInformation("Simple password check: Expected length={ExpectedLength}, Actual length={ActualLength}, Valid={Valid}", 
                expectedHash.Length, user.PasswordHash.Length, passwordValid);
            
            if (!passwordValid)
            {
                _logger.LogWarning("Password mismatch. Expected starts with: {ExpectedStart}, Actual starts with: {ActualStart}",
                    expectedHash.Substring(0, Math.Min(15, expectedHash.Length)),
                    user.PasswordHash.Substring(0, Math.Min(15, user.PasswordHash.Length)));
            }
        }
        else
        {
            // Проверка через BCrypt
            try
            {
                passwordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
                _logger.LogInformation("BCrypt password check: Valid={Valid}", passwordValid);
            }
            catch (Exception ex)
            {
                // Если хеш невалидный, пробуем простую проверку
                _logger.LogError(ex, "BCrypt error during password verification");
                passwordValid = false;
            }
        }

        if (!passwordValid)
        {
            _logger.LogWarning("Password validation failed for user: {Email}", user.Email);
            return null;
        }

        _logger.LogInformation("Login successful for user: {Email}", user.Email);

        var token = GenerateJwtToken(user);
        var refreshToken = GenerateRefreshToken();

        // В реальном приложении сохранить refresh token в БД

        return new LoginResponse
        {
            Token = token,
            RefreshToken = refreshToken,
            User = new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                PhotoPath = user.PhotoPath,
                CompanyId = user.CompanyId
            }
        };
    }

    public Task<string?> RefreshTokenAsync(string refreshToken)
    {
        // Реализация обновления токена
        return Task.FromResult<string?>(null);
    }

    public Task<bool> LogoutAsync(string token)
    {
        // Реализация инвалидации токена
        return Task.FromResult(true);
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"];
        var issuer = jwtSettings["Issuer"];
        var audience = jwtSettings["Audience"];
        var expirationMinutes = int.Parse(jwtSettings["ExpirationMinutes"] ?? "60");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string GenerateRefreshToken()
    {
        return Guid.NewGuid().ToString();
    }
}

