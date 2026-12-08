using AutoMapper;
using MultiTenantInventory.BLL.DTOs;
using MultiTenantInventory.DAL.Models;

namespace MultiTenantInventory.BLL.Mapping;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<Product, ProductResponseDto>()
            .ForMember(
                destination => destination.CategoryName,
                options => options.MapFrom(source => source.Category.Name));

        CreateMap<ProductDto, Product>()
            .ForMember(destination => destination.ProductId, options => options.Ignore())
            .ForMember(destination => destination.TenantId, options => options.Ignore())
            .ForMember(destination => destination.Tenant, options => options.Ignore())
            .ForMember(destination => destination.Category, options => options.Ignore());
    }
}