using System.Windows;
using System.Windows.Controls;
using VendingSystem.Desktop.Views.Pages;
using VendingSystem.Desktop.Services;

namespace VendingSystem.Desktop.Views;

public partial class MainWindow : Window
{
    private NotificationService? _notificationService;

    public MainWindow()
    {
        InitializeComponent();
        LoadUserInfo();
        InitializeNotifications();
        LoadHomePage();
    }

    private void InitializeNotifications()
    {
        if (NotificationPanel != null)
        {
            _notificationService = new NotificationService(NotificationPanel);
            
            // Пример: показываем информационное уведомление при запуске
            // В реальном приложении это будет вызываться при событиях
            // _notificationService.ShowNotification("Система запущена", "Добро пожаловать в систему управления вендинговыми аппаратами", NotificationType.Info);
        }
    }

    public void ShowNotification(string title, string message, NotificationType type)
    {
        _notificationService?.ShowNotification(title, message, type);
    }

    private void LoadUserInfo()
    {
        var settings = Properties.Settings.Default;
        System.Diagnostics.Debug.WriteLine($"Loading user info: FullName={settings.UserFullName}, Role={settings.UserRole}");
        
        if (!string.IsNullOrEmpty(settings.UserFullName))
        {
            UserNameTextBlock.Text = settings.UserFullName;
        }
        else
        {
            UserNameTextBlock.Text = "Пользователь";
        }
        
        if (!string.IsNullOrEmpty(settings.UserRole))
        {
            // Преобразуем роль в читаемый формат
            var displayRole = GetRoleDisplayName(settings.UserRole);
            UserRoleTextBlock.Text = displayRole;
            System.Diagnostics.Debug.WriteLine($"Role display: {settings.UserRole} -> {displayRole}");
        }
        else
        {
            UserRoleTextBlock.Text = "Пользователь";
        }
    }

    private string GetRoleDisplayName(string role)
    {
        return role switch
        {
            "Admin" or "Administrator" => "Администратор",
            "Franchisee" => "Франчайзер",
            "Manager" => "Менеджер",
            "Engineer" => "Инженер",
            _ => role
        };
    }

    private void MenuListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (MenuListBox.SelectedItem is ListBoxItem item && item.Tag is string tag)
        {
            NavigateToPage(tag);
        }
    }

    private void NavigateToPage(string tag)
    {
        switch (tag)
        {
            case "Home":
                MainFrame.Navigate(new HomePage());
                break;
            case "Monitor":
                MainFrame.Navigate(new MonitorPage());
                break;
            case "Reports":
                MainFrame.Navigate(new ReportsPage());
                break;
            case "Inventory":
                MainFrame.Navigate(new InventoryPage());
                break;
            case "Admin/Machines":
                MainFrame.Navigate(new AdminMachinesPage());
                break;
            case "Admin/Companies":
                MainFrame.Navigate(new AdminCompaniesPage());
                break;
            case "Admin/Users":
                MainFrame.Navigate(new AdminUsersPage());
                break;
            case "Admin/Modems":
                MainFrame.Navigate(new AdminModemsPage());
                break;
            case "Admin/Additional":
                // Пока что открываем пустую страницу или можно создать отдельную страницу
                MainFrame.Navigate(new AdminAdditionalPage());
                break;
            default:
                MainFrame.Navigate(new HomePage());
                break;
        }
    }

    private void LoadHomePage()
    {
        MainFrame.Navigate(new HomePage());
    }

    private void CollapseButton_Click(object sender, RoutedEventArgs e)
    {
        // Реализация сворачивания sidebar
    }
}

