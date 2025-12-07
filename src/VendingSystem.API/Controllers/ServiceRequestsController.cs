using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VendingSystem.API.Data;
using VendingSystem.API.Models;

namespace VendingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ServiceRequestsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ServiceRequestsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<ServiceRequest>>> GetAllRequests()
    {
        var requests = await _context.ServiceRequests
            .Include(sr => sr.VendingMachine)
            .Include(sr => sr.AssignedToUser)
            .OrderByDescending(sr => sr.CreatedDate)
            .ToListAsync();

        return Ok(requests);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ServiceRequest>> GetRequest(int id)
    {
        var request = await _context.ServiceRequests
            .Include(sr => sr.VendingMachine)
            .Include(sr => sr.AssignedToUser)
            .FirstOrDefaultAsync(sr => sr.Id == id);

        if (request == null)
            return NotFound();

        return Ok(request);
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<List<ServiceRequest>>> GetUserRequests(int userId)
    {
        var requests = await _context.ServiceRequests
            .Include(sr => sr.VendingMachine)
            .Where(sr => sr.AssignedToUserId == userId)
            .ToListAsync();

        return Ok(requests);
    }

    [HttpPost("{id}/accept")]
    public async Task<ActionResult> AcceptRequest(int id)
    {
        var request = await _context.ServiceRequests.FindAsync(id);
        if (request == null)
            return NotFound();

        request.Status = "InProgress";
        await _context.SaveChangesAsync();

        return Ok();
    }

    [HttpPost("{id}/reject")]
    public async Task<ActionResult> RejectRequest(int id, [FromBody] RejectRequestDto dto)
    {
        var request = await _context.ServiceRequests.FindAsync(id);
        if (request == null)
            return NotFound();

        request.Status = "Cancelled";
        await _context.SaveChangesAsync();

        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateRequest(int id, [FromBody] ServiceRequest request)
    {
        var existingRequest = await _context.ServiceRequests.FindAsync(id);
        if (existingRequest == null)
            return NotFound();

        existingRequest.VendingMachineId = request.VendingMachineId;
        existingRequest.RequestType = request.RequestType;
        existingRequest.Priority = request.Priority;
        existingRequest.Status = request.Status;
        existingRequest.AssignedToUserId = request.AssignedToUserId;
        existingRequest.ScheduledDate = request.ScheduledDate;
        existingRequest.ScheduledTime = request.ScheduledTime;
        existingRequest.Description = request.Description;
        existingRequest.UpdatedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(existingRequest);
    }

    [HttpPost]
    public async Task<ActionResult<ServiceRequest>> CreateRequest([FromBody] ServiceRequest request)
    {
        request.CreatedDate = DateTime.UtcNow;
        request.UpdatedDate = DateTime.UtcNow;
        
        _context.ServiceRequests.Add(request);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetRequest), new { id = request.Id }, request);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteRequest(int id)
    {
        var request = await _context.ServiceRequests.FindAsync(id);
        if (request == null)
            return NotFound();

        _context.ServiceRequests.Remove(request);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

public class RejectRequestDto
{
    public string Reason { get; set; } = string.Empty;
}

