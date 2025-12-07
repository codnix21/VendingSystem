using System.Windows;
using VendingSystem.Desktop.Models;
using VendingSystem.Desktop.Services;

namespace VendingSystem.Desktop.Views.Windows;

public partial class EditModemWindow : Window
{
    private readonly ModemService _modemService = new ModemService();
    private Modem? _modem;
    private bool _isEditMode;

    public EditModemWindow(Modem? modem = null)
    {
        InitializeComponent();
        _modem = modem;
        _isEditMode = modem != null;

        Title = _isEditMode ? "Редактирование модема" : "Добавление модема";
        
        if (_isEditMode && _modem != null)
        {
            LoadModemData();
        }
    }

    private void LoadModemData()
    {
        if (_modem == null) return;

        try
        {
            if (SerialNumberTextBox != null)
                SerialNumberTextBox.Text = _modem.SerialNumber ?? "";
            if (ProviderTextBox != null)
                ProviderTextBox.Text = _modem.Provider ?? "";
            if (PhoneNumberTextBox != null)
                PhoneNumberTextBox.Text = _modem.PhoneNumber ?? "";
            if (IMEITextBox != null)
                IMEITextBox.Text = _modem.IMEI ?? "";
            
            if (StatusComboBox != null && StatusComboBox.Items != null)
            {
                StatusComboBox.SelectedItem = StatusComboBox.Items.Cast<System.Windows.Controls.ComboBoxItem>()
                    .FirstOrDefault(item => item.Tag?.ToString() == _modem.Status);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in LoadModemData: {ex.Message}");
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
            var modem = _modem ?? new Modem();
            
            modem.SerialNumber = SerialNumberTextBox?.Text ?? "";
            modem.Provider = string.IsNullOrWhiteSpace(ProviderTextBox?.Text) ? null : ProviderTextBox.Text;
            modem.PhoneNumber = string.IsNullOrWhiteSpace(PhoneNumberTextBox?.Text) ? null : PhoneNumberTextBox.Text;
            modem.IMEI = string.IsNullOrWhiteSpace(IMEITextBox?.Text) ? null : IMEITextBox.Text;
            modem.Status = (StatusComboBox?.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Tag?.ToString() ?? "Active";

            if (_isEditMode && _modem != null)
            {
                var success = await _modemService.UpdateAsync(_modem.Id, modem);
                if (success)
                {
                    MessageBox.Show("Модем успешно обновлен", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
            }
            else
            {
                var created = await _modemService.CreateAsync(modem);
                if (created != null)
                {
                    MessageBox.Show("Модем успешно создан", "Успех",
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
        if (string.IsNullOrWhiteSpace(SerialNumberTextBox?.Text))
        {
            MessageBox.Show("Введите серийный номер", "Ошибка валидации",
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

