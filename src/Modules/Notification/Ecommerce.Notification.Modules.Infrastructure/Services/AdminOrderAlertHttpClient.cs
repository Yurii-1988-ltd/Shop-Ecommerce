

using System.Net.Http.Json;
namespace Ecommerce.Notification.Modules.Infrastructure.Services;


internal sealed class AdminOrderAlertHttpClient(
    HttpClient httpClient,
    ILogger<AdminOrderAlertHttpClient> logger)
    : IAdminOrderAlertSender
{
    public async Task SendNewOrderAsync(
        AdminNewOrderAlertRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await httpClient.PostAsJsonAsync(
                "/internal/notifications/new-order",
                request,
                cancellationToken);

            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Failed to push new order alert for OrderId {OrderId} to Admin",
                request.OrderId);

            throw;
        }
    }
}
