using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using VendingSystem.Desktop.Models;
using VendingSystem.Desktop.Services;
using VendingSystem.Desktop.Views.Windows;

namespace VendingSystem.Desktop.Views.Pages;

public partial class AdminMachinesPage : Page
{
    private readonly VendingMachineService _machineService = new VendingMachineService();
    private List<VendingMachine> _allMachines = new();
    private int _currentPage = 1;
    private int _pageSize = 10;

    public AdminMachinesPage()
    {
        try
        {
            InitializeComponent();
            
            Loaded += AdminMachinesPage_Loaded;
            if (PageSizeComboBox != null)
                PageSizeComboBox.SelectionChanged += PageSizeComboBox_SelectionChanged;
            if (FilterTextBox != null)
                FilterTextBox.TextChanged += FilterTextBox_TextChanged;
            if (TableViewRadioButton != null)
                TableViewRadioButton.Checked += ViewModeRadioButton_Checked;
            if (TileViewRadioButton != null)
                TileViewRadioButton.Checked += ViewModeRadioButton_Checked;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"AdminMachinesPage constructor error: {ex.Message}\n{ex.StackTrace}");
            MessageBox.Show($"Ошибка инициализации страницы: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void AdminMachinesPage_Loaded(object sender, RoutedEventArgs e)
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("AdminMachinesPage: Loading data...");
            _allMachines = await _machineService.GetAllAsync() ?? new List<VendingMachine>();
            System.Diagnostics.Debug.WriteLine($"AdminMachinesPage: Loaded {_allMachines.Count} machines");
            ApplyFiltersAndPagination();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"AdminMachinesPage: Error loading data: {ex.Message}\n{ex.StackTrace}");
            MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ApplyFiltersAndPagination()
    {
        try
        {
            if (_allMachines == null)
            {
                System.Diagnostics.Debug.WriteLine("AdminMachinesPage: _allMachines is null!");
                _allMachines = new List<VendingMachine>();
            }

            var filtered = _allMachines.AsEnumerable();

            // Фильтр по названию
            var filterText = FilterTextBox?.Text?.ToLower();
            if (!string.IsNullOrWhiteSpace(filterText))
            {
                filtered = filtered.Where(m => 
                    (m.Name?.ToLower().Contains(filterText) ?? false) ||
                    (m.SerialNumber?.ToLower().Contains(filterText) ?? false) ||
                    (m.Location?.ToLower().Contains(filterText) ?? false));
            }

            var filteredList = filtered.ToList();
            var totalCount = filteredList.Count;
            var totalPages = (int)Math.Ceiling((double)totalCount / _pageSize);
            
            if (_currentPage > totalPages && totalPages > 0)
                _currentPage = totalPages;
            if (_currentPage < 1)
                _currentPage = 1;

            var paged = filteredList
                .Skip((_currentPage - 1) * _pageSize)
                .Take(_pageSize)
                .ToList();

            System.Diagnostics.Debug.WriteLine($"AdminMachinesPage: Applying filters - Total: {totalCount}, Page: {_currentPage}, Showing: {paged.Count}");

            if (Dispatcher != null && MachinesDataGrid != null)
            {
                Dispatcher.Invoke(() =>
                {
                    try
                    {
                        MachinesDataGrid.ItemsSource = paged;
                        if (MachinesTileView != null)
                            MachinesTileView.ItemsSource = paged;
                        if (PaginationTextBlock != null)
                            PaginationTextBlock.Text = $"Показано {paged.Count} из {totalCount}";
                        if (PageNumberTextBlock != null)
                            PageNumberTextBlock.Text = _currentPage.ToString();
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"AdminMachinesPage: Error in Dispatcher.Invoke: {ex.Message}");
                    }
                });
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("AdminMachinesPage: Dispatcher or MachinesDataGrid is null!");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"AdminMachinesPage: Error in ApplyFiltersAndPagination: {ex.Message}\n{ex.StackTrace}");
        }
    }

    private void FilterTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        _currentPage = 1;
        ApplyFiltersAndPagination();
    }

    private void PageSizeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (PageSizeComboBox?.SelectedItem is ComboBoxItem item)
        {
            if (int.TryParse(item.Content?.ToString(), out var size))
            {
                _pageSize = size;
                _currentPage = 1;
                ApplyFiltersAndPagination();
            }
        }
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        var window = new EditVendingMachineWindow();
        if (window.ShowDialog() == true)
        {
            _ = LoadDataAsync();
        }
    }

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        VendingMachine? machine = null;
        
        if (sender is Button button && button.Tag is VendingMachine tagMachine)
        {
            machine = tagMachine;
        }
        else if (MachinesDataGrid.SelectedItem is VendingMachine selectedMachine)
        {
            machine = selectedMachine;
        }
        
        if (machine != null)
        {
            var window = new EditVendingMachineWindow(machine);
            if (window.ShowDialog() == true)
            {
                _ = LoadDataAsync();
            }
        }
        else
        {
            MessageBox.Show("Выберите торговый аппарат для редактирования", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private async void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        VendingMachine? machine = null;
        
        if (sender is Button button && button.Tag is VendingMachine tagMachine)
        {
            machine = tagMachine;
        }
        else if (MachinesDataGrid.SelectedItem is VendingMachine selectedMachine)
        {
            machine = selectedMachine;
        }
        
        if (machine != null)
        {
            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить торговый аппарат '{machine.Name}'?", 
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var success = await _machineService.DeleteMachineAsync(machine.Id);
                    if (success)
                    {
                        MessageBox.Show("Торговый аппарат успешно удален", "Успех", 
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        await LoadDataAsync();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при удалении торгового аппарата", "Ошибка", 
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        else
        {
            MessageBox.Show("Выберите торговый аппарат для удаления", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private async void UnbindModemButton_Click(object sender, RoutedEventArgs e)
    {
        VendingMachine? machine = null;
        
        if (sender is Button button && button.Tag is VendingMachine tagMachine)
        {
            machine = tagMachine;
        }
        else if (MachinesDataGrid.SelectedItem is VendingMachine selectedMachine)
        {
            machine = selectedMachine;
        }
        
        if (machine != null)
        {
            if (machine.ModemId == null)
            {
                MessageBox.Show("У этого торгового аппарата нет привязанного модема", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            
            var result = MessageBox.Show(
                $"Вы уверены, что хотите отвязать модем от торгового аппарата '{machine.Name}'?", 
                "Подтверждение отвязки", MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var success = await _machineService.UnbindModemAsync(machine.Id);
                    if (success)
                    {
                        MessageBox.Show("Модем успешно отвязан", "Успех", 
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        await LoadDataAsync();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при отвязке модема", "Ошибка", 
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        else
        {
            MessageBox.Show("Выберите торговый аппарат для отвязки модема", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void ExportCsvButton_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Функция экспорта в CSV будет реализована", "Информация", 
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void ExportPdfButton_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Функция экспорта в PDF будет реализована", "Информация", 
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void ExportHtmlButton_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Функция экспорта в HTML будет реализована", "Информация", 
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void PreviousPageButton_Click(object sender, RoutedEventArgs e)
    {
        if (_currentPage > 1)
        {
            _currentPage--;
            ApplyFiltersAndPagination();
        }
    }

    private void NextPageButton_Click(object sender, RoutedEventArgs e)
    {
        var filtered = _allMachines.AsEnumerable();
        var filterText = FilterTextBox?.Text?.ToLower();
        if (!string.IsNullOrWhiteSpace(filterText))
        {
            filtered = filtered.Where(m => 
                (m.Name?.ToLower().Contains(filterText) ?? false) ||
                (m.SerialNumber?.ToLower().Contains(filterText) ?? false) ||
                (m.Location?.ToLower().Contains(filterText) ?? false));
        }
        var totalCount = filtered.Count();
        var totalPages = (int)Math.Ceiling((double)totalCount / _pageSize);
        
        if (_currentPage < totalPages)
        {
            _currentPage++;
            ApplyFiltersAndPagination();
        }
    }

    private void ViewModeRadioButton_Checked(object sender, RoutedEventArgs e)
    {
        if (TableViewRadioButton != null && TileViewRadioButton != null && 
            MachinesDataGrid != null && TileViewScrollViewer != null)
        {
            if (TableViewRadioButton.IsChecked == true)
            {
                MachinesDataGrid.Visibility = Visibility.Visible;
                TileViewScrollViewer.Visibility = Visibility.Collapsed;
            }
            else if (TileViewRadioButton.IsChecked == true)
            {
                MachinesDataGrid.Visibility = Visibility.Collapsed;
                TileViewScrollViewer.Visibility = Visibility.Visible;
            }
        }
    }
}

