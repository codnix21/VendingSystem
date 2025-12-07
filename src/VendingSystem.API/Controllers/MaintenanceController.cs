using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VendingSystem.API.Data;
using VendingSystem.API.Models;

namespace VendingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MaintenanceController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public MaintenanceController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<Maintenance>>> GetAll([FromQuery] int? machineId)
    {
        var query = _context.Maintenance.AsQueryable();

        if (machineId.HasValue)
            query = query.Where(m => m.VendingMachineId == machineId.Value);

        var maintenance = await query
            .Include(m => m.VendingMachine)
            .Include(m => m.PerformedByUser)
            .OrderByDescending(m => m.MaintenanceDate)
            .ToListAsync();

        return Ok(maintenance);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Maintenance>> GetById(int id)
    {
        var maintenance = await _context.Maintenance
            .Include(m => m.VendingMachine)
            .Include(m => m.PerformedByUser)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (maintenance == null)
            return NotFound();

        return Ok(maintenance);
    }

    [HttpPost]
    public async Task<ActionResult<Maintenance>> Create([FromBody] Maintenance maintenance)
    {
        maintenance.CreatedDate = DateTime.UtcNow;
        _context.Maintenance.Add(maintenance);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = maintenance.Id }, maintenance);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Maintenance>> Update(int id, [FromBody] Maintenance maintenance)
    {
        var existingMaintenance = await _context.Maintenance.FindAsync(id);
        if (existingMaintenance == null)
            return NotFound();

        existingMaintenance.VendingMachineId = maintenance.VendingMachineId;
        existingMaintenance.MaintenanceDate = maintenance.MaintenanceDate;
        existingMaintenance.MaintenanceType = maintenance.MaintenanceType;
        existingMaintenance.Description = maintenance.Description;
        existingMaintenance.PerformedByUserId = maintenance.PerformedByUserId;
        existingMaintenance.DurationHours = maintenance.DurationHours;
        existingMaintenance.Problems = maintenance.Problems;

        await _context.SaveChangesAsync();

        return Ok(existingMaintenance);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var maintenance = await _context.Maintenance.FindAsync(id);
        if (maintenance == null)
            return NotFound();

        _context.Maintenance.Remove(maintenance);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

