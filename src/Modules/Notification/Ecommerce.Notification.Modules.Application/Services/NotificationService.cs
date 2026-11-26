
using Ecommerce.Application.Abstractions;
using Ecommerce.Domain.Domain;
using Ecommerce.Notification.Modules.Application.Abstractions;
using Ecommerce.Notification.Modules.Application.Models;
using Ecommerce.Notification.Modules.Domain.Enums;
using Ecommerce.Shared.Contracts.IntegrationEvent;
using Microsoft.Extensions.Logging;

namespace Ecommerce.Notification.Modules.Application.Services;

public sealed class NotificationService(
    INotificationRepository repository,
    INotificationUnitOfWork unitOfWork,
    IEmailSender emailSender,
    IEmailTemplateRenderer templateRenderer,
    IAdminOrderAlertSender adminOrderAlertSender,
    ILogger<NotificationService> logger)
    : INotificationService
{
    public async Task<Result> SendOrderCreatedAsync(
        OrderCreatedIntegrationEvent message,
        CancellationToken cancellationToken = default)
    {
        var recipient = message.CustomerEmail?.Trim()
            .ToLower()
            ?? string.Empty;

        var notification = await repository.GetByRelatedEntityAsync(
            message.OrderId,
            "Order",
            recipient,
            cancellationToken);

        Result emailResult = Result.Success();

        // 1. Проверяем состояние Email-уведомления.
        if (notification?.Status == NotificationStatus.Sent)
        {
            logger.LogInformation(
                "Email notification for order {OrderId} was already sent.",
                message.OrderId);
        }
        else
        {
            // 2. Создаём уведомление, если его ещё нет.
            if (notification is null)
            {
                var subject =
                    $"Your order #{message.OrderNumber} has been accepted!";

                var emailItems = message.Items
                    .Select(item => new OrderCreatedEmailItemModel(
                        ProductName: item.ProductName,
                        Sku: item.Sku,
                        UnitPrice: item.UnitPrice,
                        Quantity: item.Quantity,
                        LineTotal: item.UnitPrice * item.Quantity))
                    .ToList();

                var emailModel = new OrderCreatedEmailModel(
                    OrderNumber: message.OrderNumber,
                    TotalAmount: message.TotalAmount,
                    Currency: message.Currency,
                    Items: emailItems);

                var templateResult = await templateRenderer.RenderAsync(
                    "OrderCreated",
                    emailModel,
                    cancellationToken);

                if (templateResult.IsFailure)
                {
                    logger.LogError(
                        "Failed to render email template for order {OrderNumber}: {Error}",
                        message.OrderNumber,
                        templateResult.Error.Description);

                    emailResult = Result.Failure(templateResult.Error);
                }
                else
                {
                    var notificationResult =
                        Domain.Entities.Notification.Create(
                            recipient,
                            subject,
                            templateResult.Value,
                            message.OrderId,
                            "Order");

                    if (notificationResult.IsFailure)
                    {
                        emailResult = Result.Failure(
                            notificationResult.Error);
                    }
                    else
                    {
                        notification = notificationResult.Value;

                        await repository.AddAsync(
                            notification,
                            cancellationToken);

                        await unitOfWork.SaveChangesAsync(
                            cancellationToken);
                    }
                }
            }

            // 3. Отправляем Email, если подготовка прошла успешно.
            if (notification is not null &&
                emailResult.IsSuccess)
            {
                // Возвращаем Failed в Pending перед повторной отправкой.
                if (notification.Status == NotificationStatus.Failed)
                {
                    var retryResult = notification.ResetForRetry();

                    if (retryResult.IsFailure)
                    {
                        emailResult = Result.Failure(
                            retryResult.Error);
                    }
                    else
                    {
                        await unitOfWork.SaveChangesAsync(
                            cancellationToken);
                    }
                }

                if (emailResult.IsSuccess)
                {
                    var sendResult = await emailSender.SendAsync(
                        notification.Recipient,
                        notification.Subject,
                        notification.Body,
                        cancellationToken);

                    if (sendResult.IsFailure)
                    {
                        logger.LogError(
                            "Failed to send email for order {OrderNumber}: {Error}",
                            message.OrderNumber,
                            sendResult.Error.Description);

                        var failedResult =
                            notification.MarkAsFailed(sendResult.Error);

                        if (failedResult.IsFailure)
                        {
                            emailResult = Result.Failure(
                                failedResult.Error);
                        }
                        else
                        {
                            await unitOfWork.SaveChangesAsync(
                                cancellationToken);

                            emailResult = Result.Failure(
                                sendResult.Error);
                        }
                    }
                    else
                    {
                        var sentResult = notification.MarkAsSent();

                        if (sentResult.IsFailure)
                        {
                            emailResult = Result.Failure(
                                sentResult.Error);
                        }
                        else
                        {
                            await unitOfWork.SaveChangesAsync(
                                cancellationToken);

                            logger.LogInformation(
                                "Email notification for order {OrderNumber} sent to {Recipient}",
                                message.OrderNumber,
                                notification.Recipient);
                        }
                    }
                }
            }
        }

        // 4. Отправляем уведомление Admin независимо от результата Email.
        var adminAlertRequest = new AdminNewOrderAlertRequest(
            OrderId: message.OrderId,
            OrderNumber: message.OrderNumber,
            CustomerEmail: recipient,
            TotalAmount: message.TotalAmount,
            Currency: message.Currency,
            ItemsCount: message.Items.Count,
            CreatedAtUtc: message.CreatedAtUtc);

        await adminOrderAlertSender.SendNewOrderAsync(
            adminAlertRequest,
            cancellationToken);

        logger.LogInformation(
            "Order notification processing completed for order {OrderNumber}",
            message.OrderNumber);

        return emailResult;
    }
}
