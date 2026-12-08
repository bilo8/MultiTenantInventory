namespace MultiTenantInventory.DAL.Models;

public class Tenant
{
    public int TenantId { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<Category> Categories { get; set; } = new List<Category>();
    public ICollection<Product> Products { get; set; } = new List<Product>();
}