namespace VendingSystem.Desktop.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int MinStockLevel { get; set; }
    public decimal AverageDailySales { get; set; }
    public DateTime CreatedDate { get; set; }
}

