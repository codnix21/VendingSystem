namespace VendingSystem.API.Models;

public class ServiceRequest
{
    public int Id { get; set; }
    public int VendingMachineId { get; set; }
    public string RequestType { get; set; } = string.Empty; // Planned, Emergency, Accident
    public int Priority { get; set; } = 0; // 0 - Normal, 1 - High, 2 - Critical
    public string Status { get; set; } = "New"; // New, Assigned, InProgress, Completed, Cancelled
    public int? AssignedToUserId { get; set; }
    public DateTime? ScheduledDate { get; set; }
    public TimeSpan? ScheduledTime { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }

    public VendingMachine? VendingMachine { get; set; }
    public User? AssignedToUser { get; set; }
}

