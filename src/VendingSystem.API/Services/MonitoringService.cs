using Microsoft.EntityFrameworkCore;
using VendingSystem.API.Data;
using VendingSystem.API.DTOs;
using System.Security.Cryptography;

namespace VendingSystem.API.Services;

public class MonitoringService : IMonitoringService
{
    private readonly ApplicationDbContext _context;
    private static readonly Random _random = new();

    public MonitoringService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<MachineMonitoringData?> GetMachineMonitoringDataAsync(int machineId)
    {
        var machine = await _context.VendingMachines
            .Include(vm => vm.Modem)
            .FirstOrDefaultAsync(vm => vm.Id == machineId);

        if (machine == null)
            return null;

        return GenerateMonitoringData(machine);
    }

    public async Task<List<MachineMonitoringData>> GetAllMachinesMonitoringDataAsync()
    {
        var machines = await _context.VendingMachines
            .Include(vm => vm.Modem)
            .ToListAsync();

        return machines.Select(GenerateMonitoringData).ToList();
    }

    private MachineMonitoringData GenerateMonitoringData(Models.VendingMachine machine)
    {
        // Эмуляция данных для мониторинга
        var connectionStatus = machine.ModemId.HasValue ? GetRandomConnectionStatus() : "Отключен";
        var loading = GenerateLoadingData();
        var money = GenerateMoneyData();
        var equipmentStatus = GenerateEquipmentStatus();

        return new MachineMonitoringData
        {
            MachineId = machine.Id,
            MachineName = machine.Name,
            ConnectionStatus = connectionStatus,
            Loading = loading,
            Money = money,
            EquipmentStatus = equipmentStatus,
            SystemTime = DateTime.Now
        };
    }

    private string GetRandomConnectionStatus()
    {
        var statuses = new[] { "Подключен", "Нестабильно", "Отключен" };
        return statuses[_random.Next(statuses.Length)];
    }

    private Dictionary<string, int> GenerateLoadingData()
    {
        return new Dictionary<string, int>
        {
            { "Кофе", _random.Next(20, 100) },
            { "Сахар", _random.Next(30, 100) },
            { "Молоко", _random.Next(25, 100) },
            { "Стаканы", _random.Next(50, 200) },
            { "Крышки", _random.Next(50, 200) }
        };
    }

    private decimal GenerateMoneyData()
    {
        return _random.Next(1000, 50000);
    }

    private Dictionary<string, string> GenerateEquipmentStatus()
    {
        return new Dictionary<string, string>
        {
            { "Температура", $"{_random.Next(18, 25)}°C" },
            { "Давление", $"{_random.Next(1, 3)} бар" },
            { "Напряжение", $"{_random.Next(220, 240)}V" }
        };
    }
}

