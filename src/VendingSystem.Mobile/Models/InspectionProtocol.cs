using SQLite;

namespace VendingSystem.Mobile.Models;

public class InspectionProtocol
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public int ServiceRequestId { get; set; }
    public int VendingMachineId { get; set; }
    public DateTime InspectionDate { get; set; }
    public int PerformedByUserId { get; set; }
    public string InspectionType { get; set; } = string.Empty;
    public string? InspectionData { get; set; }
    public string? PhotosPathsJson { get; set; } // Store List<string> as JSON
    public string? VideoPath { get; set; }
    public string? Notes { get; set; }
    public decimal? Pressure { get; set; }
    public decimal? Temperature { get; set; }
    public int? CounterReading { get; set; }
    public DateTime CreatedDate { get; set; }
    
    [Ignore]
    public List<string>? PhotosPaths 
    { 
        get => string.IsNullOrEmpty(PhotosPathsJson) ? null : System.Text.Json.JsonSerializer.Deserialize<List<string>>(PhotosPathsJson);
        set => PhotosPathsJson = value == null ? null : System.Text.Json.JsonSerializer.Serialize(value);
    }
}

