using Microsoft.EntityFrameworkCore;
using MultiTenantInventory.DAL.Interfaces;
using MultiTenantInventory.DAL.Models;

namespace MultiTenantInventory.DAL.Data;

public class ApplicationDbContext : DbContext
{
    private readonly ITenantProvider _tenantProvider;

    public int? CurrentTenantId => _tenantProvider.TenantId;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ITenantProvider tenantProvider)
        : base(options)
    {
        _tenantProvider = tenantProvider;
    }

    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);

        modelBuilder.Entity<Category>()
            .HasQueryFilter(category =>
                category.TenantId == CurrentTenantId);

        modelBuilder.Entity<Product>()
            .HasQueryFilter(product =>
                product.TenantId == CurrentTenantId);
    }
}