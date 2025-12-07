namespace VendingSystem.API.Models;

public class MachineProduct
{
    public int Id { get; set; }
    public int VendingMachineId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public int? SlotNumber { get; set; }
    public DateTime? LastRestockedDate { get; set; }

    public VendingMachine? VendingMachine { get; set; }
    public Product? Product { get; set; }
}

