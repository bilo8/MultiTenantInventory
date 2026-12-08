using AutoMapper;
using MultiTenantInventory.BLL.Dto;
using MultiTenantInventory.DAL.Models;

namespace MultiTenantInventory.BLL.Mapping;

public class TenantProfile : Profile
{
    public TenantProfile()
    {
        CreateMap<Tenant, TenantResponseDto>();
        CreateMap<TenantDto, Tenant>()
            .ForMember(tenant => tenant.TenantId, option => option.Ignore());
    }
}