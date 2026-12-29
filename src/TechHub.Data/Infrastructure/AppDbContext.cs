using Microsoft.EntityFrameworkCore;
using TechHub.Data.Features.Categories;
using TechHub.Data.Features.Customers;
using TechHub.Data.Features.Services;
using TechHub.Data.Features.Settings;

namespace TechHub.Data.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AppSettings> Settings => Set<AppSettings>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<ServiceItem> ServiceItems => Set<ServiceItem>();
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppSettings>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasMaxLength(32);
            entity.Property(e => e.BrandName).HasMaxLength(100);
            entity.Property(e => e.OwnerName).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(32);
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.PaymentInfo).HasMaxLength(500);
            entity.Property(e => e.DefaultInvoiceNote).HasMaxLength(1000);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.HasIndex(e => e.Name).IsUnique();
        });

        modelBuilder.Entity<ServiceItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Code).HasMaxLength(32).IsRequired();
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.DefaultDescription).HasMaxLength(500);
            entity.Property(e => e.Unit).HasMaxLength(32);
            entity.HasIndex(e => e.Code).IsUnique();
            entity.HasOne(e => e.Category)
                  .WithMany()
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Phone).HasMaxLength(32);
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.HasIndex(e => e.Name);
        });
    }
}
