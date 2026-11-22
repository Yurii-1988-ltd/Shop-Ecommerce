namespace Ecommerce.Admin.Notifications;

using Microsoft.AspNetCore.SignalR;


public sealed record OrderCreatedAlertDto(
    Guid OrderId,
    string OrderNumber,
    string CustomerEmail,
    decimal TotalAmount,
    string Currency,
    int ItemsCount,
    DateTime CreatedAtUtc);

public interface IAdminNotificationClient
{
    Task ReceiveNewOrder(OrderCreatedAlertDto notification);
}

public sealed class AdminNotificationHub : Hub<IAdminNotificationClient>;