using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VendingSystem.API.Data;
using VendingSystem.API.Models;

namespace VendingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ModemsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ModemsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<Modem>>> GetAll()
    {
        var modems = await _context.Modems.ToListAsync();
        return Ok(modems);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Modem>> GetById(int id)
    {
        var modem = await _context.Modems.FindAsync(id);
        if (modem == null)
            return NotFound();

        return Ok(modem);
    }

    [HttpPost]
    public async Task<ActionResult<Modem>> Create([FromBody] Modem modem)
    {
        modem.CreatedDate = DateTime.UtcNow;
        _context.Modems.Add(modem);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = modem.Id }, modem);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Modem>> Update(int id, [FromBody] Modem modem)
    {
        var existing = await _context.Modems.FindAsync(id);
        if (existing == null)
            return NotFound();

        existing.SerialNumber = modem.SerialNumber;
        existing.Provider = modem.Provider;
        existing.PhoneNumber = modem.PhoneNumber;
        existing.IMEI = modem.IMEI;
        existing.Status = modem.Status;

        await _context.SaveChangesAsync();
        return Ok(existing);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var modem = await _context.Modems.FindAsync(id);
        if (modem == null)
            return NotFound();

        _context.Modems.Remove(modem);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}

