using OfficeOpenXml;
using System.Globalization;
using VendingSystem.API.Models;
using VendingSystem.Web.Services;

namespace VendingSystem.Web.Services;

public class FileUploadService : IFileUploadService
{
    private readonly IVendingMachineService _vendingMachineService;
    private readonly IApiService _apiService;

    public FileUploadService(IVendingMachineService vendingMachineService, IApiService apiService)
    {
        _vendingMachineService = vendingMachineService;
        _apiService = apiService;
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    }

    public async Task<(bool Success, string Message, List<VendingMachineImportResult>? Results)> ProcessExcelFileAsync(IFormFile file)
    {
        var results = new List<VendingMachineImportResult>();
        
        try
        {
            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            stream.Position = 0;
            
            using var package = new ExcelPackage(stream);
            var worksheet = package.Workbook.Worksheets[0];
            
            int rowCount = worksheet.Dimension?.Rows ?? 0;
            int colCount = worksheet.Dimension?.Columns ?? 0;
            
            if (rowCount < 2) // Заголовок + минимум одна строка данных
            {
                return (false, "Файл не содержит данных", null);
            }
            
            // Пропускаем заголовок (первая строка)
            for (int row = 2; row <= rowCount; row++)
            {
                var result = new VendingMachineImportResult { RowNumber = row };
                
                try
                {
                    var machine = new VendingMachine
                    {
                        Name = worksheet.Cells[row, 1].Text?.Trim() ?? "",
                        SerialNumber = worksheet.Cells[row, 2].Text?.Trim() ?? "",
                        InventoryNumber = worksheet.Cells[row, 3].Text?.Trim(),
                        Model = worksheet.Cells[row, 4].Text?.Trim(),
                        Manufacturer = worksheet.Cells[row, 5].Text?.Trim(),
                        Location = worksheet.Cells[row, 6].Text?.Trim(),
                        MachineType = worksheet.Cells[row, 7].Text?.Trim() ?? "Both",
                        Status = worksheet.Cells[row, 8].Text?.Trim() ?? "Working",
                        CountryId = int.TryParse(worksheet.Cells[row, 9].Text, out var countryId) ? countryId : 1,
                        CompanyId = int.TryParse(worksheet.Cells[row, 10].Text, out var companyId) ? companyId : 1,
                        ManufactureDate = DateTime.TryParse(worksheet.Cells[row, 11].Text, out var mDate) ? mDate : DateTime.Now,
                        CommissionDate = DateTime.TryParse(worksheet.Cells[row, 12].Text, out var cDate) ? cDate : DateTime.Now,
                        ResourceHours = int.TryParse(worksheet.Cells[row, 13].Text, out var rh) ? rh : 0
                    };
                    
                    result.SerialNumber = machine.SerialNumber;
                    result.Name = machine.Name;
                    
                    // Валидация
                    if (string.IsNullOrEmpty(machine.SerialNumber))
                    {
                        result.Success = false;
                        result.ErrorMessage = "Серийный номер обязателен";
                        results.Add(result);
                        continue;
                    }
                    
                    // Проверяем, существует ли уже автомат с таким серийным номером
                    var existing = await _vendingMachineService.GetAllAsync();
                    if (existing.Any(m => m.SerialNumber == machine.SerialNumber))
                    {
                        result.Success = false;
                        result.ErrorMessage = "Автомат с таким серийным номером уже существует";
                        results.Add(result);
                        continue;
                    }
                    
                    var token = _apiService.GetToken(null);
                    var success = await _vendingMachineService.CreateAsync(machine, token);
                    
                    if (success)
                    {
                        result.Success = true;
                        // Получаем созданный автомат для получения ID
                        var created = await _vendingMachineService.GetAllAsync(token);
                        var createdMachine = created.FirstOrDefault(m => m.SerialNumber == machine.SerialNumber);
                        result.VendingMachineId = createdMachine?.Id;
                    }
                    else
                    {
                        result.Success = false;
                        result.ErrorMessage = "Ошибка при создании автомата";
                    }
                }
                catch (Exception ex)
                {
                    result.Success = false;
                    result.ErrorMessage = ex.Message;
                }
                
                results.Add(result);
            }
            
            var successCount = results.Count(r => r.Success);
            var message = $"Обработано строк: {results.Count}, Успешно: {successCount}, Ошибок: {results.Count - successCount}";
            
            return (successCount > 0, message, results);
        }
        catch (Exception ex)
        {
            return (false, $"Ошибка при обработке файла: {ex.Message}", null);
        }
    }

    public async Task<(bool Success, string Message, List<VendingMachineImportResult>? Results)> ProcessCsvFileAsync(IFormFile file)
    {
        var results = new List<VendingMachineImportResult>();
        
        try
        {
            using var reader = new StreamReader(file.OpenReadStream());
            using var csv = new CsvHelper.CsvReader(reader, CultureInfo.InvariantCulture);
            
            // Пропускаем заголовок
            await csv.ReadAsync();
            csv.ReadHeader();
            
            int rowNumber = 1;
            while (await csv.ReadAsync())
            {
                rowNumber++;
                var result = new VendingMachineImportResult { RowNumber = rowNumber };
                
                try
                {
                    var machine = new VendingMachine
                    {
                        Name = csv.GetField<string>(0) ?? "",
                        SerialNumber = csv.GetField<string>(1) ?? "",
                        InventoryNumber = csv.GetField<string>(2),
                        Model = csv.GetField<string>(3),
                        Manufacturer = csv.GetField<string>(4),
                        Location = csv.GetField<string>(5),
                        MachineType = csv.GetField<string>(6) ?? "Both",
                        Status = csv.GetField<string>(7) ?? "Working",
                        CountryId = csv.TryGetField<int>(8, out var countryId) ? countryId : 1,
                        CompanyId = csv.TryGetField<int>(9, out var companyId) ? companyId : 1,
                        ManufactureDate = csv.TryGetField<DateTime>(10, out var mDate) ? mDate : DateTime.Now,
                        CommissionDate = csv.TryGetField<DateTime>(11, out var cDate) ? cDate : DateTime.Now,
                        ResourceHours = csv.TryGetField<int>(12, out var rh) ? rh : 0
                    };
                    
                    result.SerialNumber = machine.SerialNumber;
                    result.Name = machine.Name;
                    
                    // Валидация
                    if (string.IsNullOrEmpty(machine.SerialNumber))
                    {
                        result.Success = false;
                        result.ErrorMessage = "Серийный номер обязателен";
                        results.Add(result);
                        continue;
                    }
                    
                    // Проверяем, существует ли уже автомат с таким серийным номером
                    var existing = await _vendingMachineService.GetAllAsync();
                    if (existing.Any(m => m.SerialNumber == machine.SerialNumber))
                    {
                        result.Success = false;
                        result.ErrorMessage = "Автомат с таким серийным номером уже существует";
                        results.Add(result);
                        continue;
                    }
                    
                    var token = _apiService.GetToken(null);
                    var success = await _vendingMachineService.CreateAsync(machine, token);
                    
                    if (success)
                    {
                        result.Success = true;
                        var created = await _vendingMachineService.GetAllAsync(token);
                        var createdMachine = created.FirstOrDefault(m => m.SerialNumber == machine.SerialNumber);
                        result.VendingMachineId = createdMachine?.Id;
                    }
                    else
                    {
                        result.Success = false;
                        result.ErrorMessage = "Ошибка при создании автомата";
                    }
                }
                catch (Exception ex)
                {
                    result.Success = false;
                    result.ErrorMessage = ex.Message;
                }
                
                results.Add(result);
            }
            
            var successCount = results.Count(r => r.Success);
            var message = $"Обработано строк: {results.Count}, Успешно: {successCount}, Ошибок: {results.Count - successCount}";
            
            return (successCount > 0, message, results);
        }
        catch (Exception ex)
        {
            return (false, $"Ошибка при обработке файла: {ex.Message}", null);
        }
    }
}

