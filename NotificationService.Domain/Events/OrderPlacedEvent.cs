using WebStore.SharedKernel;

namespace NotificationService.Domain.Events;

public sealed record OrderPlacedEvent(
    Guid OrderId,
    string CustomerEmail,
    string CustomerName,
    decimal Total
) : IDomainEvent
{
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}