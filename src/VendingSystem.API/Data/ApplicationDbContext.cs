using Microsoft.EntityFrameworkCore;
using VendingSystem.API.Models;

namespace VendingSystem.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Company> Companies { get; set; }
    public DbSet<VendingMachine> VendingMachines { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<MachineProduct> MachineProducts { get; set; }
    public DbSet<Sale> Sales { get; set; }
    public DbSet<Maintenance> Maintenance { get; set; }
    public DbSet<ServiceRequest> ServiceRequests { get; set; }
    public DbSet<Modem> Modems { get; set; }
    public DbSet<Country> Countries { get; set; }
    public DbSet<StatusHistory> StatusHistory { get; set; }
    public DbSet<ServiceRequestStatusHistory> ServiceRequestStatusHistory { get; set; }
    public DbSet<InspectionProtocol> InspectionProtocols { get; set; }
    public DbSet<EmployeeCompetency> EmployeeCompetencies { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<News> News { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasOne(u => u.Company).WithMany().HasForeignKey(u => u.CompanyId).OnDelete(DeleteBehavior.Restrict);
        });

        // VendingMachine configuration
        modelBuilder.Entity<VendingMachine>(entity =>
        {
            entity.HasIndex(e => e.SerialNumber).IsUnique();
            entity.HasIndex(e => e.InventoryNumber).IsUnique();
            entity.HasOne(vm => vm.Company).WithMany().HasForeignKey(vm => vm.CompanyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(vm => vm.Country).WithMany().HasForeignKey(vm => vm.CountryId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(vm => vm.Modem).WithMany().HasForeignKey(vm => vm.ModemId).OnDelete(DeleteBehavior.SetNull);
        });

        // MachineProduct unique constraint
        modelBuilder.Entity<MachineProduct>(entity =>
        {
            entity.HasIndex(e => new { e.VendingMachineId, e.ProductId }).IsUnique();
        });

        // EmployeeCompetency unique constraint
        modelBuilder.Entity<EmployeeCompetency>(entity =>
        {
            entity.HasIndex(e => new { e.UserId, e.MachineModel }).IsUnique();
        });
    }
}

