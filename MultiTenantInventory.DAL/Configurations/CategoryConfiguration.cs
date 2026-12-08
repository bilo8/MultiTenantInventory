using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MultiTenantInventory.DAL.Models;

namespace MultiTenantInventory.DAL.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(category => category.CategoryId);

        builder.Property(category => category.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(category => new
        {
            category.TenantId,
            category.Name
        }).IsUnique();

        // This key lets Product reference a category within the same tenant.
        builder.HasAlternateKey(category => new
        {
            category.TenantId,
            category.CategoryId
        });

        builder.HasOne(category => category.Tenant)
            .WithMany(tenant => tenant.Categories)
            .HasForeignKey(category => category.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}