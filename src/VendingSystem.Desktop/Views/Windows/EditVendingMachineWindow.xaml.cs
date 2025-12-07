using System.Windows;
using VendingSystem.Desktop.Models;
using VendingSystem.Desktop.Services;

namespace VendingSystem.Desktop.Views.Windows;

public partial class EditVendingMachineWindow : Window
{
    private readonly VendingMachineService _machineService = new VendingMachineService();
    private readonly CountryService _countryService = new CountryService();
    private readonly CompanyService _companyService = new CompanyService();
    private readonly ModemService _modemService = new ModemService();
    private VendingMachine? _machine;
    private bool _isEditMode;

    public EditVendingMachineWindow(VendingMachine? machine = null)
    {
        InitializeComponent();
        _machine = machine;
        _isEditMode = machine != null;

        Title = _isEditMode ? "Редактирование торгового автомата" : "Добавление торгового автомата";
        Loaded += EditVendingMachineWindow_Loaded;
    }

    private async void EditVendingMachineWindow_Loaded(object sender, RoutedEventArgs e)
    {
        await LoadReferenceDataAsync();
    }

    private async Task LoadReferenceDataAsync()
    {
        try
        {
            var countries = await _countryService.GetAllAsync();
            var companies = await _companyService.GetAllAsync();
            var modems = await _modemService.GetAllAsync();

            if (Dispatcher != null)
            {
                Dispatcher.Invoke(() =>
                {
                    if (CountryComboBox != null)
                        CountryComboBox.ItemsSource = countries ?? new List<Country>();
                    if (CompanyComboBox != null)
                        CompanyComboBox.ItemsSource = companies ?? new List<Company>();
                    
                    if (ModemComboBox != null)
                    {
                        var modemList = new List<Modem> { new Modem { Id = 0, SerialNumber = "Не привязан" } };
                        if (modems != null)
                        {
                            modemList.AddRange(modems);
                        }
                        ModemComboBox.ItemsSource = modemList;
                    }
                });
            }
            
            // Ждем немного, чтобы ComboBox успел обновиться
            await Task.Delay(50);
            
            // Загружаем данные машины после установки ItemsSource
            if (_isEditMode && _machine != null && Dispatcher != null)
            {
                Dispatcher.Invoke(() =>
                {
                    LoadMachineData();
                });
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки справочных данных: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void LoadMachineData()
    {
        if (_machine == null) return;

        try
        {
            if (NameTextBox != null)
                NameTextBox.Text = _machine.Name ?? "";
            if (SerialNumberTextBox != null)
                SerialNumberTextBox.Text = _machine.SerialNumber ?? "";
            if (InventoryNumberTextBox != null)
                InventoryNumberTextBox.Text = _machine.InventoryNumber ?? "";
            if (ModelTextBox != null)
                ModelTextBox.Text = _machine.Model ?? "";
            if (ManufacturerTextBox != null)
                ManufacturerTextBox.Text = _machine.Manufacturer ?? "";
            if (LocationTextBox != null)
                LocationTextBox.Text = _machine.Location ?? "";
            
            if (MachineTypeComboBox != null && MachineTypeComboBox.Items != null)
            {
                MachineTypeComboBox.SelectedItem = MachineTypeComboBox.Items.Cast<System.Windows.Controls.ComboBoxItem>()
                    .FirstOrDefault(item => item.Tag?.ToString() == _machine.MachineType);
            }
            
            if (CountryComboBox != null && CountryComboBox.ItemsSource != null)
            {
                CountryComboBox.SelectedValue = _machine.CountryId;
            }
            
            if (CompanyComboBox != null && CompanyComboBox.ItemsSource != null)
            {
                CompanyComboBox.SelectedValue = _machine.CompanyId;
            }
            
            if (ModemComboBox != null && ModemComboBox.ItemsSource != null)
            {
                ModemComboBox.SelectedValue = _machine.ModemId ?? 0;
            }
            
            if (ManufactureDatePicker != null)
                ManufactureDatePicker.SelectedDate = _machine.ManufactureDate;
            if (CommissionDatePicker != null)
                CommissionDatePicker.SelectedDate = _machine.CommissionDate;
            if (LastVerificationDatePicker != null)
                LastVerificationDatePicker.SelectedDate = _machine.LastVerificationDate;
            if (NextServiceDatePicker != null)
                NextServiceDatePicker.SelectedDate = _machine.NextServiceDate;
            
            if (VerificationIntervalTextBox != null)
                VerificationIntervalTextBox.Text = _machine.VerificationIntervalMonths?.ToString() ?? "";
            if (ServiceDurationTextBox != null)
                ServiceDurationTextBox.Text = _machine.ServiceDurationHours?.ToString() ?? "";
            if (ResourceHoursTextBox != null)
                ResourceHoursTextBox.Text = _machine.ResourceHours.ToString();
            
            if (StatusComboBox != null && StatusComboBox.Items != null)
            {
                StatusComboBox.SelectedItem = StatusComboBox.Items.Cast<System.Windows.Controls.ComboBoxItem>()
                    .FirstOrDefault(item => item.Tag?.ToString() == _machine.Status);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in LoadMachineData: {ex.Message}\n{ex.StackTrace}");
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
            var machine = _machine ?? new VendingMachine();
            
            machine.Name = NameTextBox?.Text ?? "";
            machine.SerialNumber = SerialNumberTextBox?.Text ?? "";
            machine.InventoryNumber = InventoryNumberTextBox?.Text ?? "";
            machine.Model = ModelTextBox?.Text ?? "";
            machine.Manufacturer = ManufacturerTextBox?.Text ?? "";
            machine.Location = LocationTextBox?.Text ?? "";
            machine.MachineType = (MachineTypeComboBox?.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Tag?.ToString() ?? "Both";
            machine.CountryId = CountryComboBox?.SelectedValue != null ? (int)CountryComboBox.SelectedValue : 1;
            machine.CompanyId = CompanyComboBox?.SelectedValue != null ? (int)CompanyComboBox.SelectedValue : 1;
            machine.ModemId = ModemComboBox?.SelectedValue != null && (int)ModemComboBox.SelectedValue != 0 
                ? (int)ModemComboBox.SelectedValue 
                : null;
            machine.ManufactureDate = ManufactureDatePicker?.SelectedDate ?? DateTime.Now;
            machine.CommissionDate = CommissionDatePicker?.SelectedDate ?? DateTime.Now;
            machine.LastVerificationDate = LastVerificationDatePicker?.SelectedDate;
            machine.NextServiceDate = NextServiceDatePicker?.SelectedDate;
            machine.VerificationIntervalMonths = int.TryParse(VerificationIntervalTextBox?.Text, out var vi) ? vi : null;
            machine.ServiceDurationHours = int.TryParse(ServiceDurationTextBox?.Text, out var sd) ? sd : null;
            machine.ResourceHours = int.TryParse(ResourceHoursTextBox?.Text, out var rh) ? rh : 0;
            machine.Status = (StatusComboBox?.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Tag?.ToString() ?? "Working";

            if (_isEditMode && _machine != null)
            {
                var success = await _machineService.UpdateAsync(_machine.Id, machine);
                if (success)
                {
                    MessageBox.Show("Торговый автомат успешно обновлен", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
            }
            else
            {
                var created = await _machineService.CreateAsync(machine);
                if (created != null)
                {
                    MessageBox.Show("Торговый автомат успешно создан", "Успех",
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
            MessageBox.Show("Введите название", "Ошибка валидации",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (string.IsNullOrWhiteSpace(SerialNumberTextBox?.Text))
        {
            MessageBox.Show("Введите серийный номер", "Ошибка валидации",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (CountryComboBox?.SelectedValue == null)
        {
            MessageBox.Show("Выберите страну", "Ошибка валидации",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (CompanyComboBox?.SelectedValue == null)
        {
            MessageBox.Show("Выберите компанию", "Ошибка валидации",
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

