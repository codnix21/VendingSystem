using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VendingSystem.Mobile.Data;
using VendingSystem.Mobile.Models;
using VendingSystem.Mobile.Services;

namespace VendingSystem.Mobile.ViewModels;

public partial class InspectionProtocolViewModel : ObservableObject
{
    private readonly IApiService _apiService;
    private readonly IAuthService _authService;
    private readonly LocalDatabase _localDatabase;
    private readonly ISyncService _syncService;

    [ObservableProperty]
    private ServiceRequest? serviceRequest;

    [ObservableProperty]
    private InspectionProtocol protocol = new();

    [ObservableProperty]
    private List<string> photoPaths = new();

    [ObservableProperty]
    private string? videoPath;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    public InspectionProtocolViewModel(IApiService apiService, IAuthService authService, LocalDatabase localDatabase, ISyncService syncService)
    {
        _apiService = apiService;
        _authService = authService;
        _localDatabase = localDatabase;
        _syncService = syncService;
    }

    public void Initialize(ServiceRequest request)
    {
        ServiceRequest = request;
        if (request != null)
        {
            Protocol.ServiceRequestId = request.Id;
            Protocol.VendingMachineId = request.VendingMachineId;
            Protocol.InspectionDate = DateTime.Now;
            Protocol.PerformedByUserId = _authService.CurrentUser?.Id ?? 0;
            Protocol.InspectionType = "Standard";
        }
    }

    [RelayCommand]
    private async Task TakePhotoAsync()
    {
        try
        {
            if (MediaPicker.Default.IsCaptureSupported)
            {
                var photo = await MediaPicker.Default.CapturePhotoAsync();
                if (photo != null)
                {
                    var newFile = Path.Combine(FileSystem.CacheDirectory, photo.FileName);
                    using (var stream = await photo.OpenReadAsync())
                    using (var newStream = File.OpenWrite(newFile))
                    {
                        await stream.CopyToAsync(newStream);
                    }
                    PhotoPaths.Add(newFile);
                    Protocol.PhotosPaths = PhotoPaths;
                }
            }
            else
            {
                ErrorMessage = "Камера не поддерживается на этом устройстве";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка при съемке фото: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task PickPhotoAsync()
    {
        try
        {
            var photo = await MediaPicker.Default.PickPhotoAsync();
            if (photo != null)
            {
                var newFile = Path.Combine(FileSystem.CacheDirectory, photo.FileName);
                using (var stream = await photo.OpenReadAsync())
                using (var newStream = File.OpenWrite(newFile))
                {
                    await stream.CopyToAsync(newStream);
                }
                PhotoPaths.Add(newFile);
                Protocol.PhotosPaths = PhotoPaths;
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка при выборе фото: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task RecordVideoAsync()
    {
        try
        {
            if (MediaPicker.Default.IsCaptureSupported)
            {
                var video = await MediaPicker.Default.CaptureVideoAsync();
                if (video != null)
                {
                    var newFile = Path.Combine(FileSystem.CacheDirectory, video.FileName);
                    using (var stream = await video.OpenReadAsync())
                    using (var newStream = File.OpenWrite(newFile))
                    {
                        await stream.CopyToAsync(newStream);
                    }
                    VideoPath = newFile;
                    Protocol.VideoPath = VideoPath;
                }
            }
            else
            {
                ErrorMessage = "Видеосъемка не поддерживается на этом устройстве";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка при съемке видео: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task SaveProtocolAsync()
    {
        if (ServiceRequest == null) return;

        if (string.IsNullOrWhiteSpace(Protocol.Notes))
        {
            ErrorMessage = "Заполните заметки";
            return;
        }

        IsLoading = true;
        ErrorMessage = string.Empty;

        try
        {
            Protocol.CreatedDate = DateTime.Now;
            
            // Save to local database first
            await _localDatabase.SaveInspectionProtocolAsync(Protocol);
            
            // Try to sync if online
            if (_syncService.IsOnline)
            {
                var success = await _apiService.SaveInspectionProtocolAsync(Protocol);
                if (!success)
                {
                    ErrorMessage = "Протокол сохранен локально, но не синхронизирован с сервером";
                }
            }
            
            await Application.Current!.MainPage!.DisplayAlert(
                "Успех",
                _syncService.IsOnline ? "Протокол осмотра сохранен" : "Протокол сохранен локально (оффлайн)",
                "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
}

