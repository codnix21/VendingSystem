using System.Text.Json;

namespace VendingSystem.Desktop.Services;

public class MonitoringService : ApiServiceBase
{
    public async Task<List<MachineMonitoringData>> GetAllMachinesMonitoringAsync()
    {
        return await GetListAsync<MachineMonitoringData>("api/monitoring/machines");
    }

    public async Task<MachineMonitoringData?> GetMachineMonitoringAsync(int machineId)
    {
        return await GetAsync<MachineMonitoringData>($"api/monitoring/machines/{machineId}");
    }
}

public class MachineMonitoringData
{
    public int MachineId { get; set; }
    public string MachineName { get; set; } = string.Empty;
    public string ConnectionStatus { get; set; } = string.Empty;
    public Dictionary<string, int> Loading { get; set; } = new();
    public decimal Money { get; set; }
    public Dictionary<string, string> EquipmentStatus { get; set; } = new();
    public DateTime SystemTime { get; set; }
    
    // Для отображения в DataGrid
    public string LoadingDisplay => string.Join(", ", Loading.Select(kvp => $"{kvp.Key}: {kvp.Value}%"));
    public string EquipmentDisplay => string.Join(", ", EquipmentStatus.Select(kvp => $"{kvp.Key}: {kvp.Value}"));
}

