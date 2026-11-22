
namespace Ecommerce.Notification.Modules.Application.Services;

public sealed record AdminNewOrderAlertRequest(
    Guid OrderId,
    string OrderNumber,
    string CustomerEmail,
    decimal TotalAmount,
    string Currency,
    int ItemsCount,
    DateTime CreatedAtUtc);

public interface IAdminOrderAlertSender
{
    Task SendNewOrderAsync(
        AdminNewOrderAlertRequest request,
        CancellationToken cancellationToken = default);
}
