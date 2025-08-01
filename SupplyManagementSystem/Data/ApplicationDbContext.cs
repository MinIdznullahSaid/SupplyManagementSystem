using Microsoft.EntityFrameworkCore;
using SupplyManagementSystem.Models;
using System.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Company> Companies { get; set; }
    public DbSet<Vendor> Vendors { get; set; }
    public DbSet<BusinessField> BusinessFields { get; set; }
    public DbSet<CompanyType> CompanyTypes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Konfigurasi model tambahan jika diperlukan
    }
}