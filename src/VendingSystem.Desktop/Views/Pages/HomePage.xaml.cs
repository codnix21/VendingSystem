using System.Windows.Controls;
using System.Windows.Threading;
using VendingSystem.Desktop.Services;
using VendingSystem.Desktop.Models;

namespace VendingSystem.Desktop.Views.Pages;

public partial class HomePage : Page
{
    private readonly DashboardService _dashboardService;
    private readonly SalesService _salesService;
    private readonly NewsService _newsService;

    public HomePage()
    {
        InitializeComponent();
        _dashboardService = new DashboardService();
        _salesService = new SalesService();
        _newsService = new NewsService();
        
        Loaded += HomePage_Loaded;
        AmountRadioButton.Checked += (s, e) => RefreshChart();
        QuantityRadioButton.Checked += (s, e) => RefreshChart();
    }

    private async void RefreshChart()
    {
        try
        {
            var salesStats = await _salesService.GetStatisticsAsync(10);
            Dispatcher.Invoke(() => UpdateSalesChart(salesStats));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error refreshing chart: {ex.Message}");
        }
    }

    private async void HomePage_Loaded(object sender, System.Windows.RoutedEventArgs e)
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        try
        {
            // Загрузка данных дашборда
            var dashboardData = await _dashboardService.GetDashboardDataAsync();
            
            Dispatcher.Invoke(() =>
            {
                EfficiencyTextBlock.Text = $"{dashboardData.Efficiency:F0}%";
                WorkingCountTextBlock.Text = dashboardData.WorkingCount.ToString();
                BrokenCountTextBlock.Text = dashboardData.BrokenCount.ToString();
                InServiceCountTextBlock.Text = dashboardData.InServiceCount.ToString();
                SalesTextBlock.Text = $"{dashboardData.TotalSales:N0} ₽";
                CollectionTextBlock.Text = $"{dashboardData.TotalCollection:N0} ₽";
                MaintenanceTextBlock.Text = dashboardData.MaintenanceCount.ToString();
            });

            // Загрузка статистики продаж
            var salesStats = await _salesService.GetStatisticsAsync(10);
            
            Dispatcher.Invoke(() =>
            {
                UpdateSalesChart(salesStats);
            });

            // Загрузка новостей
            var news = await _newsService.GetAllAsync();
            
            Dispatcher.Invoke(() =>
            {
                NewsItemsControl.ItemsSource = news.Take(5); // Показываем последние 5 новостей
            });
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", 
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
    }

    private void UpdateSalesChart(List<SalesStatistics> stats)
    {
        if (SalesChartTextBlock == null) return;
        
        if (stats == null || !stats.Any())
        {
            SalesChartTextBlock.Text = "Нет данных за выбранный период";
            SalesChartTextBlock.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Black);
            return;
        }

        var maxAmount = stats.Max(s => s.TotalAmount);
        var maxQuantity = stats.Max(s => s.TotalQuantity);
        
        var chartText = new System.Text.StringBuilder();
        chartText.AppendLine(AmountRadioButton.IsChecked == true ? "По сумме (₽):" : "По количеству:");
        chartText.AppendLine();
        
        foreach (var stat in stats.OrderBy(s => s.Date))
        {
            var date = stat.Date.ToString("dd.MM");
            var value = AmountRadioButton.IsChecked == true ? stat.TotalAmount : stat.TotalQuantity;
            var max = AmountRadioButton.IsChecked == true ? maxAmount : maxQuantity;
            var barLength = max > 0 ? (int)((value / max) * 30) : 0;
            // Используем более светлый символ для графика (прямоугольник вместо полного блока)
            var bar = new string('▬', Math.Max(1, barLength));
            
            chartText.AppendLine($"{date}: {bar} {value:N0}");
        }
        
        SalesChartTextBlock.Text = chartText.ToString();
        
        // Явно устанавливаем цвет текста - серый для лучшей читаемости (не черный)
        SalesChartTextBlock.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(66, 66, 66));
        
        // Убеждаемся, что фон светло-серый
        SalesChartTextBlock.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(250, 250, 250));
    }
}

