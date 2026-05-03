using Microsoft.Extensions.Logging;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Interfaces;

namespace NotificationService.Infrastructure.Senders;

public sealed class EmailSender : INotificationSender
{
    private readonly ILogger<EmailSender> _logger;

    public EmailSender(ILogger<EmailSender> logger) => _logger = logger;

    public Task<bool> SendAsync(Notification notification, CancellationToken ct = default)
    {
        // TODO: replace with real SMTP call
        _logger.LogInformation(
            "[EMAIL] To: {Recipient} | Subject: {Subject}",
            notification.Recipient,
            notification.Subject);

        return Task.FromResult(true);
    }
}