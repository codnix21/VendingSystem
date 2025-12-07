using Microsoft.Extensions.Logging;
using VendingSystem.Mobile.Data;
using VendingSystem.Mobile.Services;
using VendingSystem.Mobile.ViewModels;
using VendingSystem.Mobile.Views;

namespace VendingSystem.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // Register Services
        builder.Services.AddSingleton<IApiService, ApiService>();
        builder.Services.AddSingleton<ILocalStorageService, LocalStorageService>();
        builder.Services.AddSingleton<IAuthService, AuthService>();
        
        // Register Local Database
        builder.Services.AddSingleton<LocalDatabase>(sp =>
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "vending_system.db");
            return new LocalDatabase(dbPath);
        });
        
        // Register Sync Service
        builder.Services.AddSingleton<ISyncService, SyncService>();
        
        // Update ViewModels to use LocalDatabase and SyncService
        builder.Services.AddTransient<ServiceRequestsViewModel>(sp =>
        {
            return new ServiceRequestsViewModel(
                sp.GetRequiredService<IApiService>(),
                sp.GetRequiredService<IAuthService>(),
                sp.GetRequiredService<LocalDatabase>(),
                sp.GetRequiredService<ISyncService>());
        });
        
        builder.Services.AddTransient<InspectionProtocolViewModel>(sp =>
        {
            return new InspectionProtocolViewModel(
                sp.GetRequiredService<IApiService>(),
                sp.GetRequiredService<IAuthService>(),
                sp.GetRequiredService<LocalDatabase>(),
                sp.GetRequiredService<ISyncService>());
        });

        // Register ViewModels
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<ServiceRequestsViewModel>();
        builder.Services.AddTransient<InspectionProtocolViewModel>();

        // Register Views
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<ServiceRequestsPage>();
        builder.Services.AddTransient<InspectionProtocolPage>();

        var app = builder.Build();
        
        // Set service provider for App
        Services = app.Services;
        
        return app;
    }
    
    public static IServiceProvider Services { get; private set; } = null!;
}

