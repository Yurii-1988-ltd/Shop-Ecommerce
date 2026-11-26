
using Ecommerce.Domain.Domain;
using Ecommerce.Notification.Modules.Domain.Enums;
using Ecommerce.Notification.Modules.Domain.Errors;
using System.Net.Mail;

namespace Ecommerce.Notification.Modules.Domain.Entities;

public sealed class Notification : Entity
{
    public string Recipient { get; private set; } = default!;
    public string Subject { get; private set; } = default!;
    public string Body { get; private set; } = default!;

    public Guid? RelatedEntityId { get; private set; }
    public string? RelatedEntityType { get; private set; }

    public NotificationStatus Status { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? SentAtUtc { get; private set; }

    public string? ErrorCode { get; private set; }
    public string? ErrorDescription { get; private set; }

    private Notification() { }

    private Notification(
        string recipient,
        string subject,
        string body)
    {
        Id = Guid.NewGuid();

        Recipient = recipient;
        Subject = subject;
        Body = body;

        Status = NotificationStatus.Pending;
        CreatedAtUtc = DateTime.UtcNow;
    }

    #region Factory method

    public static Result<Notification> Create(
        string recipient,
        string subject,
        string body,
        Guid? relatedEntityId = null,
        string? relatedEntityType = null)
    {
        if (string.IsNullOrWhiteSpace(recipient))
            return NotificationErrors.EmptyRecipient;
        try
        {
            _ = new System.Net.Mail.MailAddress(recipient);
        }catch(FormatException)
        {
            return NotificationErrors.InvalidRecipient;
        }

        if (string.IsNullOrWhiteSpace(subject))
            return NotificationErrors.EmptySubject;

        if (string.IsNullOrWhiteSpace(body))
            return NotificationErrors.EmptyBody;

        if (relatedEntityId == Guid.Empty)
            return NotificationErrors.InvalidRelatedEntityId;

        if (relatedEntityId.HasValue &&
            string.IsNullOrWhiteSpace(relatedEntityType))
        {
            return NotificationErrors.InvalidRelatedEntityType;
        }

        if (!relatedEntityId.HasValue &&
            !string.IsNullOrWhiteSpace(relatedEntityType))
        {
            return NotificationErrors.InvalidRelatedEntityType;
        }

        var notification = new Notification(
            recipient.Trim(),
            subject.Trim(),
            body)
        {
            RelatedEntityId = relatedEntityId,
            RelatedEntityType = relatedEntityType?.Trim()
        };

        return notification;
    }

    #endregion

    #region Status transitions

    public Result MarkAsSent()
    {
        if (Status == NotificationStatus.Sent)
            return NotificationErrors.AlreadySent;

        Status = NotificationStatus.Sent;

        SentAtUtc = DateTime.UtcNow;

        ErrorCode = null;
        ErrorDescription = null;

        return Result.Success();
    }

    public Result MarkAsFailed(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        if (Status == NotificationStatus.Sent)
            return NotificationErrors.AlreadySent;

        Status = NotificationStatus.Failed;

        ErrorCode = error.Code;
        ErrorDescription = error.Description;

        return Result.Success();
    }

    public Result ResetForRetry()
    {
        if (Status == NotificationStatus.Sent)
            return NotificationErrors.AlreadySent;

        if (Status != NotificationStatus.Failed)
            return NotificationErrors.InvalidStatusForRetry;

        Status = NotificationStatus.Pending;

        ErrorCode = null;
        ErrorDescription = null;

        return Result.Success();
    }

    #endregion
}
