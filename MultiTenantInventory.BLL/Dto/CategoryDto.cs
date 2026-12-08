using System.ComponentModel.DataAnnotations;

namespace MultiTenantInventory.BLL.Dto;

public class CategoryDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}