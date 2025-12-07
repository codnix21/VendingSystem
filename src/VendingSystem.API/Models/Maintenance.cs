namespace VendingSystem.API.Models;

public class Maintenance
{
    public int Id { get; set; }
    public int VendingMachineId { get; set; }
    public DateTime MaintenanceDate { get; set; }
    public string MaintenanceType { get; set; } = string.Empty; // Planned, Emergency, Repair
    public string? Description { get; set; }
    public string? Problems { get; set; }
    public int PerformedByUserId { get; set; }
    public decimal? DurationHours { get; set; }
    public DateTime CreatedDate { get; set; }

    public VendingMachine? VendingMachine { get; set; }
    public User? PerformedByUser { get; set; }
}

