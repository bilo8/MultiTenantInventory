using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MultiTenantInventory.DAL.Models;

namespace MultiTenantInventory.DAL.Configurations;

public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.HasKey(tenant => tenant.TenantId);

        builder.Property(tenant => tenant.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.HasIndex(tenant => tenant.Name)
            .IsUnique();
    }
}