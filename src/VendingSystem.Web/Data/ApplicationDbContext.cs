using Microsoft.EntityFrameworkCore;
using VendingSystem.API.Models;

namespace VendingSystem.Web.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    // Модели будут добавлены позже, когда будет реализован функционал
    // public DbSet<VendingMachine> VendingMachines { get; set; }
    // public DbSet<ServiceRequest> ServiceRequests { get; set; }
    // public DbSet<User> Users { get; set; }
}

