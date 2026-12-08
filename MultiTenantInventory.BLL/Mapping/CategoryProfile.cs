using AutoMapper;
using MultiTenantInventory.BLL.Dto;
using MultiTenantInventory.DAL.Models;

namespace MultiTenantInventory.BLL.Mapping;

public class CategoryProfile : Profile
{
    public CategoryProfile()
    {
        CreateMap<Category, CategoryResponseDto>();

        CreateMap<CategoryDto, Category>()
            .ForMember(category => category.CategoryId,
                option => option.Ignore())
            .ForMember(category => category.TenantId,
                option => option.Ignore());
    }
}