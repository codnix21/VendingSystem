using System.Windows;
using VendingSystem.Desktop.Models;
using VendingSystem.Desktop.Services;

namespace VendingSystem.Desktop.Views.Windows;

public partial class EditCompanyWindow : Window
{
    private readonly CompanyService _companyService = new CompanyService();
    private Company? _company;
    private bool _isEditMode;

    public EditCompanyWindow(Company? company = null)
    {
        InitializeComponent();
        _company = company;
        _isEditMode = company != null;

        Title = _isEditMode ? "Редактирование компании" : "Добавление компании";
        
        if (_isEditMode && _company != null)
        {
            LoadCompanyData();
        }
    }

    private void LoadCompanyData()
    {
        if (_company == null) return;

        try
        {
            if (NameTextBox != null)
                NameTextBox.Text = _company.Name ?? "";
            if (AddressTextBox != null)
                AddressTextBox.Text = _company.Address ?? "";
            if (PhoneTextBox != null)
                PhoneTextBox.Text = _company.Phone ?? "";
            if (EmailTextBox != null)
                EmailTextBox.Text = _company.Email ?? "";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in LoadCompanyData: {ex.Message}");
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
            var company = _company ?? new Company();
            
            company.Name = NameTextBox?.Text ?? "";
            company.Address = string.IsNullOrWhiteSpace(AddressTextBox?.Text) ? null : AddressTextBox.Text;
            company.Phone = string.IsNullOrWhiteSpace(PhoneTextBox?.Text) ? null : PhoneTextBox.Text;
            company.Email = string.IsNullOrWhiteSpace(EmailTextBox?.Text) ? null : EmailTextBox.Text;

            if (_isEditMode && _company != null)
            {
                var success = await _companyService.UpdateAsync(_company.Id, company);
                if (success)
                {
                    MessageBox.Show("Компания успешно обновлена", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
            }
            else
            {
                var created = await _companyService.CreateAsync(company);
                if (created != null)
                {
                    MessageBox.Show("Компания успешно создана", "Успех",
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
            MessageBox.Show("Введите название компании", "Ошибка валидации",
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

