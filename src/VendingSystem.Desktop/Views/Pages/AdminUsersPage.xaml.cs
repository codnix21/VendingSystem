using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using VendingSystem.Desktop.Models;
using VendingSystem.Desktop.Services;
using VendingSystem.Desktop.Views.Windows;

namespace VendingSystem.Desktop.Views.Pages;

public partial class AdminUsersPage : Page
{
    private readonly UserService _userService = new UserService();
    private List<User> _allUsers = new();
    private int _currentPage = 1;
    private int _pageSize = 10;

    public AdminUsersPage()
    {
        try
        {
            InitializeComponent();
            
            Loaded += AdminUsersPage_Loaded;
            if (PageSizeComboBox != null)
                PageSizeComboBox.SelectionChanged += PageSizeComboBox_SelectionChanged;
            if (FilterTextBox != null)
                FilterTextBox.TextChanged += FilterTextBox_TextChanged;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"AdminUsersPage constructor error: {ex.Message}");
            MessageBox.Show($"Ошибка инициализации страницы: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void AdminUsersPage_Loaded(object sender, RoutedEventArgs e)
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("AdminUsersPage: Loading data...");
            _allUsers = await _userService.GetAllAsync() ?? new List<User>();
            System.Diagnostics.Debug.WriteLine($"AdminUsersPage: Loaded {_allUsers.Count} users");
            ApplyFiltersAndPagination();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"AdminUsersPage: Error loading data: {ex.Message}");
            MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ApplyFiltersAndPagination()
    {
        try
        {
            if (_allUsers == null)
                _allUsers = new List<User>();

            var filtered = _allUsers.AsEnumerable();

            var filterText = FilterTextBox?.Text?.ToLower();
            if (!string.IsNullOrWhiteSpace(filterText))
            {
                filtered = filtered.Where(u => 
                    (u.FullName?.ToLower().Contains(filterText) ?? false) ||
                    (u.Email?.ToLower().Contains(filterText) ?? false) ||
                    (u.Phone?.ToLower().Contains(filterText) ?? false) ||
                    (u.Role?.ToLower().Contains(filterText) ?? false));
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

            if (Dispatcher != null && UsersDataGrid != null)
            {
                Dispatcher.Invoke(() =>
                {
                    try
                    {
                        UsersDataGrid.ItemsSource = paged;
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
        var window = new EditUserWindow();
        if (window.ShowDialog() == true)
        {
            _ = LoadDataAsync();
        }
    }

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        User? user = null;
        
        if (sender is Button button && button.Tag is User tagUser)
        {
            user = tagUser;
        }
        else if (UsersDataGrid.SelectedItem is User selectedUser)
        {
            user = selectedUser;
        }
        
        if (user != null)
        {
            var window = new EditUserWindow(user);
            if (window.ShowDialog() == true)
            {
                _ = LoadDataAsync();
            }
        }
        else
        {
            MessageBox.Show("Выберите пользователя для редактирования", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private async void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        User? user = null;
        
        if (sender is Button button && button.Tag is User tagUser)
        {
            user = tagUser;
        }
        else if (UsersDataGrid.SelectedItem is User selectedUser)
        {
            user = selectedUser;
        }
        
        if (user != null)
        {
            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить пользователя '{user.FullName}'?", 
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var success = await _userService.DeleteUserAsync(user.Id);
                    if (success)
                    {
                        MessageBox.Show("Пользователь успешно удален", "Успех", 
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        await LoadDataAsync();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при удалении пользователя", "Ошибка", 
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
            MessageBox.Show("Выберите пользователя для удаления", "Информация",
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
        var filtered = _allUsers.AsEnumerable();
        var filterText = FilterTextBox?.Text?.ToLower();
        if (!string.IsNullOrWhiteSpace(filterText))
        {
            filtered = filtered.Where(u => 
                (u.FullName?.ToLower().Contains(filterText) ?? false) ||
                (u.Email?.ToLower().Contains(filterText) ?? false) ||
                (u.Phone?.ToLower().Contains(filterText) ?? false) ||
                (u.Role?.ToLower().Contains(filterText) ?? false));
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
