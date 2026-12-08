using AutoMapper;
using MultiTenantInventory.BLL.Dto;
using MultiTenantInventory.BLL.ResponseResult;
using MultiTenantInventory.DAL.Models;
using MultiTenantInventory.DAL.Repositories;

namespace MultiTenantInventory.BLL.Services;

public class TenantService : ITenantService
{
    private readonly ITenantRepository _tenantRepository;
    private readonly IMapper _mapper;

    public TenantService(ITenantRepository tenantRepository, IMapper mapper)
    {
        _tenantRepository = tenantRepository;
        _mapper = mapper;
    }

    public async Task<ApiResponse> GetAllAsync()
    {
        var tenants = await _tenantRepository.GetAllAsync();

        if (tenants.Count == 0)
        {
            return new ApiResponse(null, null, ApiResponseCode.NoContent);
        }

        var tenantDtos = _mapper.Map<List<TenantResponseDto>>(tenants);

        return new ApiResponse(
            tenantDtos,
            "Tenants retrieved successfully.",
            ApiResponseCode.Success);
    }

    public async Task<ApiResponse> GetByIdAsync(int id)
    {
        var tenant = await _tenantRepository.GetByIdAsync(id);

        if (tenant is null)
        {
            return new ApiResponse(
                null,
                "Tenant not found.",
                ApiResponseCode.NotFound);
        }

        var tenantDto = _mapper.Map<TenantResponseDto>(tenant);

        return new ApiResponse(
            tenantDto,
            "Tenant retrieved successfully.",
            ApiResponseCode.Success);
    }

    public async Task<ApiResponse> CreateAsync(TenantDto dto)
    {
        var tenant = _mapper.Map<Tenant>(dto);
        await _tenantRepository.AddAsync(tenant);

        var tenantDto = _mapper.Map<TenantResponseDto>(tenant);

        return new ApiResponse(
            tenantDto,
            "Tenant created successfully.",
            ApiResponseCode.Created);
    }

    public async Task<ApiResponse> UpdateAsync(int id, TenantDto dto)
    {
        var tenant = await _tenantRepository.GetByIdAsync(id);

        if (tenant is null)
        {
            return new ApiResponse(
                null,
                "Tenant not found.",
                ApiResponseCode.NotFound);
        }

        _mapper.Map(dto, tenant);
        await _tenantRepository.UpdateAsync(tenant);

        var tenantDto = _mapper.Map<TenantResponseDto>(tenant);

        return new ApiResponse(
            tenantDto,
            "Tenant updated successfully.",
            ApiResponseCode.Success);
    }
}