using DotNET.ShiftsLogger.Models;
using Microsoft.EntityFrameworkCore;

namespace DotNET.ShiftsLogger.Data;

public class ShiftsLoggerDbContext : DbContext
{
    public ShiftsLoggerDbContext(DbContextOptions<ShiftsLoggerDbContext> options) : base(options)
    {
    }

    public DbSet<Shift> Shifts { get; set; }
    public DbSet<Worker> Workers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Worker Relationship with Shifts.
        modelBuilder.Entity<Worker>()
            .HasMany(e => e.Shifts)
            .WithOne(e => e.Worker)
            .HasForeignKey(e => e.WorkerId)
            .HasPrincipalKey(e => e.Id)
            .OnDelete(DeleteBehavior.Cascade);
    }
}