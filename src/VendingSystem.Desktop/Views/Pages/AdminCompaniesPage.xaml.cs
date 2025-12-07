using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using VendingSystem.Desktop.Models;
using VendingSystem.Desktop.Services;
using VendingSystem.Desktop.Views.Windows;

namespace VendingSystem.Desktop.Views.Pages;

public partial class AdminCompaniesPage : Page
{
    private readonly CompanyService _companyService = new CompanyService();
    private List<Company> _allCompanies = new();
    private int _currentPage = 1;
    private int _pageSize = 10;

    public AdminCompaniesPage()
    {
        try
        {
            InitializeComponent();
            
            Loaded += AdminCompaniesPage_Loaded;
            if (PageSizeComboBox != null)
                PageSizeComboBox.SelectionChanged += PageSizeComboBox_SelectionChanged;
            if (FilterTextBox != null)
                FilterTextBox.TextChanged += FilterTextBox_TextChanged;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"AdminCompaniesPage constructor error: {ex.Message}");
            MessageBox.Show($"Ошибка инициализации страницы: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void AdminCompaniesPage_Loaded(object sender, RoutedEventArgs e)
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("AdminCompaniesPage: Loading data...");
            _allCompanies = await _companyService.GetAllAsync() ?? new List<Company>();
            System.Diagnostics.Debug.WriteLine($"AdminCompaniesPage: Loaded {_allCompanies.Count} companies");
            ApplyFiltersAndPagination();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"AdminCompaniesPage: Error loading data: {ex.Message}");
            MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ApplyFiltersAndPagination()
    {
        try
        {
            if (_allCompanies == null)
                _allCompanies = new List<Company>();

            var filtered = _allCompanies.AsEnumerable();

            var filterText = FilterTextBox?.Text?.ToLower();
            if (!string.IsNullOrWhiteSpace(filterText))
            {
                filtered = filtered.Where(c => 
                    (c.Name?.ToLower().Contains(filterText) ?? false) ||
                    (c.Address?.ToLower().Contains(filterText) ?? false) ||
                    (c.Email?.ToLower().Contains(filterText) ?? false));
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

            if (Dispatcher != null && CompaniesDataGrid != null)
            {
                Dispatcher.Invoke(() =>
                {
                    try
                    {
                        CompaniesDataGrid.ItemsSource = paged;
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
        var window = new EditCompanyWindow();
        if (window.ShowDialog() == true)
        {
            _ = LoadDataAsync();
        }
    }

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        Company? company = null;
        
        if (sender is Button button && button.Tag is Company tagCompany)
        {
            company = tagCompany;
        }
        else if (CompaniesDataGrid.SelectedItem is Company selectedCompany)
        {
            company = selectedCompany;
        }
        
        if (company != null)
        {
            var window = new EditCompanyWindow(company);
            if (window.ShowDialog() == true)
            {
                _ = LoadDataAsync();
            }
        }
        else
        {
            MessageBox.Show("Выберите компанию для редактирования", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private async void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        Company? company = null;
        
        if (sender is Button button && button.Tag is Company tagCompany)
        {
            company = tagCompany;
        }
        else if (CompaniesDataGrid.SelectedItem is Company selectedCompany)
        {
            company = selectedCompany;
        }
        
        if (company != null)
        {
            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить компанию '{company.Name}'?", 
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var success = await _companyService.DeleteCompanyAsync(company.Id);
                    if (success)
                    {
                        MessageBox.Show("Компания успешно удалена", "Успех", 
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        await LoadDataAsync();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при удалении компании", "Ошибка", 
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
            MessageBox.Show("Выберите компанию для удаления", "Информация",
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
        var filtered = _allCompanies.AsEnumerable();
        var filterText = FilterTextBox?.Text?.ToLower();
        if (!string.IsNullOrWhiteSpace(filterText))
        {
            filtered = filtered.Where(c => 
                (c.Name?.ToLower().Contains(filterText) ?? false) ||
                (c.Address?.ToLower().Contains(filterText) ?? false) ||
                (c.Email?.ToLower().Contains(filterText) ?? false));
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
