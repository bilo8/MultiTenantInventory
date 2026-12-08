using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MultiTenantInventory.DAL.Models;

namespace MultiTenantInventory.DAL.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(product => product.ProductId);

        builder.Property(product => product.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(product => product.Price)
            .HasPrecision(18, 2);

        builder.HasOne(product => product.Tenant)
            .WithMany(tenant => tenant.Products)
            .HasForeignKey(product => product.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(product => product.Category)
            .WithMany(category => category.Products)
            .HasForeignKey(product => new
            {
                product.TenantId,
                product.CategoryId
            })
            .HasPrincipalKey(category => new
            {
                category.TenantId,
                category.CategoryId
            })
            .OnDelete(DeleteBehavior.Restrict);
    }
}