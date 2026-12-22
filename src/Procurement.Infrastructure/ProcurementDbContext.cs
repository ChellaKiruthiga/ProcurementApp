using Microsoft.EntityFrameworkCore;
using Procurement.Domain;

namespace Procurement.Infrastructure;

public class ProcurementDbContext(DbContextOptions<ProcurementDbContext> options)
    : DbContext(options)
{
    public DbSet<PurchaseRequest> PurchaseRequests => Set<PurchaseRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PurchaseRequest>(e =>
        {
            e.Property(r => r.Title).HasMaxLength(200);
            e.Property(r => r.RequestedBy).HasMaxLength(100);
            e.Property(r => r.RejectionReason).HasMaxLength(500);
            e.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
            e.HasMany(r => r.LineItems).WithOne().IsRequired();
        });

        modelBuilder.Entity<LineItem>(e =>
 {
     e.Property(i => i.Description).HasMaxLength(200);
     e.Property(i => i.UnitPrice).HasPrecision(18, 2);
 });

    }
}