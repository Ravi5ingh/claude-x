using GymScheduler.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GymScheduler.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<TrainerUser> TrainerUsers => Set<TrainerUser>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<GymSession> GymSessions => Set<GymSession>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TrainerUser>()
            .HasIndex(t => t.Email)
            .IsUnique();

        modelBuilder.Entity<Product>()
            .Property(p => p.PriceGbp)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Payment>()
            .Property(p => p.AmountGbp)
            .HasPrecision(10, 2);

        modelBuilder.Entity<GymSession>()
            .HasOne(s => s.Customer)
            .WithMany(c => c.Sessions)
            .HasForeignKey(s => s.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Payment>()
            .HasOne(p => p.Customer)
            .WithMany(c => c.Payments)
            .HasForeignKey(p => p.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Payment>()
            .HasOne(p => p.Product)
            .WithMany()
            .HasForeignKey(p => p.ProductId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
