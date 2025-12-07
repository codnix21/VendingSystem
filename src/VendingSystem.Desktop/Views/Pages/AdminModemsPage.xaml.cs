using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using VendingSystem.Desktop.Models;
using VendingSystem.Desktop.Services;
using VendingSystem.Desktop.Views.Windows;

namespace VendingSystem.Desktop.Views.Pages;

public partial class AdminModemsPage : Page
{
    private readonly ModemService _modemService = new ModemService();
    private List<Modem> _allModems = new();
    private int _currentPage = 1;
    private int _pageSize = 10;

    public AdminModemsPage()
    {
        try
        {
            InitializeComponent();
            
            Loaded += AdminModemsPage_Loaded;
            if (PageSizeComboBox != null)
                PageSizeComboBox.SelectionChanged += PageSizeComboBox_SelectionChanged;
            if (FilterTextBox != null)
                FilterTextBox.TextChanged += FilterTextBox_TextChanged;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"AdminModemsPage constructor error: {ex.Message}");
            MessageBox.Show($"Ошибка инициализации страницы: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void AdminModemsPage_Loaded(object sender, RoutedEventArgs e)
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("AdminModemsPage: Loading data...");
            _allModems = await _modemService.GetAllAsync() ?? new List<Modem>();
            System.Diagnostics.Debug.WriteLine($"AdminModemsPage: Loaded {_allModems.Count} modems");
            ApplyFiltersAndPagination();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"AdminModemsPage: Error loading data: {ex.Message}");
            MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ApplyFiltersAndPagination()
    {
        try
        {
            if (_allModems == null)
                _allModems = new List<Modem>();

            var filtered = _allModems.AsEnumerable();

            var filterText = FilterTextBox?.Text?.ToLower();
            if (!string.IsNullOrWhiteSpace(filterText))
            {
                filtered = filtered.Where(m => 
                    (m.SerialNumber?.ToLower().Contains(filterText) ?? false) ||
                    (m.Provider?.ToLower().Contains(filterText) ?? false) ||
                    (m.PhoneNumber?.ToLower().Contains(filterText) ?? false) ||
                    (m.IMEI?.ToLower().Contains(filterText) ?? false));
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

            if (Dispatcher != null && ModemsDataGrid != null)
            {
                Dispatcher.Invoke(() =>
                {
                    try
                    {
                        ModemsDataGrid.ItemsSource = paged;
                        if (PaginationTextBlock != null)
                            PaginationTextBlock.Text = $"Показано {paged.Count} из {totalCount}";
                        if (PageNumberTextBlock != null)
                            PageNumberTextBlock.Text = _currentPage.ToString();
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error in Dispatcher.Invoke: {ex.Message}");
                    }
                });
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in ApplyFiltersAndPagination: {ex.Message}");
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
        var window = new EditModemWindow();
        if (window.ShowDialog() == true)
        {
            _ = LoadDataAsync();
        }
    }

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        Modem? modem = null;
        
        if (sender is Button button && button.Tag is Modem tagModem)
        {
            modem = tagModem;
        }
        else if (ModemsDataGrid.SelectedItem is Modem selectedModem)
        {
            modem = selectedModem;
        }
        
        if (modem != null)
        {
            var window = new EditModemWindow(modem);
            if (window.ShowDialog() == true)
            {
                _ = LoadDataAsync();
            }
        }
        else
        {
            MessageBox.Show("Выберите модем для редактирования", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private async void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        Modem? modem = null;
        
        if (sender is Button button && button.Tag is Modem tagModem)
        {
            modem = tagModem;
        }
        else if (ModemsDataGrid.SelectedItem is Modem selectedModem)
        {
            modem = selectedModem;
        }
        
        if (modem != null)
        {
            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить модем '{modem.SerialNumber}'?", 
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var success = await _modemService.DeleteModemAsync(modem.Id);
                    if (success)
                    {
                        MessageBox.Show("Модем успешно удален", "Успех", 
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        await LoadDataAsync();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при удалении модема", "Ошибка", 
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
            MessageBox.Show("Выберите модем для удаления", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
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
        var filtered = _allModems.AsEnumerable();
        var filterText = FilterTextBox?.Text?.ToLower();
        if (!string.IsNullOrWhiteSpace(filterText))
        {
            filtered = filtered.Where(m => 
                (m.SerialNumber?.ToLower().Contains(filterText) ?? false) ||
                (m.Provider?.ToLower().Contains(filterText) ?? false) ||
                (m.PhoneNumber?.ToLower().Contains(filterText) ?? false) ||
                (m.IMEI?.ToLower().Contains(filterText) ?? false));
        }
        var totalCount = filtered.Count();
        var totalPages = (int)Math.Ceiling((double)totalCount / _pageSize);
        
        if (_currentPage < totalPages)
        {
            _currentPage++;
            ApplyFiltersAndPagination();
        }
    }
}
