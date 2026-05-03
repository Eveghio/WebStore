using NotificationService.Domain.Entities;

namespace NotificationService.Domain.Interfaces;

public interface INotificationSender
{
    Task<bool> SendAsync(Notification notification, CancellationToken ct = default);
}