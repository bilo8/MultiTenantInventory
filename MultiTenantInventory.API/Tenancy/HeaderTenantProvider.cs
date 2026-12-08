using Microsoft.AspNetCore.Http;
using MultiTenantInventory.DAL.Interfaces;

namespace MultiTenantInventory.API.Tenancy;

public class HeaderTenantProvider : ITenantProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HeaderTenantProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int? TenantId
    {
        get
        {
            var tenantIdValue = _httpContextAccessor.HttpContext?
                .Request.Headers["X-Tenant-Id"]
                .ToString();

            return int.TryParse(tenantIdValue, out var tenantId) && tenantId > 0
                ? tenantId
                : null;
        }
    }
}