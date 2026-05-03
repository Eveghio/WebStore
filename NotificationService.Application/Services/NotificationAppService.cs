using NotificationService.Application.DTOs;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;
using NotificationService.Domain.Interfaces;
using WebStore.SharedKernel;

namespace NotificationService.Application.Services;

public sealed class NotificationAppService
{
    private readonly INotificationRepository _repo;
    private readonly INotificationSender _emailSender;
    private readonly IUnitOfWork _uow;

    public NotificationAppService(
        INotificationRepository repo,
        INotificationSender emailSender,
        IUnitOfWork uow)
    {
        _repo = repo;
        _emailSender = emailSender;
        _uow = uow;
    }

    public async Task SendAsync(
        string recipient,
        string subject,
        string body,
        NotificationChannel channel = NotificationChannel.Email,
        CancellationToken ct = default)
    {
        var notification = Notification.Create(recipient, subject, body, channel);
        await _repo.AddAsync(notification, ct);
        await _uow.SaveChangesAsync(ct);

        var success = await _emailSender.SendAsync(notification, ct);
        var log = NotificationLog.Create(
            notification.Id,
            success ? "Sent successfully" : "Send failed",
            success);

        if (success) notification.MarkSent();
        else notification.MarkFailed("Sender returned failure");

        await _repo.AddLogAsync(log, ct);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<NotificationDto>> GetPendingAsync(CancellationToken ct = default)
    {
        var list = await _repo.GetByStatusAsync(NotificationStatus.Pending, ct);
        return list.Select(Map).ToList();
    }

    private static NotificationDto Map(Domain.Entities.Notification n) => new(
        n.Id, n.Recipient, n.Subject, n.Channel, n.Status, n.CreatedAt, n.SentAt, n.ErrorMessage);
}