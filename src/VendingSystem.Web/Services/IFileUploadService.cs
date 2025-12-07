namespace VendingSystem.Web.Services;

public interface IFileUploadService
{
    Task<(bool Success, string Message, List<VendingMachineImportResult>? Results)> ProcessExcelFileAsync(IFormFile file);
    Task<(bool Success, string Message, List<VendingMachineImportResult>? Results)> ProcessCsvFileAsync(IFormFile file);
}

public class VendingMachineImportResult
{
    public int RowNumber { get; set; }
    public string? SerialNumber { get; set; }
    public string? Name { get; set; }
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public int? VendingMachineId { get; set; }
}

