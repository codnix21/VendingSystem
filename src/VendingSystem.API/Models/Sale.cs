namespace VendingSystem.API.Models;

public class Sale
{
    public int Id { get; set; }
    public int VendingMachineId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty; // Cash, Card, QR
    public DateTime SaleDateTime { get; set; }
    public DateTime CreatedDate { get; set; }

    public VendingMachine? VendingMachine { get; set; }
    public Product? Product { get; set; }
}

