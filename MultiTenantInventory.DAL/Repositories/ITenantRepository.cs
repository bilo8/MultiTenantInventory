using MultiTenantInventory.DAL.Models;

namespace MultiTenantInventory.DAL.Repositories;

public interface ITenantRepository
{
    Task<List<Tenant>> GetAllAsync();
    Task<Tenant?> GetByIdAsync(int id);
    Task AddAsync(Tenant tenant);
    Task UpdateAsync(Tenant tenant);
}