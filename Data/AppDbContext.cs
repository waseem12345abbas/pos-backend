using Microsoft.EntityFrameworkCore;
using pos_backend.Models;

namespace pos_backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Medicine> Medicines { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── Medicine ──────────────────────────────────────────────────────
            modelBuilder.Entity<Medicine>(entity =>
            {
                entity.HasKey(m => m.Id);
                entity.Property(m => m.Name).IsRequired().HasMaxLength(200);
                entity.Property(m => m.GenericName).HasMaxLength(200);
                entity.Property(m => m.Category).HasMaxLength(100);
                entity.Property(m => m.Manufacturer).HasMaxLength(200);
                entity.Property(m => m.Barcode).HasMaxLength(100);
                entity.Property(m => m.Description).HasMaxLength(500);
                entity.Property(m => m.PurchasePrice).HasColumnType("decimal(10,2)");
                entity.Property(m => m.SellingPrice).HasColumnType("decimal(10,2)");
                entity.Property(m => m.UnitType).HasConversion<int>();

                // Computed columns are NOT stored in DB — ignore them
                entity.Ignore(m => m.TotalPiecesInStock);
                entity.Ignore(m => m.IsLowStock);
                entity.Ignore(m => m.IsExpiringSoon);
                entity.Ignore(m => m.IsExpired);

                entity.HasIndex(m => m.Barcode);
                entity.HasIndex(m => m.Category);
                entity.HasIndex(m => m.Name);
            });

            // ── Order ─────────────────────────────────────────────────────────
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(o => o.Id);
                entity.Property(o => o.InvoiceNumber).IsRequired().HasMaxLength(50);
                entity.Property(o => o.SubTotal).HasColumnType("decimal(10,2)");
                entity.Property(o => o.Discount).HasColumnType("decimal(10,2)");
                entity.Property(o => o.GrandTotal).HasColumnType("decimal(10,2)");
                entity.Property(o => o.AmountPaid).HasColumnType("decimal(10,2)");
                entity.Property(o => o.Status).HasMaxLength(20).HasDefaultValue("Completed");
                entity.Property(o => o.Notes).HasMaxLength(500);

                // Computed Change is not stored
                entity.Ignore(o => o.Change);

                entity.HasIndex(o => o.InvoiceNumber).IsUnique();
                entity.HasIndex(o => o.OrderDate);
            });

            // ── OrderItem ─────────────────────────────────────────────────────
            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.HasKey(oi => oi.Id);
                entity.Property(oi => oi.MedicineName).IsRequired().HasMaxLength(200);
                entity.Property(oi => oi.UnitPricePerPiece).HasColumnType("decimal(10,2)");

                // Computed LineTotal is not stored
                entity.Ignore(oi => oi.LineTotal);

                // Relationship: Order → OrderItems (cascade delete)
                entity.HasOne(oi => oi.Order)
                      .WithMany(o => o.OrderItems)
                      .HasForeignKey(oi => oi.OrderId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Relationship: Medicine → OrderItems (restrict delete so history is kept)
                entity.HasOne(oi => oi.Medicine)
                      .WithMany(m => m.OrderItems)
                      .HasForeignKey(oi => oi.MedicineId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
