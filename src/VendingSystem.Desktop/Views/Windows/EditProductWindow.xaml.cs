using System.Windows;
using VendingSystem.Desktop.Models;
using VendingSystem.Desktop.Services;

namespace VendingSystem.Desktop.Views.Windows;

public partial class EditProductWindow : Window
{
    private readonly ProductService _productService = new ProductService();
    private Product? _product;
    private bool _isEditMode;

    public EditProductWindow(Product? product = null)
    {
        InitializeComponent();
        _product = product;
        _isEditMode = product != null;

        Title = _isEditMode ? "Редактирование товара" : "Добавление товара";
        
        if (_isEditMode && _product != null)
        {
            LoadProductData();
        }
    }

    private void LoadProductData()
    {
        if (_product == null) return;

        try
        {
            if (NameTextBox != null)
                NameTextBox.Text = _product.Name ?? "";
            if (DescriptionTextBox != null)
                DescriptionTextBox.Text = _product.Description ?? "";
            if (PriceTextBox != null)
                PriceTextBox.Text = _product.Price.ToString("F2");
            if (MinStockLevelTextBox != null)
                MinStockLevelTextBox.Text = _product.MinStockLevel.ToString();
            if (AverageDailySalesTextBox != null)
                AverageDailySalesTextBox.Text = _product.AverageDailySales.ToString("F2");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in LoadProductData: {ex.Message}");
            MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (!ValidateInput())
            return;

        try
        {
            var product = _product ?? new Product();
            
            product.Name = NameTextBox?.Text ?? "";
            product.Description = string.IsNullOrWhiteSpace(DescriptionTextBox?.Text) ? null : DescriptionTextBox.Text;
            product.Price = decimal.TryParse(PriceTextBox?.Text, out var price) ? price : 0;
            product.MinStockLevel = int.TryParse(MinStockLevelTextBox?.Text, out var minStock) ? minStock : 0;
            product.AverageDailySales = decimal.TryParse(AverageDailySalesTextBox?.Text, out var avgSales) ? avgSales : 0;

            if (_isEditMode && _product != null)
            {
                var success = await _productService.UpdateAsync(_product.Id, product);
                if (success)
                {
                    MessageBox.Show("Товар успешно обновлен", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
            }
            else
            {
                var created = await _productService.CreateAsync(product);
                if (created != null)
                {
                    MessageBox.Show("Товар успешно создан", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private bool ValidateInput()
    {
        if (string.IsNullOrWhiteSpace(NameTextBox?.Text))
        {
            MessageBox.Show("Введите название товара", "Ошибка валидации",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (!decimal.TryParse(PriceTextBox?.Text, out var price) || price < 0)
        {
            MessageBox.Show("Введите корректную цену", "Ошибка валидации",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (!int.TryParse(MinStockLevelTextBox?.Text, out var minStock) || minStock < 0)
        {
            MessageBox.Show("Введите корректный минимальный запас", "Ошибка валидации",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (!decimal.TryParse(AverageDailySalesTextBox?.Text, out var avgSales) || avgSales < 0)
        {
            MessageBox.Show("Введите корректные средние продажи", "Ошибка валидации",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        return true;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}

