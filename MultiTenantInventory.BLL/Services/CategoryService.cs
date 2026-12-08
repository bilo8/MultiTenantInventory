using AutoMapper;
using MultiTenantInventory.BLL.Dto;
using MultiTenantInventory.BLL.ResponseResult;
using MultiTenantInventory.DAL.Interfaces;
using MultiTenantInventory.DAL.Models;
using MultiTenantInventory.DAL.Repositories;

namespace MultiTenantInventory.BLL.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ITenantRepository _tenantRepository;
    private readonly ITenantProvider _tenantProvider;
    private readonly IMapper _mapper;

    public CategoryService(
        ICategoryRepository categoryRepository,
        ITenantRepository tenantRepository,
        ITenantProvider tenantProvider,
        IMapper mapper)
    {
        _categoryRepository = categoryRepository;
        _tenantRepository = tenantRepository;
        _tenantProvider = tenantProvider;
        _mapper = mapper;
    }

    public async Task<ApiResponse> GetAllAsync()
    {
        var tenantError = await ValidateTenantAsync();

        if (tenantError is not null)
        {
            return tenantError;
        }

        var categories = await _categoryRepository.GetAllAsync();

        if (categories.Count == 0)
        {
            return new ApiResponse(
                null,
                null,
                ApiResponseCode.NoContent);
        }

        var categoryDtos =
            _mapper.Map<List<CategoryResponseDto>>(categories);

        return new ApiResponse(
            categoryDtos,
            "Categories retrieved successfully.",
            ApiResponseCode.Success);
    }

    public async Task<ApiResponse> GetByIdAsync(int id)
    {
        var tenantError = await ValidateTenantAsync();

        if (tenantError is not null)
        {
            return tenantError;
        }

        var category = await _categoryRepository.GetByIdAsync(id);

        if (category is null)
        {
            return new ApiResponse(
                null,
                "Category not found.",
                ApiResponseCode.NotFound);
        }

        var categoryDto = _mapper.Map<CategoryResponseDto>(category);

        return new ApiResponse(
            categoryDto,
            "Category retrieved successfully.",
            ApiResponseCode.Success);
    }

    public async Task<ApiResponse> CreateAsync(CategoryDto dto)
    {
        var tenantError = await ValidateTenantAsync();

        if (tenantError is not null)
        {
            return tenantError;
        }

        var category = _mapper.Map<Category>(dto);
        category.TenantId = _tenantProvider.TenantId!.Value;

        await _categoryRepository.AddAsync(category);

        var categoryDto = _mapper.Map<CategoryResponseDto>(category);

        return new ApiResponse(
            categoryDto,
            "Category created successfully.",
            ApiResponseCode.Created);
    }

    public async Task<ApiResponse> UpdateAsync(int id, CategoryDto dto)
    {
        var tenantError = await ValidateTenantAsync();

        if (tenantError is not null)
        {
            return tenantError;
        }

        var category = await _categoryRepository.GetByIdAsync(id);

        if (category is null)
        {
            return new ApiResponse(
                null,
                "Category not found.",
                ApiResponseCode.NotFound);
        }

        _mapper.Map(dto, category);
        await _categoryRepository.UpdateAsync(category);

        var categoryDto = _mapper.Map<CategoryResponseDto>(category);

        return new ApiResponse(
            categoryDto,
            "Category updated successfully.",
            ApiResponseCode.Success);
    }

    public async Task<ApiResponse> DeleteAsync(int id)
    {
        var tenantError = await ValidateTenantAsync();

        if (tenantError is not null)
        {
            return tenantError;
        }

        var category = await _categoryRepository.GetByIdAsync(id);

        if (category is null)
        {
            return new ApiResponse(
                null,
                "Category not found.",
                ApiResponseCode.NotFound);
        }

        if (await _categoryRepository.HasProductsAsync(id))
        {
            return new ApiResponse(
                null,
                "This category still has products and cannot be deleted.",
                ApiResponseCode.Conflict);
        }

        await _categoryRepository.DeleteAsync(category);

        return new ApiResponse(
            null,
            null,
            ApiResponseCode.NoContent);
    }

    private async Task<ApiResponse?> ValidateTenantAsync()
    {
        var tenantId = _tenantProvider.TenantId;

        if (!tenantId.HasValue || tenantId.Value <= 0)
        {
            return new ApiResponse(
                null,
                "The X-Tenant-Id header is required.",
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