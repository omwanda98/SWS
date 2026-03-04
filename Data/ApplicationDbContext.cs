using Microsoft.EntityFrameworkCore;
using sws.Models;

namespace sws.Data;

public class ApplicationDbContext : DbContext
{
    public DbSet<Soldier> Soldiers { get; set; } = null!;
    public DbSet<Unit> Units { get; set; } = null!;
    public DbSet<Leave> Leaves { get; set; } = null!;
    public DbSet<Pass> Passes { get; set; } = null!;
    public DbSet<WelfareRequest> WelfareRequests { get; set; } = null!;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Soldier → Unit
        // When Unit is deleted → all Soldiers in that unit are deleted (cascade)
        modelBuilder.Entity<Soldier>()
            .HasOne(s => s.Unit)
            .WithMany(u => u.Soldiers)
            .HasForeignKey(s => s.UnitID)
            .OnDelete(DeleteBehavior.Cascade);

        // Leave → Soldier
        // When Soldier is deleted → his Leaves are deleted (cascade)
        modelBuilder.Entity<Leave>()
            .HasOne(l => l.Soldier)
            .WithMany()
            .HasForeignKey(l => l.ServiceNumber)
            .OnDelete(DeleteBehavior.Cascade);

        // Pass → Soldier
        // Same logic as Leave
        modelBuilder.Entity<Pass>()
            .HasOne(p => p.Soldier)
            .WithMany()
            .HasForeignKey(p => p.ServiceNumber)
            .OnDelete(DeleteBehavior.Cascade);

        // WelfareRequest → Soldier
        // When Soldier is deleted → his welfare requests are deleted (cascade)
        modelBuilder.Entity<WelfareRequest>()
            .HasOne(w => w.Soldier)
            .WithMany()
            .HasForeignKey(w => w.ServiceNumber)
            .OnDelete(DeleteBehavior.Cascade);

        // ────────────────────────────────────────────────────────────────
        // WelfareRequest → Unit     ← THIS WAS THE PROBLEM
        // We **disable cascade** here to break the multiple cascade path
        // Options:
        //   • DeleteBehavior.Restrict   → prevents deleting Unit if any request exists
        //   • DeleteBehavior.NoAction   → allows delete, but leaves orphan records
        //   • DeleteBehavior.SetNull    → sets UnitID = NULL (if column is nullable)
        //
        // Most common & safe choice for this kind of system → Restrict or NoAction

        modelBuilder.Entity<WelfareRequest>()
            .HasOne(w => w.Unit)
            .WithMany()                           // no navigation collection on Unit
            .HasForeignKey(w => w.UnitID)
            .OnDelete(DeleteBehavior.Restrict);   // ← recommended

        // Alternative choices you can use instead:

        // modelBuilder.Entity<WelfareRequest>()
        //     .HasOne(w => w.Unit)
        //     .WithMany()
        //     .HasForeignKey(w => w.UnitID)
        //     .OnDelete(DeleteBehavior.NoAction);

        // Or if you make UnitID nullable in the model and want to null it:
        // .OnDelete(DeleteBehavior.SetNull);
    }
}
// Add-Migration InitialDBSetup
// Update-Database