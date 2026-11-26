
using Ecommerce.Notification.Modules.Application.Abstractions;
using Ecommerce.Shared.Contracts.IntegrationEvent;
using MassTransit;

namespace Ecommerce.Notification.Modules.Infrastructure.Consumers;

public sealed class OrderCreatedIntegrationEventConsumer(
    INotificationService notificationService,
    ILogger<OrderCreatedIntegrationEventConsumer> logger)
    : IConsumer<OrderCreatedIntegrationEvent>
{
    public async Task Consume(
        ConsumeContext<OrderCreatedIntegrationEvent> context)
    {
        var message = context.Message;

        logger.LogInformation(
            "Processing order {OrderId}, CustomerId {CustomerId}",
            message.OrderId,
            message.CustomerId);

        var result = await notificationService.SendOrderCreatedAsync(
            message,
            context.CancellationToken);

        if (result.IsFailure)
        {
            logger.LogError(
                "Failed to process notification for order {OrderId}. Error: {Error}",
                message.OrderId,
                result.Error.Description);

            throw new InvalidOperationException(
                $"Notification processing failed for order {message.OrderId}: " +
                result.Error.Description);
        }

        logger.LogInformation(
            "Notification for order {OrderId} processed successfully",
            message.OrderId);
    }
}
