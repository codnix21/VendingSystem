namespace VendingSystem.API.Models;

public class InspectionProtocol
{
    public int Id { get; set; }
    public int ServiceRequestId { get; set; }
    public int VendingMachineId { get; set; }
    public DateTime InspectionDate { get; set; }
    public int PerformedByUserId { get; set; }
    public string InspectionType { get; set; } = string.Empty; // Planned, Emergency
    public string? InspectionData { get; set; } // JSON
    public string? PhotosPaths { get; set; } // JSON array
    public string? VideoPath { get; set; }
    public string? Notes { get; set; }
    public decimal? Pressure { get; set; }
    public decimal? Temperature { get; set; }
    public int? CounterReading { get; set; }
    public DateTime CreatedDate { get; set; }

    public ServiceRequest? ServiceRequest { get; set; }
    public VendingMachine? VendingMachine { get; set; }
    public User? PerformedByUser { get; set; }
}

