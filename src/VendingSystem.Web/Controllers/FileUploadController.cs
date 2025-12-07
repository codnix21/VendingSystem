using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VendingSystem.Web.Services;

namespace VendingSystem.Web.Controllers;

[Authorize]
public class FileUploadController : Controller
{
    private readonly IFileUploadService _fileUploadService;

    public FileUploadController(IFileUploadService fileUploadService)
    {
        _fileUploadService = fileUploadService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Upload(IFormFile file, string fileType)
    {
        if (file == null || file.Length == 0)
        {
            ViewBag.Error = "Файл не выбран или пуст";
            return View("Index");
        }

        var allowedExtensions = new[] { ".xlsx", ".xls", ".csv" };
        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
        
        if (!allowedExtensions.Contains(fileExtension))
        {
            ViewBag.Error = "Неподдерживаемый формат файла. Разрешены: .xlsx, .xls, .csv";
            return View("Index");
        }

        (bool Success, string Message, List<VendingMachineImportResult>? Results) result;

        if (fileExtension == ".csv")
        {
            result = await _fileUploadService.ProcessCsvFileAsync(file);
        }
        else
        {
            result = await _fileUploadService.ProcessExcelFileAsync(file);
        }

        if (result.Success)
        {
            ViewBag.Success = result.Message;
            ViewBag.Results = result.Results;
        }
        else
        {
            ViewBag.Error = result.Message;
        }

        return View("Index", result.Results);
    }
}

