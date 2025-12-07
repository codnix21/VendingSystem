using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VendingSystem.Mobile.Data;
using VendingSystem.Mobile.Models;
using VendingSystem.Mobile.Services;
using VendingSystem.Mobile.Views;

namespace VendingSystem.Mobile.ViewModels;

public partial class ServiceRequestsViewModel : ObservableObject
{
    private readonly IApiService _apiService;
    private readonly IAuthService _authService;
    private readonly LocalDatabase _localDatabase;
    private readonly ISyncService _syncService;

    [ObservableProperty]
    private List<ServiceRequest> serviceRequests = new();

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private ServiceRequest? selectedRequest;

    public ServiceRequestsViewModel(IApiService apiService, IAuthService authService, LocalDatabase localDatabase, ISyncService syncService)
    {
        _apiService = apiService;
        _authService = authService;
        _localDatabase = localDatabase;
        _syncService = syncService;
    }

    [RelayCommand]
    private async Task LoadServiceRequestsAsync()
    {
        if (_authService.CurrentUser == null) return;

        IsLoading = true;
        ErrorMessage = string.Empty;

        try
        {
            // Try to sync if online
            if (_syncService.IsOnline)
            {
                await _syncService.SyncServiceRequestsAsync();
            }
            
            // Load from local database
            ServiceRequests = await _localDatabase.GetServiceRequestsAsync();
            
            // Filter by current user
            ServiceRequests = ServiceRequests
                .Where(r => r.AssignedToUserId == _authService.CurrentUser.Id)
                .ToList();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка загрузки: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task AcceptRequestAsync(ServiceRequest request)
    {
        if (request == null) return;

        IsLoading = true;
        try
        {
            var success = await _apiService.AcceptServiceRequestAsync(request.Id);
            if (success)
            {
                await LoadServiceRequestsAsync();
            }
            else
            {
                ErrorMessage = "Не удалось принять наряд";
            }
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

    [RelayCommand]
    private async Task RejectRequestAsync(ServiceRequest request)
    {
        if (request == null) return;

        var reason = await Application.Current!.MainPage!.DisplayPromptAsync(
            "Отклонение наряда",
            "Укажите причину отклонения:",
            "Отклонить",
            "Отмена",
            "Причина...");

        if (string.IsNullOrWhiteSpace(reason)) return;

        IsLoading = true;
        try
        {
            var success = await _apiService.RejectServiceRequestAsync(request.Id, reason);
            if (success)
            {
                await LoadServiceRequestsAsync();
            }
            else
            {
                ErrorMessage = "Не удалось отклонить наряд";
            }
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

    [RelayCommand]
    private async Task OpenInspectionProtocolAsync(ServiceRequest request)
    {
        if (request == null) return;

        SelectedRequest = request;
        var navigationParameter = new Dictionary<string, object>
        {
            { "ServiceRequest", request }
        };
        await Shell.Current.GoToAsync(nameof(InspectionProtocolPage), navigationParameter);
    }
}

