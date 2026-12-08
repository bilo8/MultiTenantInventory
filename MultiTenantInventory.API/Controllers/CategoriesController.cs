using Microsoft.AspNetCore.Mvc;
using MultiTenantInventory.BLL.Dto;
using MultiTenantInventory.BLL.ResponseResult;
using MultiTenantInventory.BLL.Services;

namespace MultiTenantInventory.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var response = await _categoryService.GetAllAsync();
        return ToActionResult(response);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var response = await _categoryService.GetByIdAsync(id);
        return ToActionResult(response);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CategoryDto dto)
    {
        var response = await _categoryService.CreateAsync(dto);

        if (response.Status == ApiResponseCode.Created &&
            response.Data is CategoryResponseDto createdCategory)
        {
            return CreatedAtAction(
                nameof(GetById),
                new { id = createdCategory.CategoryId },
                response);
        }

        return ToActionResult(response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CategoryDto dto)
    {
        var response = await _categoryService.UpdateAsync(id, dto);
        return ToActionResult(response);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _categoryService.DeleteAsync(id);
        return ToActionResult(response);
    }

    private IActionResult ToActionResult(ApiResponse response)
    {
        if (response.Status == ApiResponseCode.NoContent)
        {
            return NoContent();
        }

        return StatusCode((int)response.Status, response);
    }
}