using VendingSystem.API.DTOs;

namespace VendingSystem.API.Services;

public interface IMonitoringService
{
    Task<MachineMonitoringData?> GetMachineMonitoringDataAsync(int machineId);
    Task<List<MachineMonitoringData>> GetAllMachinesMonitoringDataAsync();
}

