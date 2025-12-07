namespace VendingSystem.Desktop.Models;

public class Modem
{
    public int Id { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public string? Provider { get; set; }
    public string? PhoneNumber { get; set; }
    public string? IMEI { get; set; }
    public string Status { get; set; } = "Active";
    public DateTime CreatedDate { get; set; }
    
    public string StatusDisplay => Status switch
    {
        "Active" => "Активен",
        "Inactive" => "Неактивен",
        "Error" => "Ошибка",
        _ => Status
    };
}

