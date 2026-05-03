using WebStore.SharedKernel;

namespace NotificationService.Domain.Events;

public sealed record UserRegisteredEvent(
    Guid UserId,
    string Email,
    string FullName
) : IDomainEvent
{
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}