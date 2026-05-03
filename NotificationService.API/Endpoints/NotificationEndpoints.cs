using NotificationService.Application.Services;

namespace NotificationService.API.Endpoints;

public static class NotificationEndpoints
{
    public static void MapNotificationEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/notifications")
                       .WithTags("Notifications");

        group.MapGet("/pending", async (NotificationAppService svc, CancellationToken ct) =>
        {
            var result = await svc.GetPendingAsync(ct);
            return Results.Ok(result);
        })
        .WithName("GetPendingNotifications")
        .Produces(200);

        group.MapGet("/{id:guid}", async (
            Guid id,
            NotificationService.Domain.Interfaces.INotificationRepository repo,
            CancellationToken ct) =>
        {
            var notification = await repo.GetByIdAsync(id, ct);
            return notification is null ? Results.NotFound() : Results.Ok(notification);
        })
        .WithName("GetNotificationById")
        .Produces(200)
        .Produces(404);
    }
}