using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VendingSystem.API.Data;
using VendingSystem.API.Models;

namespace VendingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SalesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public SalesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<Sale>>> GetAll([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var query = _context.Sales.AsQueryable();

        if (startDate.HasValue)
            query = query.Where(s => s.SaleDateTime >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(s => s.SaleDateTime <= endDate.Value);

        var sales = await query
            .Include(s => s.VendingMachine)
            .Include(s => s.Product)
            .OrderByDescending(s => s.SaleDateTime)
            .ToListAsync();

        return Ok(sales);
    }

    [HttpGet("statistics")]
    public async Task<ActionResult> GetStatistics([FromQuery] int days = 10)
    {
        var startDate = DateTime.UtcNow.AddDays(-days);
        var sales = await _context.Sales
            .Where(s => s.SaleDateTime >= startDate)
            .GroupBy(s => s.SaleDateTime.Date)
            .Select(g => new
            {
                Date = g.Key,
                TotalAmount = g.Sum(s => s.TotalAmount),
                TotalQuantity = g.Sum(s => s.Quantity)
            })
            .OrderBy(x => x.Date)
            .ToListAsync();

        return Ok(sales);
    }
}

