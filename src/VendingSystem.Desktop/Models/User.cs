namespace VendingSystem.Desktop.Models;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? PhotoPath { get; set; }
    public int? CompanyId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; }
    
    public Company? Company { get; set; }
    
    public string CompanyName => Company?.Name ?? "Не указано";
    public string RoleDisplayName => Role switch
    {
        "Admin" or "Administrator" => "Администратор",
        "Franchisee" => "Франчайзер",
        "Manager" => "Менеджер",
        "Engineer" => "Инженер",
        _ => Role
    };
}

