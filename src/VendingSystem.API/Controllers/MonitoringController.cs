using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VendingSystem.API.Services;

namespace VendingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MonitoringController : ControllerBase
{
    private readonly IMonitoringService _service;

    public MonitoringController(IMonitoringService service)
    {
        _service = service;
    }

    [HttpGet("machines")]
    public async Task<ActionResult> GetAllMachines()
    {
        var data = await _service.GetAllMachinesMonitoringDataAsync();
        return Ok(data);
    }

    [HttpGet("machines/{id}")]
    public async Task<ActionResult> GetMachine(int id)
    {
        var data = await _service.GetMachineMonitoringDataAsync(id);
        if (data == null)
            return NotFound();

        return Ok(data);
    }
}

