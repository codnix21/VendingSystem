using VendingSystem.API.Models;

namespace VendingSystem.API.Services;

public interface INotificationService
{
    Task<List<Notification>> GetUserNotificationsAsync(int userId);
    Task<Notification> CreateNotificationAsync(Notification notification);
    Task MarkAsReadAsync(int notificationId);
}

