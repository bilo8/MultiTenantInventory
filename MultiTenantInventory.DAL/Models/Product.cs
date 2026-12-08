namespace MultiTenantInventory.DAL.Models;

public class Product
{
    public int ProductId { get; set; }
    public int TenantId { get; set; }
    public int CategoryId { get; set; }

    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int QuantityInStock { get; set; }

    public Tenant Tenant { get; set; } = null!;
    public Category Category { get; set; } = null!;
}