namespace VendingSystem.API.Models;

public class ServiceRequestStatusHistory
{
    public int Id { get; set; }
    public int ServiceRequestId { get; set; }
    public string? OldStatus { get; set; }
    public string NewStatus { get; set; } = string.Empty;
    public int? ChangedByUserId { get; set; }
    public DateTime ChangeDate { get; set; }
    public string? Reason { get; set; }

    public ServiceRequest? ServiceRequest { get; set; }
    public User? ChangedByUser { get; set; }
}

