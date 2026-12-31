
using Microsoft.EntityFrameworkCore;
using ShipmentManagementAPI.Models;

namespace ShipmentManagementAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Shipment> Shipments { get; set; }

        public DbSet<ShipmentStatusHistory>
            ShipmentStatusHistories
        { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Unique shipment number
            modelBuilder.Entity<Shipment>()
                .HasIndex(s => s.ShipmentNumber)
                .IsUnique();

            // Revenue and cost precision
            modelBuilder.Entity<Shipment>()
                .Property(s => s.EstimatedRevenue)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Shipment>()
                .Property(s => s.EstimatedCost)
                .HasPrecision(18, 2);

            // Shipment and status history relationship
            modelBuilder.Entity<Shipment>()
                .HasMany(s => s.StatusHistories)
                .WithOne(h => h.Shipment)
                .HasForeignKey(h => h.ShipmentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
