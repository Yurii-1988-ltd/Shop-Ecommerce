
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

            if (!response.IsSuccessStatusCode)
            {
                var responseBody = await response.Content.ReadAsStringAsync(
                    cancellationToken);

                logger.LogError(
                    "Admin API returned HTTP {StatusCode} for order {OrderId}. Response: {Response}",
                    (int)response.StatusCode,
                    request.OrderId,
                    responseBody);
            }

            response.EnsureSuccessStatusCode();
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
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
