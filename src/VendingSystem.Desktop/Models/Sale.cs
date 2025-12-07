namespace VendingSystem.Desktop.Models;

public class Sale
{
    public int Id { get; set; }
    public int VendingMachineId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public DateTime SaleDateTime { get; set; }
    public DateTime CreatedDate { get; set; }
    
    public string PaymentMethodDisplay => PaymentMethod switch
    {
        "Cash" => "Наличные",
        "Card" => "Карта",
        "Mobile" => "Мобильный",
        _ => PaymentMethod
    };
}

public class SaleReportItem
{
    public int Id { get; set; }
    public int VendingMachineId { get; set; }
    public string VendingMachineName { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string PaymentMethodDisplay => PaymentMethod switch
    {
        "Cash" => "Наличные",
        "Card" => "Карта",
        "Mobile" => "Мобильный",
        _ => PaymentMethod
    };
    public DateTime SaleDateTime { get; set; }
    public DateTime CreatedDate { get; set; }
}

public class SalesStatistics
{
    public DateTime Date { get; set; }
    public decimal TotalAmount { get; set; }
    public int TotalQuantity { get; set; }
}

