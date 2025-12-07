using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using VendingSystem.Desktop.Models;
using VendingSystem.Desktop.Services;
using VendingSystem.Desktop.Views.Windows;

namespace VendingSystem.Desktop.Views.Pages;

public partial class InventoryPage : Page
{
    private readonly ProductService _productService = new ProductService();
    private List<Product> _allProducts = new();
    private int _currentPage = 1;
    private int _pageSize = 10;

    public InventoryPage()
    {
        try
        {
            InitializeComponent();
            
            Loaded += InventoryPage_Loaded;
            if (PageSizeComboBox != null)
                PageSizeComboBox.SelectionChanged += PageSizeComboBox_SelectionChanged;
            if (FilterTextBox != null)
                FilterTextBox.TextChanged += FilterTextBox_TextChanged;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"InventoryPage constructor error: {ex.Message}");
            MessageBox.Show($"Ошибка инициализации страницы: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void InventoryPage_Loaded(object sender, RoutedEventArgs e)
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("InventoryPage: Loading data...");
            _allProducts = await _productService.GetAllAsync() ?? new List<Product>();
            System.Diagnostics.Debug.WriteLine($"InventoryPage: Loaded {_allProducts.Count} products");
            ApplyFiltersAndPagination();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"InventoryPage: Error loading data: {ex.Message}");
            MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ApplyFiltersAndPagination()
    {
        try
        {
            if (_allProducts == null)
                _allProducts = new List<Product>();

            var filtered = _allProducts.AsEnumerable();

            var filterText = FilterTextBox?.Text?.ToLower();
            if (!string.IsNullOrWhiteSpace(filterText))
            {
                filtered = filtered.Where(p => 
                    (p.Name?.ToLower().Contains(filterText) ?? false) ||
                    (p.Description?.ToLower().Contains(filterText) ?? false));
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

            if (Dispatcher != null && ProductsDataGrid != null)
            {
                Dispatcher.Invoke(() =>
                {
                    try
                    {
                        ProductsDataGrid.ItemsSource = paged;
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
        var window = new EditProductWindow();
        if (window.ShowDialog() == true)
        {
            _ = LoadDataAsync();
        }
    }

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        Product? product = null;
        
        if (sender is Button button && button.Tag is Product tagProduct)
        {
            product = tagProduct;
        }
        else if (ProductsDataGrid.SelectedItem is Product selectedProduct)
        {
            product = selectedProduct;
        }
        
        if (product != null)
        {
            var window = new EditProductWindow(product);
            if (window.ShowDialog() == true)
            {
                _ = LoadDataAsync();
            }
        }
        else
        {
            MessageBox.Show("Выберите товар для редактирования", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private async void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        Product? product = null;
        
        if (sender is Button button && button.Tag is Product tagProduct)
        {
            product = tagProduct;
        }
        else if (ProductsDataGrid.SelectedItem is Product selectedProduct)
        {
            product = selectedProduct;
        }
        
        if (product != null)
        {
            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить товар '{product.Name}'?", 
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var success = await _productService.DeleteProductAsync(product.Id);
                    if (success)
                    {
                        MessageBox.Show("Товар успешно удален", "Успех", 
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        await LoadDataAsync();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при удалении товара", "Ошибка", 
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
            MessageBox.Show("Выберите товар для удаления", "Информация",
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
        var filtered = _allProducts.AsEnumerable();
        var filterText = FilterTextBox?.Text?.ToLower();
        if (!string.IsNullOrWhiteSpace(filterText))
        {
            filtered = filtered.Where(p => 
                (p.Name?.ToLower().Contains(filterText) ?? false) ||
                (p.Description?.ToLower().Contains(filterText) ?? false));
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
