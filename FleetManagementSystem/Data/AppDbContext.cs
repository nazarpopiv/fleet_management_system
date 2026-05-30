using FleetManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace FleetManagementSystem.Data;

public class AppDbContext : DbContext
{
    public DbSet<Vehicle> Vehicles { get; set; }

    public DbSet<Driver> Drivers { get; set; }

    public DbSet<FuelRecord> FuelRecords { get; set; }

    public DbSet<ServiceRecord> ServiceRecords { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=fleet.db");
    }
}