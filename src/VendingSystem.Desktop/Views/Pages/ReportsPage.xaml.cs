using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using VendingSystem.Desktop.Models;
using VendingSystem.Desktop.Services;
using System.Linq;

namespace VendingSystem.Desktop.Views.Pages;

public partial class ReportsPage : Page
{
    private readonly SalesService _salesService = new SalesService();
    private readonly VendingMachineService _machineService = new VendingMachineService();
    private readonly ProductService _productService = new ProductService();

    public ReportsPage()
    {
        try
        {
            InitializeComponent();
            
            Loaded += ReportsPage_Loaded;
            
            // Устанавливаем даты по умолчанию после инициализации
            if (StartDatePicker != null)
            {
                StartDatePicker.SelectedDate = DateTime.Now.AddDays(-30);
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("WARNING: StartDatePicker is null after InitializeComponent");
            }
            
            if (EndDatePicker != null)
            {
                EndDatePicker.SelectedDate = DateTime.Now;
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("WARNING: EndDatePicker is null after InitializeComponent");
            }
            
            if (ReportDataGrid == null)
            {
                System.Diagnostics.Debug.WriteLine("WARNING: ReportDataGrid is null after InitializeComponent");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"CRITICAL ERROR initializing ReportsPage: {ex.Message}\n{ex.StackTrace}");
            MessageBox.Show($"Критическая ошибка инициализации страницы: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void ReportsPage_Loaded(object sender, RoutedEventArgs e)
    {
        await LoadSalesReport();
    }

    private async void GenerateReportButton_Click(object sender, RoutedEventArgs e)
    {
        if (SalesReportRadioButton.IsChecked == true)
        {
            await LoadSalesReport();
        }
        else if (MachinesReportRadioButton.IsChecked == true)
        {
            await LoadMachinesReport();
        }
        else if (MaintenanceReportRadioButton.IsChecked == true)
        {
            await LoadMaintenanceReport();
        }
    }

    private void ReportTypeRadioButton_Checked(object sender, RoutedEventArgs e)
    {
        GenerateReportButton_Click(sender, e);
    }

    private async Task LoadSalesReport()
    {
        try
        {
            // Дополнительная проверка на всякий случай
            if (_salesService == null)
            {
                System.Diagnostics.Debug.WriteLine("CRITICAL ERROR: _salesService is NULL despite initialization!");
                if (Dispatcher != null)
                {
                    Dispatcher.Invoke(() =>
                    {
                        MessageBox.Show("Критическая ошибка: Сервис продаж не инициализирован. Перезапустите приложение.", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    });
                }
                return;
            }
            
            try
            {
                var startDate = StartDatePicker?.SelectedDate ?? DateTime.Now.AddDays(-30);
                var endDate = EndDatePicker?.SelectedDate ?? DateTime.Now;

                System.Diagnostics.Debug.WriteLine($"LoadSalesReport: Calling GetSalesAsync with dates: {startDate} to {endDate}");

                List<Sale> sales;
                try
                {
                    sales = await _salesService.GetSalesAsync(startDate, endDate);
                    System.Diagnostics.Debug.WriteLine($"LoadSalesReport: GetSalesAsync returned {sales?.Count ?? 0} items");
                }
                catch (NullReferenceException nullEx)
                {
                    System.Diagnostics.Debug.WriteLine($"NULL REFERENCE in GetSalesAsync: {nullEx.Message}\n{nullEx.StackTrace}");
                    throw new InvalidOperationException("Ошибка при обращении к API. Проверьте подключение к серверу.", nullEx);
                }
                catch (Exception apiEx)
                {
                    System.Diagnostics.Debug.WriteLine($"API Error in GetSalesAsync: {apiEx.Message}\n{apiEx.StackTrace}");
                    throw;
                }

                if (sales == null)
                {
                    System.Diagnostics.Debug.WriteLine("WARNING: GetSalesAsync returned NULL, using empty list");
                    sales = new List<Sale>();
                }

                // Загружаем машины и товары для получения названий
                var machines = await _machineService.GetAllAsync();
                var products = await _productService.GetAllAsync();
                
                var machinesDict = machines?.ToDictionary(m => m.Id, m => m.Name) ?? new Dictionary<int, string>();
                var productsDict = products?.ToDictionary(p => p.Id, p => p.Name) ?? new Dictionary<int, string>();

                // Преобразуем продажи в отчетные элементы с названиями
                var reportItems = sales.Select(sale => new SaleReportItem
                {
                    Id = sale.Id,
                    VendingMachineId = sale.VendingMachineId,
                    VendingMachineName = machinesDict.GetValueOrDefault(sale.VendingMachineId, $"ТА #{sale.VendingMachineId}"),
                    ProductId = sale.ProductId,
                    ProductName = productsDict.GetValueOrDefault(sale.ProductId, $"Товар #{sale.ProductId}"),
                    Quantity = sale.Quantity,
                    UnitPrice = sale.UnitPrice,
                    TotalAmount = sale.TotalAmount,
                    PaymentMethod = sale.PaymentMethod,
                    SaleDateTime = sale.SaleDateTime,
                    CreatedDate = sale.CreatedDate
                }).ToList();

                if (Dispatcher == null)
                {
                    System.Diagnostics.Debug.WriteLine("ERROR: Dispatcher is NULL!");
                    return;
                }

                if (ReportDataGrid == null)
                {
                    System.Diagnostics.Debug.WriteLine("ERROR: ReportDataGrid is NULL!");
                    return;
                }

                Dispatcher.Invoke(() =>
                {
                    try
                    {
                        if (ReportDataGrid == null)
                        {
                            System.Diagnostics.Debug.WriteLine("ERROR: ReportDataGrid is NULL in Dispatcher.Invoke!");
                            return;
                        }

                        // Устанавливаем колонки для отчета по продажам
                        ReportDataGrid.Columns.Clear();
                        ReportDataGrid.Columns.Add(new System.Windows.Controls.DataGridTextColumn 
                        { 
                            Header = "Дата и время", 
                            Binding = new System.Windows.Data.Binding("SaleDateTime") { StringFormat = "{0:dd.MM.yyyy HH:mm}" },
                            Width = 150
                        });
                        ReportDataGrid.Columns.Add(new System.Windows.Controls.DataGridTextColumn 
                        { 
                            Header = "Торговый автомат", 
                            Binding = new System.Windows.Data.Binding("VendingMachineName"),
                            Width = 200
                        });
                        ReportDataGrid.Columns.Add(new System.Windows.Controls.DataGridTextColumn 
                        { 
                            Header = "Товар", 
                            Binding = new System.Windows.Data.Binding("ProductName"),
                            Width = 200
                        });
                        ReportDataGrid.Columns.Add(new System.Windows.Controls.DataGridTextColumn 
                        { 
                            Header = "Количество", 
                            Binding = new System.Windows.Data.Binding("Quantity"),
                            Width = 100
                        });
                        ReportDataGrid.Columns.Add(new System.Windows.Controls.DataGridTextColumn 
                        { 
                            Header = "Цена за единицу", 
                            Binding = new System.Windows.Data.Binding("UnitPrice") { StringFormat = "{0:N2} ₽" },
                            Width = 130
                        });
                        ReportDataGrid.Columns.Add(new System.Windows.Controls.DataGridTextColumn 
                        { 
                            Header = "Сумма", 
                            Binding = new System.Windows.Data.Binding("TotalAmount") { StringFormat = "{0:N2} ₽" },
                            Width = 120
                        });
                        ReportDataGrid.Columns.Add(new System.Windows.Controls.DataGridTextColumn 
                        { 
                            Header = "Способ оплаты", 
                            Binding = new System.Windows.Data.Binding("PaymentMethodDisplay"),
                            Width = 130
                        });

                        ReportDataGrid.ItemsSource = reportItems;
                        System.Diagnostics.Debug.WriteLine($"LoadSalesReport: Successfully set ItemsSource with {reportItems.Count} items");
                    }
                    catch (Exception uiEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"UI Error in Dispatcher.Invoke: {uiEx.Message}\n{uiEx.StackTrace}");
                        MessageBox.Show($"Ошибка отображения данных: {uiEx.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                });
            }
            catch (Exception innerEx)
            {
                System.Diagnostics.Debug.WriteLine($"Inner try error: {innerEx.Message}");
                throw;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"LoadSalesReport Error: {ex.Message}\n{ex.StackTrace}");
            if (Dispatcher != null)
            {
                Dispatcher.Invoke(() =>
                {
                    MessageBox.Show($"Ошибка загрузки отчета: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                });
            }
        }
    }

    private async Task LoadMachinesReport()
    {
        try
        {
            var machines = await _machineService.GetAllAsync();
            
            if (Dispatcher != null && ReportDataGrid != null)
            {
                Dispatcher.Invoke(() =>
                {
                    if (ReportDataGrid != null)
                    {
                        // Устанавливаем колонки для отчета по торговым автоматам
                        ReportDataGrid.Columns.Clear();
                        ReportDataGrid.Columns.Add(new System.Windows.Controls.DataGridTextColumn 
                        { 
                            Header = "Название", 
                            Binding = new System.Windows.Data.Binding("Name"),
                            Width = 200
                        });
                        ReportDataGrid.Columns.Add(new System.Windows.Controls.DataGridTextColumn 
                        { 
                            Header = "Модель", 
                            Binding = new System.Windows.Data.Binding("Model"),
                            Width = 150
                        });
                        ReportDataGrid.Columns.Add(new System.Windows.Controls.DataGridTextColumn 
                        { 
                            Header = "Компания", 
                            Binding = new System.Windows.Data.Binding("CompanyName"),
                            Width = 150
                        });
                        ReportDataGrid.Columns.Add(new System.Windows.Controls.DataGridTextColumn 
                        { 
                            Header = "Адрес", 
                            Binding = new System.Windows.Data.Binding("Location"),
                            Width = 200
                        });
                        ReportDataGrid.Columns.Add(new System.Windows.Controls.DataGridTextColumn 
                        { 
                            Header = "Статус", 
                            Binding = new System.Windows.Data.Binding("StatusDisplay"),
                            Width = 120
                        });
                        ReportDataGrid.Columns.Add(new System.Windows.Controls.DataGridTextColumn 
                        { 
                            Header = "Выручка", 
                            Binding = new System.Windows.Data.Binding("TotalRevenue") { StringFormat = "{0:N2} ₽" },
                            Width = 120
                        });
                        
                        ReportDataGrid.ItemsSource = machines ?? new List<VendingMachine>();
                    }
                });
            }
        }
        catch (Exception ex)
        {
            if (Dispatcher != null)
            {
                Dispatcher.Invoke(() =>
                {
                    MessageBox.Show($"Ошибка загрузки отчета: {ex.Message}", "Ошибка", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                });
            }
        }
    }

    private async Task LoadMaintenanceReport()
    {
        try
        {
            var machines = await _machineService.GetAllAsync();
            var maintenanceMachines = machines?.Where(m => 
                m.NextServiceDate.HasValue && 
                m.NextServiceDate.Value <= DateTime.Now.AddDays(30))
                .ToList() ?? new List<VendingMachine>();
            
            if (Dispatcher != null && ReportDataGrid != null)
            {
                Dispatcher.Invoke(() =>
                {
                    if (ReportDataGrid != null)
                    {
                        // Устанавливаем колонки для отчета по обслуживанию
                        ReportDataGrid.Columns.Clear();
                        ReportDataGrid.Columns.Add(new System.Windows.Controls.DataGridTextColumn 
                        { 
                            Header = "Название", 
                            Binding = new System.Windows.Data.Binding("Name"),
                            Width = 200
                        });
                        ReportDataGrid.Columns.Add(new System.Windows.Controls.DataGridTextColumn 
                        { 
                            Header = "Модель", 
                            Binding = new System.Windows.Data.Binding("Model"),
                            Width = 150
                        });
                        ReportDataGrid.Columns.Add(new System.Windows.Controls.DataGridTextColumn 
                        { 
                            Header = "Компания", 
                            Binding = new System.Windows.Data.Binding("CompanyName"),
                            Width = 150
                        });
                        ReportDataGrid.Columns.Add(new System.Windows.Controls.DataGridTextColumn 
                        { 
                            Header = "Адрес", 
                            Binding = new System.Windows.Data.Binding("Location"),
                            Width = 200
                        });
                        ReportDataGrid.Columns.Add(new System.Windows.Controls.DataGridTextColumn 
                        { 
                            Header = "Дата следующего обслуживания", 
                            Binding = new System.Windows.Data.Binding("NextServiceDate") { StringFormat = "{0:dd.MM.yyyy}" },
                            Width = 200
                        });
                        ReportDataGrid.Columns.Add(new System.Windows.Controls.DataGridTextColumn 
                        { 
                            Header = "Статус", 
                            Binding = new System.Windows.Data.Binding("StatusDisplay"),
                            Width = 120
                        });
                        
                        ReportDataGrid.ItemsSource = maintenanceMachines;
                    }
                });
            }
        }
        catch (Exception ex)
        {
            if (Dispatcher != null)
            {
                Dispatcher.Invoke(() =>
                {
                    MessageBox.Show($"Ошибка загрузки отчета: {ex.Message}", "Ошибка", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                });
            }
        }
    }
}
