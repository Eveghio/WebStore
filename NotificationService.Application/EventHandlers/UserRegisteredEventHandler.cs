using NotificationService.Application.Services;
using NotificationService.Domain.Enums;
using NotificationService.Domain.Events;

namespace NotificationService.Application.EventHandlers;

public sealed class UserRegisteredEventHandler
{
    private readonly NotificationAppService _notificationService;

    public UserRegisteredEventHandler(NotificationAppService notificationService)
        => _notificationService = notificationService;

    public async Task HandleAsync(UserRegisteredEvent @event, CancellationToken ct = default)
    {
        var subject = "Welcome to WebStore!";
        var body = $"Hi {@event.FullName}, your account is ready. Start shopping!";

        await _notificationService.SendAsync(
            @event.Email, subject, body, NotificationChannel.Email, ct);
    }
}