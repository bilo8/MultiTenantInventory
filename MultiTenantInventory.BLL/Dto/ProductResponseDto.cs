namespace MultiTenantInventory.BLL.DTOs;

public class ProductResponseDto
{
    public int ProductId { get; set; }
    public int TenantId { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int QuantityInStock { get; set; }
}