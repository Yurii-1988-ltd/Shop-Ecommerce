using Microsoft.AspNetCore.SignalR;

namespace Ecommerce.Admin.Notifications;

public static class AdminNotificationEndpoints
{
    public static IEndpointRouteBuilder MapAdminNotificationEndpoints(
        this IEndpointRouteBuilder app)
    {
        app.MapPost("/internal/notifications/new-order", async (
            OrderCreatedAlertDto notification,
            IHubContext<AdminNotificationHub, IAdminNotificationClient> hubContext,
            CancellationToken cancellationToken) =>
        {
            await hubContext.Clients.All.ReceiveNewOrder(notification);
            return Results.Accepted();
        });

        return app;
    }
}