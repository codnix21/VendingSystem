using VendingSystem.Mobile.ViewModels;

namespace VendingSystem.Mobile.Views;

public partial class ServiceRequestsPage : ContentPage
{
    public ServiceRequestsPage(ServiceRequestsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ServiceRequestsViewModel vm)
        {
            await vm.LoadServiceRequestsCommand.ExecuteAsync(null);
        }
    }
}

