using VendingSystem.Desktop.Models;

namespace VendingSystem.Desktop.Services;

public class DashboardService : ApiServiceBase
{
    private readonly VendingMachineService _machineService;
    private readonly SalesService _salesService;

    public DashboardService()
    {
        _machineService = new VendingMachineService();
        _salesService = new SalesService();
    }

    public async Task<DashboardData> GetDashboardDataAsync()
    {
        var machines = await _machineService.GetAllAsync();
        var sales = await _salesService.GetSalesAsync();
        
        var workingCount = machines.Count(m => m.Status == "Working");
        var brokenCount = machines.Count(m => m.Status == "Broken");
        var inServiceCount = machines.Count(m => m.Status == "InService");
        var totalCount = machines.Count;
        
        var efficiency = totalCount > 0 ? (double)workingCount / totalCount * 100 : 0;
        
        var totalSales = sales.Sum(s => s.TotalAmount);
        var totalCollection = sales.Where(s => s.PaymentMethod == "Cash").Sum(s => s.TotalAmount);
        var maintenanceCount = machines.Count(m => m.NextServiceDate.HasValue && m.NextServiceDate.Value <= DateTime.Now.AddDays(7));
        
        return new DashboardData
        {
            Efficiency = efficiency,
            WorkingCount = workingCount,
            BrokenCount = brokenCount,
            InServiceCount = inServiceCount,
            TotalSales = totalSales,
            TotalCollection = totalCollection,
            MaintenanceCount = maintenanceCount
        };
    }
}

public class DashboardData
{
    public double Efficiency { get; set; }
    public int WorkingCount { get; set; }
    public int BrokenCount { get; set; }
    public int InServiceCount { get; set; }
    public decimal TotalSales { get; set; }
    public decimal TotalCollection { get; set; }
    public int MaintenanceCount { get; set; }
}

