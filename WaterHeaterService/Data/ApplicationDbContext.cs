using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WaterHeaterService.Data.Models;

namespace WaterHeaterService.Data
{
    /// <summary>
    /// Database context for the Water Heater Service application
    /// Inherits from IdentityDbContext to include ASP.NET Core Identity tables
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Service requests table
        /// </summary>
        public DbSet<ServiceRequest> ServiceRequests { get; set; } = null!;

        /// <summary>
        /// Configures the database model and relationships
        /// </summary>
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure ServiceRequest entity
            builder.Entity<ServiceRequest>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(1000);

                entity.Property(e => e.DeviceModel)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Address)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.ImagePath)
                    .HasMaxLength(500);

                entity.Property(e => e.Status)
                    .IsRequired();

                entity.Property(e => e.CreatedAt)
                    .IsRequired()
                    .HasDefaultValueSql("GETDATE()");

                // Configure relationship with Customer (ApplicationUser)
                entity.HasOne(e => e.Customer)
                    .WithMany(u => u.ServiceRequests)
                    .HasForeignKey(e => e.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Configure relationship with Technician (ApplicationUser)
                entity.HasOne(e => e.Technician)
                    .WithMany(u => u.AssignedServiceRequests)
                    .HasForeignKey(e => e.TechnicianId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Configure ApplicationUser entity
            builder.Entity<ApplicationUser>(entity =>
            {
                entity.Property(e => e.FirstName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.LastName)
                    .IsRequired()
                    .HasMaxLength(50);
            });
        }
    }
}
