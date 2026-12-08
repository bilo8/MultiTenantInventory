using System.ComponentModel.DataAnnotations;

namespace MultiTenantInventory.BLL.Dto;

public class TenantDto
{
    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;
}