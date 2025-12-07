using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VendingSystem.API.Data;
using VendingSystem.API.Models;

namespace VendingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InspectionProtocolsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public InspectionProtocolsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<InspectionProtocol>> Create([FromBody] InspectionProtocol protocol)
    {
        protocol.CreatedDate = DateTime.UtcNow;
        _context.InspectionProtocols.Add(protocol);
        await _context.SaveChangesAsync();

        // Обновляем статус заявки
        var request = await _context.ServiceRequests.FindAsync(protocol.ServiceRequestId);
        if (request != null)
        {
            request.Status = "Completed";
            await _context.SaveChangesAsync();
        }

        return CreatedAtAction(nameof(GetById), new { id = protocol.Id }, protocol);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<InspectionProtocol>> GetById(int id)
    {
        var protocol = await _context.InspectionProtocols.FindAsync(id);
        if (protocol == null)
            return NotFound();

        return Ok(protocol);
    }
}

