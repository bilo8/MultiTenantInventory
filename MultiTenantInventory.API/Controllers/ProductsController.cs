using Microsoft.AspNetCore.Mvc;
using MultiTenantInventory.BLL.DTOs;
using MultiTenantInventory.BLL.Interfaces;
using MultiTenantInventory.BLL.ResponseResult;

namespace MultiTenantInventory.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return ToActionResult(await _productService.GetAllAsync());
    }

    [HttpGet("{productId:int}")]
    public async Task<IActionResult> GetById(int productId)
    {
        return ToActionResult(await _productService.GetByIdAsync(productId));
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProductDto dto)
    {
        return ToActionResult(await _productService.CreateAsync(dto));
    }

    [HttpPut("{productId:int}")]
    public async Task<IActionResult> Update(int productId, ProductDto dto)
    {
        return ToActionResult(await _productService.UpdateAsync(productId, dto));
    }

    [HttpDelete("{productId:int}")]
    public async Task<IActionResult> Delete(int productId)
    {
        return ToActionResult(await _productService.DeleteAsync(productId));
    }

    private IActionResult ToActionResult(ApiResponse response)
    {
        if (response.Status == ApiResponseCode.NoContent)
            return NoContent();

        return StatusCode((int)response.Status, response);
    }
}