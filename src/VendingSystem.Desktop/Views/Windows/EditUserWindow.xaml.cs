using System.Windows;
using VendingSystem.Desktop.Models;
using VendingSystem.Desktop.Services;

namespace VendingSystem.Desktop.Views.Windows;

public partial class EditUserWindow : Window
{
    private readonly UserService _userService = new UserService();
    private readonly CompanyService _companyService = new CompanyService();
    private User? _user;
    private bool _isEditMode;

    public EditUserWindow(User? user = null)
    {
        InitializeComponent();
        _user = user;
        _isEditMode = user != null;

        Title = _isEditMode ? "Редактирование пользователя" : "Добавление пользователя";
        Loaded += EditUserWindow_Loaded;
    }

    private async void EditUserWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            var companies = await _companyService.GetAllAsync();
            if (Dispatcher != null && CompanyComboBox != null)
            {
                Dispatcher.Invoke(() =>
                {
                    if (CompanyComboBox != null)
                    {
                        var companyList = new List<Company> { new Company { Id = 0, Name = "Не указано" } };
                        if (companies != null)
                        {
                            companyList.AddRange(companies);
                        }
                        CompanyComboBox.ItemsSource = companyList;
                    }
                });
            }
            
            // Ждем немного, чтобы ComboBox успел обновиться
            await Task.Delay(50);
            
            // Загружаем данные пользователя после установки ItemsSource
            if (_isEditMode && _user != null && Dispatcher != null)
            {
                Dispatcher.Invoke(() =>
                {
                    LoadUserData();
                });
            }
        }
        catch (Exception ex)
        {
            if (Dispatcher != null)
            {
                Dispatcher.Invoke(() =>
                {
                    MessageBox.Show($"Ошибка загрузки компаний: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                });
            }
        }
    }

    private void LoadUserData()
    {
        if (_user == null) return;

        try
        {
            if (FullNameTextBox != null)
                FullNameTextBox.Text = _user.FullName ?? "";
            if (EmailTextBox != null)
                EmailTextBox.Text = _user.Email ?? "";
            if (PhoneTextBox != null)
                PhoneTextBox.Text = _user.Phone ?? "";
            if (IsActiveCheckBox != null)
                IsActiveCheckBox.IsChecked = _user.IsActive;
            
            if (RoleComboBox != null && RoleComboBox.Items != null)
            {
                RoleComboBox.SelectedItem = RoleComboBox.Items.Cast<System.Windows.Controls.ComboBoxItem>()
                    .FirstOrDefault(item => item.Tag?.ToString() == _user.Role);
            }
            
            if (CompanyComboBox != null && CompanyComboBox.ItemsSource != null)
            {
                CompanyComboBox.SelectedValue = _user.CompanyId ?? 0;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in LoadUserData: {ex.Message}\n{ex.StackTrace}");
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
            var user = _user ?? new User();
            
            user.FullName = FullNameTextBox?.Text ?? "";
            user.Email = EmailTextBox?.Text ?? "";
            user.Phone = string.IsNullOrWhiteSpace(PhoneTextBox?.Text) ? null : PhoneTextBox.Text;
            user.Role = (RoleComboBox?.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Tag?.ToString() ?? "Engineer";
            user.CompanyId = CompanyComboBox?.SelectedValue != null && (int)CompanyComboBox.SelectedValue != 0 
                ? (int)CompanyComboBox.SelectedValue 
                : null;
            user.IsActive = IsActiveCheckBox?.IsChecked ?? true;

            // Пароль обновляется только если указан
            if (!string.IsNullOrWhiteSpace(PasswordBox?.Password))
            {
                // В реальном приложении здесь должен быть хеш пароля
                // Для тестирования используем простой формат
                user.PasswordHash = $"test:{PasswordBox.Password}";
            }

            if (_isEditMode && _user != null)
            {
                var success = await _userService.UpdateAsync(_user.Id, user);
                if (success)
                {
                    MessageBox.Show("Пользователь успешно обновлен", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
            }
            else
            {
                // Для нового пользователя пароль обязателен
                if (string.IsNullOrWhiteSpace(PasswordBox?.Password))
                {
                    MessageBox.Show("Введите пароль для нового пользователя", "Ошибка валидации",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                user.PasswordHash = $"test:{PasswordBox.Password}";
                var created = await _userService.CreateAsync(user);
                if (created != null)
                {
                    MessageBox.Show("Пользователь успешно создан", "Успех",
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
        if (string.IsNullOrWhiteSpace(FullNameTextBox?.Text))
        {
            MessageBox.Show("Введите ФИО", "Ошибка валидации",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (string.IsNullOrWhiteSpace(EmailTextBox?.Text))
        {
            MessageBox.Show("Введите email", "Ошибка валидации",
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

