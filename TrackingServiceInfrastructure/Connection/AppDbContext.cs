using Microsoft.EntityFrameworkCore;
using TrackingServiceCore.Models;

namespace TrackingServiceInfrastructure.Connection;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
            {
            }

            // =======================
            //  DbSets (Tables)
            // =======================
            public DbSet<User> Users => Set<User>();
            public DbSet<Role> Roles => Set<Role>();
            public DbSet<UserRole> UserRoles => Set<UserRole>();
            public DbSet<Carrier> Carriers => Set<Carrier>();
            public DbSet<Warehouse> Warehouses => Set<Warehouse>();
            public DbSet<Shipment> Shipments => Set<Shipment>();
            public DbSet<StatusUpdate> StatusUpdates => Set<StatusUpdate>();

            // =======================
            //  Model Configuration
            // =======================
            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
            base.OnModelCreating(modelBuilder);

            // ---------- USER ----------
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);

                entity.Property(u => u.FirstName).HasMaxLength(100);
                entity.Property(u => u.LastName).HasMaxLength(100);
                entity.Property(u => u.Email)
                      .HasMaxLength(255)
                      .IsRequired();

                entity.HasIndex(u => u.Email).IsUnique();
            });

            // ---------- ROLE ----------
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Name)
                      .HasMaxLength(100)
                      .IsRequired();
            });

            // ---------- USERROLE (Many-to-Many) ----------
            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.HasKey(ur => new { ur.UserId, ur.RoleId });

                entity.HasOne(ur => ur.User)
                      .WithMany(u => u.UserRoles)
                      .HasForeignKey(ur => ur.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ur => ur.Role)
                      .WithMany(r => r.UserRoles)
                      .HasForeignKey(ur => ur.RoleId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ---------- CARRIER ----------
            modelBuilder.Entity<Carrier>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Name)
                      .HasMaxLength(150)
                      .IsRequired();
            });

            // ---------- WAREHOUSE ----------
            modelBuilder.Entity<Warehouse>(entity =>
            {
                entity.HasKey(w => w.Id);
                entity.Property(w => w.Code).HasMaxLength(50);
                entity.Property(w => w.Country).HasMaxLength(100);
                entity.Property(w => w.City).HasMaxLength(100);
            });

            // ---------- SHIPMENT ----------
            modelBuilder.Entity<Shipment>(entity =>
            {
                entity.HasKey(s => s.Id);

                entity.Property(s => s.TrackingNumber)
                      .HasMaxLength(100)
                      .IsRequired();

                entity.HasIndex(s => s.TrackingNumber)
                      .IsUnique();

                entity.Property(s => s.OriginCountry).HasMaxLength(100);
                entity.Property(s => s.DestinationCountry).HasMaxLength(100);

                entity.Property(s => s.CurrentStatus)
                      .HasConversion<int>(); // store enum as int

                // Relationship: Shipment -> User (optional)
                entity.HasOne(s => s.User)
                      .WithMany()
                      .HasForeignKey(s => s.UserId)
                      .OnDelete(DeleteBehavior.SetNull);

                // Relationship: Shipment -> Carrier
                entity.HasOne(s => s.Carrier)
                      .WithMany()
                      .HasForeignKey(s => s.CarrierId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Relationship: Shipment -> Warehouse
                entity.HasOne(s => s.Warehouse)
                      .WithMany()
                      .HasForeignKey(s => s.WarehouseId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // ---------- STATUS UPDATE ----------
            modelBuilder.Entity<StatusUpdate>(entity =>
            {
                entity.HasKey(su => su.Id);

                entity.Property(su => su.Location)
                      .HasMaxLength(255);

                entity.Property(su => su.Status)
                      .HasConversion<int>();

                entity.HasOne(su => su.Shipment)
                      .WithMany(s => s.StatusUpdates)
                      .HasForeignKey(su => su.ShipmentId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
      }
}