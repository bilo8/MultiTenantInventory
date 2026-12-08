using Microsoft.EntityFrameworkCore;
using MultiTenantInventory.DAL.Data;
using MultiTenantInventory.DAL.Models;

namespace MultiTenantInventory.DAL.Repositories;

public class TenantRepository : ITenantRepository
{
    private readonly ApplicationDbContext _context;

    public TenantRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Tenant>> GetAllAsync()
    {
        return await _context.Tenants
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Tenant?> GetByIdAsync(int id)
    {
        return await _context.Tenants
            .AsNoTracking()
            .FirstOrDefaultAsync(tenant => tenant.TenantId == id);
    }

    public async Task AddAsync(Tenant tenant)
    {
        await _context.Tenants.AddAsync(tenant);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Tenant tenant)
    {
        _context.Tenants.Update(tenant);
        await _context.SaveChangesAsync();
    }
}