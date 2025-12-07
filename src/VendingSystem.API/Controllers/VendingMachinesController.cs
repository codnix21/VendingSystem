using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VendingSystem.API.Models;
using VendingSystem.API.Services;

namespace VendingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VendingMachinesController : ControllerBase
{
    private readonly IVendingMachineService _service;

    public VendingMachinesController(IVendingMachineService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<VendingMachine>>> GetAll()
    {
        var machines = await _service.GetAllAsync();
        return Ok(machines);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<VendingMachine>> GetById(int id)
    {
        var machine = await _service.GetByIdAsync(id);
        if (machine == null)
            return NotFound();

        return Ok(machine);
    }

    [HttpPost]
    public async Task<ActionResult<VendingMachine>> Create([FromBody] VendingMachine machine)
    {
        try
        {
            var created = await _service.CreateAsync(machine);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<VendingMachine>> Update(int id, [FromBody] VendingMachine machine)
    {
        try
        {
            var updated = await _service.UpdateAsync(id, machine);
            if (updated == null)
                return NotFound();

            return Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpPost("{id}/unbind-modem")]
    public async Task<ActionResult> UnbindModem(int id)
    {
        var result = await _service.UnbindModemAsync(id);
        if (!result)
            return NotFound();

        return Ok(new { message = "Модем успешно отвязан" });
    }
}

