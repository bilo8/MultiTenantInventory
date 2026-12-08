using MultiTenantInventory.BLL.Dto;
using MultiTenantInventory.BLL.ResponseResult;

namespace MultiTenantInventory.BLL.Services;

public interface ICategoryService
{
    Task<ApiResponse> GetAllAsync();
    Task<ApiResponse> GetByIdAsync(int id);
    Task<ApiResponse> CreateAsync(CategoryDto dto);
    Task<ApiResponse> UpdateAsync(int id, CategoryDto dto);
    Task<ApiResponse> DeleteAsync(int id);
}