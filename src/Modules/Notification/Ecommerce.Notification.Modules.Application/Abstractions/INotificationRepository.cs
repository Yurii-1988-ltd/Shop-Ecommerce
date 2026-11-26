


namespace Ecommerce.Notification.Modules.Application.Abstractions;

public interface INotificationRepository
{
    Task AddAsync(Domain.Entities.Notification notification, CancellationToken cancellationToken = default);
 
    Task<Domain.Entities.Notification?> GetByRelatedEntityAsync(
    Guid relatedEntityId,
    string relatedEntityType,
    string recipient,
    CancellationToken cancellationToken = default);
}
