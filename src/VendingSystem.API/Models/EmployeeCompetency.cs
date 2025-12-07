namespace VendingSystem.API.Models;

public class EmployeeCompetency
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string MachineModel { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }

    public User? User { get; set; }
}

