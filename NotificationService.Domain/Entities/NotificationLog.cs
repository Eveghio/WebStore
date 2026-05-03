using WebStore.SharedKernel;

namespace NotificationService.Domain.Entities;

public class NotificationLog : BaseEntity
{
    public Guid NotificationId { get; private set; }
    public string Message { get; private set; } = default!;
    public bool Success { get; private set; }

    private NotificationLog() { }

    public static NotificationLog Create(Guid notificationId, string message, bool success)
        => new() { NotificationId = notificationId, Message = message, Success = success };
}