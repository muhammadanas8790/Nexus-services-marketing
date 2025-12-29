using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NexusServiceMarketingSystem.Models;

namespace NexusServiceMarketingSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<RetailShop> RetailShops { get; set; }
        public DbSet<Vendor> Vendors { get; set; }
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Connection> Connections { get; set; }
        public DbSet<Bill> Bills { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Additional configurations if needed
            builder.Entity<Equipment>()
                .Property(e => e.Price)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Plan>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");
            builder.Entity<Plan>()
                .Property(p => p.Speed)
                .HasColumnType("decimal(18,2)");
             builder.Entity<Plan>()
                .Property(p => p.SecurityDeposit)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Connection>()
                .Property(c => c.DueAmount)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Bill>()
                .Property(b => b.PlanAmount)
                .HasColumnType("decimal(18,2)");
            builder.Entity<Bill>()
                .Property(b => b.EquipmentCharges)
                .HasColumnType("decimal(18,2)");
            builder.Entity<Bill>()
                .Property(b => b.Discount)
                .HasColumnType("decimal(18,2)");
            builder.Entity<Bill>()
                .Property(b => b.TaxAmount)
                .HasColumnType("decimal(18,2)");
            builder.Entity<Bill>()
                .Property(b => b.TotalAmount)
                .HasColumnType("decimal(18,2)");

            // Fix for FK cycles
            builder.Entity<Connection>()
                .HasOne(c => c.Order)
                .WithMany()
                .HasForeignKey(c => c.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Connection>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
