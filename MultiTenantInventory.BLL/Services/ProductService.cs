using AutoMapper;
using MultiTenantInventory.BLL.DTOs;
using MultiTenantInventory.BLL.Interfaces;
using MultiTenantInventory.BLL.ResponseResult;
using MultiTenantInventory.DAL.Interfaces;
using MultiTenantInventory.DAL.Models;
using MultiTenantInventory.DAL.Repositories;

namespace MultiTenantInventory.BLL.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ITenantRepository _tenantRepository;
    private readonly ITenantProvider _tenantProvider;
    private readonly IMapper _mapper;

    public ProductService(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        ITenantRepository tenantRepository,
        ITenantProvider tenantProvider,
        IMapper mapper)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _tenantRepository = tenantRepository;
        _tenantProvider = tenantProvider;
        _mapper = mapper;
    }

    public async Task<ApiResponse> GetAllAsync()
    {
        var tenantError = await ValidateTenantAsync();
        if (tenantError is not null)
            return tenantError;

        var products = await _productRepository.GetAllAsync();

        if (products.Count == 0)
        {
            return new ApiResponse(
                null,
                "No products found.",
                ApiResponseCode.NoContent);
        }

        var data = _mapper.Map<List<ProductResponseDto>>(products);

        return new ApiResponse(
            data,
            "Products retrieved successfully.",
            ApiResponseCode.Success);
    }

    public async Task<ApiResponse> GetByIdAsync(int productId)
    {
        var tenantError = await ValidateTenantAsync();
        if (tenantError is not null)
            return tenantError;

        var product = await _productRepository.GetByIdAsync(productId);

        if (product is null)
        {
            return new ApiResponse(
                null,
                "Product not found.",
                ApiResponseCode.NotFound);
        }

        var data = _mapper.Map<ProductResponseDto>(product);

        return new ApiResponse(
            data,
            "Product retrieved successfully.",
            ApiResponseCode.Success);
    }

    public async Task<ApiResponse> CreateAsync(ProductDto dto)
    {
        var tenantError = await ValidateTenantAsync();
        if (tenantError is not null)
            return tenantError;

        var tenantId = _tenantProvider.TenantId!.Value;
        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);

        if (category is null)
        {
            return new ApiResponse(
                null,
                "Category not found for this tenant.",
                ApiResponseCode.NotFound);
        }

        var product = _mapper.Map<Product>(dto);
        product.TenantId = tenantId;

        // CategoryId establishes the relationship.
        // Do not assign the Category navigation here.
        await _productRepository.AddAsync(product);

        var createdProduct =
            await _productRepository.GetByIdAsync(product.ProductId);

        var data = _mapper.Map<ProductResponseDto>(
            createdProduct ?? product);

        return new ApiResponse(
            data,
            "Product created successfully.",
            ApiResponseCode.Created);
    }

    public async Task<ApiResponse> UpdateAsync(int productId, ProductDto dto)
    {
        var tenantError = await ValidateTenantAsync();
        if (tenantError is not null)
            return tenantError;

        var product = await _productRepository.GetByIdAsync(productId);

        if (product is null)
        {
            return new ApiResponse(
                null,
                "Product not found.",
                ApiResponseCode.NotFound);
        }

        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);

        if (category is null)
        {
            return new ApiResponse(
                null,
                "Category not found for this tenant.",
                ApiResponseCode.NotFound);
        }

        // The product is already tracked by EF Core.
        // Mapping updates CategoryId and the other DTO fields.
        // Do not replace its Category navigation instance.
        _mapper.Map(dto, product);

        await _productRepository.UpdateAsync(product);

        var updatedProduct =
            await _productRepository.GetByIdAsync(product.ProductId);

        var data = _mapper.Map<ProductResponseDto>(
            updatedProduct ?? product);

        return new ApiResponse(
            data,
            "Product updated successfully.",
            ApiResponseCode.Success);
    }

    public async Task<ApiResponse> DeleteAsync(int productId)
    {
        var tenantError = await ValidateTenantAsync();
        if (tenantError is not null)
            return tenantError;

        var product = await _productRepository.GetByIdAsync(productId);

        if (product is null)
        {
            return new ApiResponse(
                null,
                "Product not found.",
                ApiResponseCode.NotFound);
        }

        await _productRepository.DeleteAsync(product);

        return new ApiResponse(
            null,
            "Product deleted successfully.",
            ApiResponseCode.NoContent);
    }

    private async Task<ApiResponse?> ValidateTenantAsync()
    {
        var tenantId = _tenantProvider.TenantId;

        if (tenantId is null || tenantId <= 0)
        {
            return new ApiResponse(
                null,
                "Provide a valid X-Tenant-Id header.",
                ApiResponseCode.BadRequest);
        }

        var tenant = await _tenantRepository.GetByIdAsync(tenantId.Value);

        if (tenant is null)
        {
            return new ApiResponse(
                null,
                "Tenant not found.",
                ApiResponseCode.NotFound);
        }

        return null;
    }
}