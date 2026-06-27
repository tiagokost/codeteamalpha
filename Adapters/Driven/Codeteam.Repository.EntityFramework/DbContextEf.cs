using Microsoft.EntityFrameworkCore;
using Codeteam.Domain.Entities;
using Codeteam.Domain.Security;

namespace Codeteam.Repository.EntityFramework;

public class DbContextEf : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Company> Companies { get; set; }
    public DbSet<CompanyCategory> CompanyCategories { get; set; }
    public DbSet<CompanyAssociationType> CompanyAssociationTypes { get; set; }
    public DbSet<Offer> Offers { get; set; }
    public DbSet<Tenant> Tenants { get; set; }

    /*protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);

            entity.Property(u => u.Login).IsRequired().HasMaxLength(100);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(200);
            entity.Property(u => u.Password).IsRequired().HasMaxLength(100);
            entity.Property(u => u.Phone).HasMaxLength(15);
            entity.Property(u => u.Name).HasMaxLength(100);

            entity.Ignore(u => u.Auth);

            entity.HasIndex(u => u.Email).IsUnique();
            entity.HasIndex(u => u.Phone).IsUnique();
        });
    }*/
}