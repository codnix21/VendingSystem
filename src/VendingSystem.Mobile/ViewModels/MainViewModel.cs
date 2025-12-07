using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VendingSystem.Mobile.Services;

namespace VendingSystem.Mobile.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IAuthService _authService;

    [ObservableProperty]
    private string userName = string.Empty;

    [ObservableProperty]
    private string userRole = string.Empty;

    public MainViewModel(IAuthService authService)
    {
        _authService = authService;
        LoadUserInfo();
    }

    private void LoadUserInfo()
    {
        if (_authService.CurrentUser != null)
        {
            UserName = _authService.CurrentUser.FullName;
            UserRole = _authService.CurrentUser.Role;
        }
    }

    [RelayCommand]
    private async Task NavigateToServiceRequestsAsync()
    {
        await Shell.Current.GoToAsync(nameof(Views.ServiceRequestsPage));
    }

    [RelayCommand]
    private void Logout()
    {
        _authService.Logout();
        Shell.Current.GoToAsync($"//{nameof(Views.LoginPage)}");
    }
}

