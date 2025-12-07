using VendingSystem.Mobile.Models;
using VendingSystem.Mobile.ViewModels;

namespace VendingSystem.Mobile.Views;

public partial class InspectionProtocolPage : ContentPage
{
    public InspectionProtocolPage(InspectionProtocolViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        
        // Parameters are passed via Query string or BindingContext in MAUI
        // The ViewModel should be initialized with the ServiceRequest in the navigation
    }
}

