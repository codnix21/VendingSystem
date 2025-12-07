namespace VendingSystem.API.Models;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int? CompanyId { get; set; }
    public string? PhotoPath { get; set; }
    public DateTime CreatedDate { get; set; }
    public bool IsActive { get; set; }

    public Company? Company { get; set; }
}

