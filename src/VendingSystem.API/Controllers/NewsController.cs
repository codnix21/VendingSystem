using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VendingSystem.API.Data;
using VendingSystem.API.Models;

namespace VendingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NewsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public NewsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<News>>> GetAll()
    {
        var news = await _context.News
            .Where(n => n.IsPublished)
            .OrderByDescending(n => n.CreatedDate)
            .ToListAsync();
        return Ok(news);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<News>> GetById(int id)
    {
        var news = await _context.News.FindAsync(id);
        if (news == null)
            return NotFound();

        return Ok(news);
    }

    [HttpPost]
    public async Task<ActionResult<News>> Create([FromBody] News news)
    {
        news.CreatedDate = DateTime.UtcNow;
        _context.News.Add(news);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = news.Id }, news);
    }
}

