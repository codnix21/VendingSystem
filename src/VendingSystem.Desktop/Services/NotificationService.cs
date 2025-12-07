using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace VendingSystem.Desktop.Services;

public class NotificationService
{
    private readonly DispatcherTimer _timer;
    private readonly StackPanel _notificationPanel;

    public NotificationService(StackPanel notificationPanel)
    {
        _notificationPanel = notificationPanel;
        _timer = new DispatcherTimer();
    }

    public void ShowNotification(string title, string message, NotificationType type)
    {
        var notification = new Border
        {
            Background = GetBackgroundColor(type),
            BorderBrush = new SolidColorBrush(Colors.Gray),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(5),
            Padding = new Thickness(15),
            Margin = new Thickness(0, 0, 0, 10),
            Width = 350,
            HorizontalAlignment = HorizontalAlignment.Right
        };

        var stackPanel = new StackPanel();
        
        var titleText = new TextBlock
        {
            Text = GetIcon(type) + " " + title,
            FontWeight = FontWeights.Bold,
            FontSize = 14,
            Margin = new Thickness(0, 0, 0, 5)
        };

        var messageText = new TextBlock
        {
            Text = message,
            TextWrapping = TextWrapping.Wrap,
            FontSize = 12
        };

        var closeButton = new Button
        {
            Content = "×",
            HorizontalAlignment = HorizontalAlignment.Right,
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            FontSize = 18,
            Padding = new Thickness(5),
            Cursor = System.Windows.Input.Cursors.Hand
        };

        closeButton.Click += (s, e) =>
        {
            _notificationPanel.Children.Remove(notification);
        };

        stackPanel.Children.Add(titleText);
        stackPanel.Children.Add(messageText);
        stackPanel.Children.Add(closeButton);
        notification.Child = stackPanel;

        _notificationPanel.Children.Add(notification);

        // Автоматическое закрытие
        var duration = GetDuration(type);
        if (duration > 0)
        {
            var timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(duration)
            };
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                if (_notificationPanel.Children.Contains(notification))
                {
                    _notificationPanel.Children.Remove(notification);
                }
            };
            timer.Start();
        }
    }

    private Brush GetBackgroundColor(NotificationType type)
    {
        return type switch
        {
            NotificationType.Critical => new SolidColorBrush(Color.FromRgb(244, 67, 54)), // Red
            NotificationType.Warning => new SolidColorBrush(Color.FromRgb(255, 152, 0)), // Orange
            NotificationType.Info => new SolidColorBrush(Color.FromRgb(33, 150, 243)), // Blue
            _ => new SolidColorBrush(Colors.Gray)
        };
    }

    private string GetIcon(NotificationType type)
    {
        return type switch
        {
            NotificationType.Critical => "❌",
            NotificationType.Warning => "⚠️",
            NotificationType.Info => "ℹ️",
            _ => "ℹ️"
        };
    }

    private int GetDuration(NotificationType type)
    {
        return type switch
        {
            NotificationType.Critical => 10,
            NotificationType.Warning => 7,
            NotificationType.Info => 5,
            _ => 5
        };
    }
}

public enum NotificationType
{
    Critical,
    Warning,
    Info
}

