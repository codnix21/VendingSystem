namespace VendingSystem.API.Models;

public class StatusHistory
{
    public int Id { get; set; }
    public int VendingMachineId { get; set; }
    public string? OldStatus { get; set; }
    public string NewStatus { get; set; } = string.Empty;
    public int? ChangedByUserId { get; set; }
    public DateTime ChangeDate { get; set; }
    public string? Reason { get; set; }

    public VendingMachine? VendingMachine { get; set; }
    public User? ChangedByUser { get; set; }
}

