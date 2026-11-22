



using System.Linq;

namespace Ecommerce.Notification.Modules.Infrastructure.Repositories;

internal sealed class NotificationRepository(
    NotificationsContext context) : INotificationRepository
{
    public async Task AddAsync(
        Domain.Entities.Notification notification,
        CancellationToken cancellationToken = default)
    {
        await context.Notifications.AddAsync(
            notification,
            cancellationToken);
    }

    public Task<bool> ExistsAsync(Guid relatedEntityId, string relatedEntityType, string recipient, CancellationToken cancellationToken = default)
    {
        return context.Notifications.AnyAsync(notification =>
                                            notification.RelatedEntityId == relatedEntityId
                                            && notification.RelatedEntityType == relatedEntityType
                                            && notification.Recipient == recipient,
                                            cancellationToken);
    }

    public async Task<Domain.Entities.Notification?> GetByRelatedEntityAsync(Guid relatedEntityId, string relatedEntityType, string recipient, CancellationToken cancellationToken = default)
    {
        return await context.Notifications.SingleOrDefaultAsync(notification =>
                                            notification.RelatedEntityId == relatedEntityId
                                            && notification.RelatedEntityType == relatedEntityType
                                            && notification.Recipient == recipient,
                                            cancellationToken);

    }
}