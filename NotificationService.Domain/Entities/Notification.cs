using NotificationService.Domain.Enums;
using WebStore.SharedKernel;

namespace NotificationService.Domain.Entities;

public class Notification : BaseEntity
{
    public string Recipient { get; private set; } = default!;
    public string Subject { get; private set; } = default!;
    public string Body { get; private set; } = default!;
    public NotificationChannel Channel { get; private set; }
    public NotificationStatus Status { get; private set; } = NotificationStatus.Pending;
    public string? ErrorMessage { get; private set; }
    public DateTime? SentAt { get; private set; }

    private Notification() { }

    public static Notification Create(
        string recipient,
        string subject,
        string body,
        NotificationChannel channel)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(recipient);
        ArgumentException.ThrowIfNullOrWhiteSpace(subject);
        ArgumentException.ThrowIfNullOrWhiteSpace(body);

        return new Notification
        {
            Recipient = recipient,
            Subject = subject,
            Body = body,
            Channel = channel
        };
    }

    public void MarkSent()
    {
        Status = NotificationStatus.Sent;
        SentAt = DateTime.UtcNow;
        SetUpdated();
    }

    public void MarkFailed(string error)
    {
        Status = NotificationStatus.Failed;
        ErrorMessage = error;
        SetUpdated();
    }
}