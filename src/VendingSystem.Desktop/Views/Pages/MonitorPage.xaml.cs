using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using VendingSystem.Desktop.Services;

namespace VendingSystem.Desktop.Views.Pages;

public partial class MonitorPage : Page
{
    private readonly MonitoringService _monitoringService;
    private readonly VendingMachineService _machineService;
    private List<MachineMonitoringData> _allMachines = new();
    private DispatcherTimer? _refreshTimer;

    public MonitorPage()
    {
        InitializeComponent();
        _monitoringService = new MonitoringService();
        _machineService = new VendingMachineService();
        
        Loaded += MonitorPage_Loaded;
        Unloaded += MonitorPage_Unloaded;
    }

    private async void MonitorPage_Loaded(object sender, RoutedEventArgs e)
    {
        await LoadDataAsync();
        
        // Запускаем автообновление каждые 30 секунд
        _refreshTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(30)
        };
        _refreshTimer.Tick += async (s, args) => await LoadDataAsync();
        _refreshTimer.Start();
    }

    private void MonitorPage_Unloaded(object sender, RoutedEventArgs e)
    {
        // Останавливаем таймер при закрытии страницы
        if (_refreshTimer != null)
        {
            _refreshTimer.Stop();
            _refreshTimer = null;
        }
    }

    private async Task LoadDataAsync()
    {
        try
        {
            _allMachines = await _monitoringService.GetAllMachinesMonitoringAsync();
            ApplyFilters();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ApplyFilters()
    {
        var filtered = _allMachines.AsEnumerable();

        // Фильтр по типу подключения
        if (ConnectionTypeComboBox.SelectedItem is System.Windows.Controls.ComboBoxItem connectionItem)
        {
            var connectionFilter = connectionItem.Content?.ToString();
            if (!string.IsNullOrEmpty(connectionFilter) && connectionFilter != "Все")
            {
                filtered = filtered.Where(m => m.ConnectionStatus == connectionFilter);
            }
        }

        var filteredList = filtered.ToList();

        Dispatcher.Invoke(() =>
        {
            MachinesDataGrid.ItemsSource = filteredList;
            
            var totalMachines = filteredList.Count;
            var totalMoney = filteredList.Sum(m => m.Money);
            
            TotalMachinesTextBlock.Text = totalMachines.ToString();
            TotalMoneyTextBlock.Text = $"{totalMoney:N0} ₽";
        });
    }

    private async void ApplyFiltersButton_Click(object sender, RoutedEventArgs e)
    {
        await LoadDataAsync();
    }
}

