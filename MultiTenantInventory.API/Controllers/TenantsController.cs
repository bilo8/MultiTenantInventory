using Microsoft.AspNetCore.Mvc;
using MultiTenantInventory.BLL.Dto;
using MultiTenantInventory.BLL.ResponseResult;
using MultiTenantInventory.BLL.Services;

namespace MultiTenantInventory.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TenantsController : ControllerBase
{
    private readonly ITenantService _tenantService;

    public TenantsController(ITenantService tenantService)
    {
        _tenantService = tenantService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var response = await _tenantService.GetAllAsync();
        return ToActionResult(response);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var response = await _tenantService.GetByIdAsync(id);
        return ToActionResult(response);
    }

    [HttpPost]
    public async Task<IActionResult> Create(TenantDto dto)
    {
        var response = await _tenantService.CreateAsync(dto);

        if (response.Status == ApiResponseCode.Created &&
            response.Data is TenantResponseDto createdTenant)
        {
            return CreatedAtAction(
                nameof(GetById),
                new { id = createdTenant.TenantId },
                response);
        }

        return ToActionResult(response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, TenantDto dto)
    {
        var response = await _tenantService.UpdateAsync(id, dto);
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