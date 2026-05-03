using NotificationService.Domain.Enums;

namespace NotificationService.Application.DTOs;

public record NotificationDto(
    Guid Id,
    string Recipient,
    string Subject,
    NotificationChannel Channel,
    NotificationStatus Status,
    DateTime CreatedAt,
    DateTime? SentAt,
    string? ErrorMessage
);