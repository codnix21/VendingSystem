using Microsoft.Extensions.DependencyInjection;
using VendingSystem.Mobile.Services;
using VendingSystem.Mobile.Views;

namespace VendingSystem.Mobile;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        
        var serviceProvider = MauiProgram.Services;
        if (serviceProvider == null)
        {
            MainPage = new ContentPage { Content = new Label { Text = "Ошибка инициализации" } };
            return;
        }

        var authService = serviceProvider.GetService<IAuthService>();
        if (authService?.IsAuthenticated == true)
        {
            MainPage = new AppShell();
        }
        else
        {
            MainPage = new NavigationPage(serviceProvider.GetRequiredService<LoginPage>());
        }
    }
}

