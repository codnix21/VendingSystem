namespace VendingSystem.Desktop.Models;

public class VendingMachine
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string InventoryNumber { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public string MachineType { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public int CountryId { get; set; }
    public int CompanyId { get; set; }
    public int? ModemId { get; set; }
    public DateTime ManufactureDate { get; set; }
    public DateTime CommissionDate { get; set; }
    public DateTime? LastVerificationDate { get; set; }
    public int? VerificationIntervalMonths { get; set; }
    public DateTime? NextServiceDate { get; set; }
    public int? ServiceDurationHours { get; set; }
    public DateTime? InventoryDate { get; set; }
    public int ResourceHours { get; set; }
    public decimal TotalRevenue { get; set; }
    public string Status { get; set; } = "Working";
    public int? LastVerificationEmployeeId { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }
    
    public Company? Company { get; set; }
    public Modem? Modem { get; set; }
    public Country? Country { get; set; }
    
    public string CompanyName => Company?.Name ?? "Не указано";
    public string ModemSerialNumber => Modem?.SerialNumber ?? "Не привязан";
    
    public string StatusDisplay => Status switch
    {
        "Working" => "Работает",
        "Broken" => "Не работает",
        "InService" => "На обслуживании",
        _ => Status
    };
    
    public string MachineTypeDisplay => MachineType switch
    {
        "CardOnly" => "Только карта",
        "CashOnly" => "Только наличные",
        "Both" => "Карта и наличные",
        _ => MachineType
    };
}

public class Company
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
}

public class Country
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}

