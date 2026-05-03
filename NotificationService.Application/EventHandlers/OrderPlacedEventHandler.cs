using NotificationService.Application.Services;
using NotificationService.Domain.Enums;
using NotificationService.Domain.Events;

namespace NotificationService.Application.EventHandlers;

public sealed class OrderPlacedEventHandler
{
    private readonly NotificationAppService _notificationService;

    public OrderPlacedEventHandler(NotificationAppService notificationService)
        => _notificationService = notificationService;

    public async Task HandleAsync(OrderPlacedEvent @event, CancellationToken ct = default)
    {
        var subject = $"Order #{@event.OrderId} confirmed — thank you!";
        var body = $"Hi {@event.CustomerName}, your order of {@event.Total:C} has been placed.";

        await _notificationService.SendAsync(
            @event.CustomerEmail, subject, body, NotificationChannel.Email, ct);
    }
}