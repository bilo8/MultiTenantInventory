using MultiTenantInventory.BLL.DTOs;
using MultiTenantInventory.BLL.ResponseResult;

namespace MultiTenantInventory.BLL.Interfaces;

public interface IProductService
{
    Task<ApiResponse> GetAllAsync();
    Task<ApiResponse> GetByIdAsync(int productId);
    Task<ApiResponse> CreateAsync(ProductDto dto);
    Task<ApiResponse> UpdateAsync(int productId, ProductDto dto);
    Task<ApiResponse> DeleteAsync(int productId);
}