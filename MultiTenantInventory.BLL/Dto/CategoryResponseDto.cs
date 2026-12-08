namespace MultiTenantInventory.BLL.Dto;

public class CategoryResponseDto
{
    public int CategoryId { get; set; }
    public int TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
}