namespace VendingSystem.API.DTOs;

public class MachineMonitoringData
{
    public int MachineId { get; set; }
    public string MachineName { get; set; } = string.Empty;
    public string ConnectionStatus { get; set; } = string.Empty;
    public Dictionary<string, int> Loading { get; set; } = new();
    public decimal Money { get; set; }
    public Dictionary<string, string> EquipmentStatus { get; set; } = new();
    public DateTime SystemTime { get; set; }
}

