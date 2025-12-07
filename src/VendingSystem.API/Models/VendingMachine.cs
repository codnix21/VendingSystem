namespace VendingSystem.API.Models;

public class VendingMachine
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string InventoryNumber { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public string MachineType { get; set; } = string.Empty; // CardOnly, CashOnly, Both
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
    
    public string Status { get; set; } = "Working"; // Working, Broken, InService
    public int? LastVerificationEmployeeId { get; set; }
    
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }

    public Country? Country { get; set; }
    public Company? Company { get; set; }
    public Modem? Modem { get; set; }
    public User? LastVerificationEmployee { get; set; }
}

