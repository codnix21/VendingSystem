using SQLite;

namespace VendingSystem.Mobile.Models;

public class ServiceRequest
{
    [PrimaryKey]
    public int Id { get; set; }
    public int VendingMachineId { get; set; }
    public string RequestType { get; set; } = string.Empty;
    public int Priority { get; set; }
    public string Status { get; set; } = string.Empty;
    public int? AssignedToUserId { get; set; }
    public DateTime? ScheduledDate { get; set; }
    public string? ScheduledTimeString { get; set; } // Store TimeSpan as string for SQLite
    public string? Description { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    
    [Ignore]
    public TimeSpan? ScheduledTime 
    { 
        get => string.IsNullOrEmpty(ScheduledTimeString) ? null : TimeSpan.Parse(ScheduledTimeString);
        set => ScheduledTimeString = value?.ToString();
    }
    
    [Ignore]
    public VendingMachine? VendingMachine { get; set; }
    
    [Ignore]
    public UserDto? AssignedToUser { get; set; }
}

public class VendingMachine
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
}

