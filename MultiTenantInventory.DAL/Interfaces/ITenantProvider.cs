namespace MultiTenantInventory.DAL.Interfaces;

public interface ITenantProvider
{
    int? TenantId { get; }
}