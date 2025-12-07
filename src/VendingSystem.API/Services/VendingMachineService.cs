using Microsoft.EntityFrameworkCore;
using VendingSystem.API.Data;
using VendingSystem.API.Models;

namespace VendingSystem.API.Services;

public class VendingMachineService : IVendingMachineService
{
    private readonly ApplicationDbContext _context;

    public VendingMachineService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<VendingMachine>> GetAllAsync()
    {
        return await _context.VendingMachines
            .Include(vm => vm.Company)
            .Include(vm => vm.Modem)
            .Include(vm => vm.Country)
            .ToListAsync();
    }

    public async Task<VendingMachine?> GetByIdAsync(int id)
    {
        return await _context.VendingMachines
            .Include(vm => vm.Company)
            .Include(vm => vm.Modem)
            .Include(vm => vm.Country)
            .FirstOrDefaultAsync(vm => vm.Id == id);
    }

    public async Task<VendingMachine> CreateAsync(VendingMachine machine)
    {
        // Проверка на дублирование серийного номера
        if (await _context.VendingMachines.AnyAsync(vm => vm.SerialNumber == machine.SerialNumber))
        {
            throw new InvalidOperationException("ТА с таким серийным номером уже существует");
        }

        // Проверка на дублирование инвентарного номера
        if (await _context.VendingMachines.AnyAsync(vm => vm.InventoryNumber == machine.InventoryNumber))
        {
            throw new InvalidOperationException("ТА с таким инвентарным номером уже существует");
        }

        machine.CreatedDate = DateTime.UtcNow;
        machine.UpdatedDate = DateTime.UtcNow;

        _context.VendingMachines.Add(machine);
        await _context.SaveChangesAsync();
        return machine;
    }

    public async Task<VendingMachine?> UpdateAsync(int id, VendingMachine machine)
    {
        var existing = await _context.VendingMachines.FindAsync(id);
        if (existing == null)
            return null;

        // Проверки на дублирование
        if (machine.SerialNumber != existing.SerialNumber &&
            await _context.VendingMachines.AnyAsync(vm => vm.SerialNumber == machine.SerialNumber))
        {
            throw new InvalidOperationException("ТА с таким серийным номером уже существует");
        }

        if (machine.InventoryNumber != existing.InventoryNumber &&
            await _context.VendingMachines.AnyAsync(vm => vm.InventoryNumber == machine.InventoryNumber))
        {
            throw new InvalidOperationException("ТА с таким инвентарным номером уже существует");
        }

        existing.Name = machine.Name;
        existing.SerialNumber = machine.SerialNumber;
        existing.InventoryNumber = machine.InventoryNumber;
        existing.Model = machine.Model;
        existing.Manufacturer = machine.Manufacturer;
        existing.MachineType = machine.MachineType;
        existing.Location = machine.Location;
        existing.CountryId = machine.CountryId;
        existing.CompanyId = machine.CompanyId;
        existing.ModemId = machine.ModemId;
        existing.ManufactureDate = machine.ManufactureDate;
        existing.CommissionDate = machine.CommissionDate;
        existing.LastVerificationDate = machine.LastVerificationDate;
        existing.VerificationIntervalMonths = machine.VerificationIntervalMonths;
        existing.NextServiceDate = machine.NextServiceDate;
        existing.ServiceDurationHours = machine.ServiceDurationHours;
        existing.InventoryDate = machine.InventoryDate;
        existing.ResourceHours = machine.ResourceHours;
        existing.Status = machine.Status;
        existing.LastVerificationEmployeeId = machine.LastVerificationEmployeeId;
        existing.UpdatedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var machine = await _context.VendingMachines.FindAsync(id);
        if (machine == null)
            return false;

        _context.VendingMachines.Remove(machine);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UnbindModemAsync(int id)
    {
        var machine = await _context.VendingMachines.FindAsync(id);
        if (machine == null)
            return false;

        machine.ModemId = null;
        await _context.SaveChangesAsync();
        return true;
    }
}

