using System.Windows;
using VendingSystem.Desktop.Services;
using VendingSystem.Desktop.Views;

namespace VendingSystem.Desktop.Views;

public partial class LoginWindow : Window
{
    private readonly AuthService _authService;

    public LoginWindow()
    {
        InitializeComponent();
        _authService = new AuthService();
    }

    private async void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var email = EmailTextBox.Text;
            var password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Заполните все поля");
                return;
            }

            var result = await _authService.LoginAsync(email, password);
            
            System.Diagnostics.Debug.WriteLine($"Login result: {(result != null ? "NOT NULL" : "NULL")}");
            if (result != null)
            {
                System.Diagnostics.Debug.WriteLine($"Token: {(string.IsNullOrEmpty(result.Token) ? "EMPTY" : $"Length={result.Token.Length}")}");
                System.Diagnostics.Debug.WriteLine($"User: {result.User?.Email ?? "NULL"}");
            }
            
            if (result != null && !string.IsNullOrEmpty(result.Token))
            {
                // Сохраняем токен и данные пользователя
                Properties.Settings.Default.AuthToken = result.Token;
                Properties.Settings.Default.UserId = result.User.Id;
                Properties.Settings.Default.UserFullName = result.User.FullName;
                Properties.Settings.Default.UserRole = result.User.Role;
                Properties.Settings.Default.Save();
                
                System.Diagnostics.Debug.WriteLine($"Token saved: {Properties.Settings.Default.AuthToken?.Length ?? 0} chars");
                System.Diagnostics.Debug.WriteLine($"User saved: {result.User.FullName} ({result.User.Role})");

                // Устанавливаем токен в текущий экземпляр AuthService
                _authService.SetAuthToken(result.Token);

                // Открываем главное окно
                var mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("Login failed: result is null or token is empty");
                ShowError("Неверный email или пароль");
            }
        }
        catch (System.Net.Http.HttpRequestException ex) when (ex.Message.Contains("отверг запрос") || ex.Message.Contains("refused") || ex.Message.Contains("не удалось"))
        {
            ShowError("❌ API не запущен!\n\nУбедитесь, что:\n1. API запущен (проект VendingSystem.API)\n2. API доступен на http://localhost:5000\n3. Откройте http://localhost:5000/swagger для проверки");
        }
        catch (Exception ex)
        {
            var errorMsg = ex.Message.Contains("отверг") || ex.Message.Contains("refused") 
                ? "API не запущен! Запустите проект VendingSystem.API сначала."
                : $"Ошибка входа: {ex.Message}";
            ShowError(errorMsg);
        }
    }

    private void ShowError(string message)
    {
        ErrorTextBlock.Text = message;
        ErrorTextBlock.Visibility = Visibility.Visible;
    }
}

