using MultiTenantInventory.BLL.Dto;
using MultiTenantInventory.BLL.ResponseResult;

namespace MultiTenantInventory.BLL.Services;

public interface ITenantService
{
    Task<ApiResponse> GetAllAsync();
    Task<ApiResponse> GetByIdAsync(int id);
    Task<ApiResponse> CreateAsync(TenantDto dto);
    Task<ApiResponse> UpdateAsync(int id, TenantDto dto);
}