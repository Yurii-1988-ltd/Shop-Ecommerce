
using Ecommerce.Domain.Domain;

namespace Ecommerce.Notification.Modules.Domain.Errors;

public static class NotificationErrors
{
    public static Error InvalidRecipient => new(
        "Notification.InvalidRecipient",
        "Invalid or empty email recipient specified",
        ErrorType.Validation);

    public static Error SendFailed => new(
        "Notification.SendFailed",
        "Failed to send the email via the mail provider.",
        ErrorType.Problem);

    public static Error ProviderError(string details) => new(
        "Notification.ProviderError",
        $"The email provider returned an error: {details}",
        ErrorType.Problem);

    public static Error AlreadySent => new(
        "Notification.AlreadySent",
        "Email already sent",
        ErrorType.Validation);

    public static Error EmptyRecipient => new(
        "Notification.EmptyRecipient",
        "Recipient cannot be empty",
        ErrorType.Validation);

    public static Error EmptySubject => new(
        "Notification.EmptySubject",
        "Subject cannot be empty",
        ErrorType.Validation);

    public static Error EmptyBody => new(
        "Notification.EmptyBody",
        "Body cannot be empty",
        ErrorType.Validation);

    public static Error InvalidRelatedEntityId => new(
        "Notification.InvalidRelatedEntityId",
        "Invalid related entity ID specified",
        ErrorType.Validation);

    public static Error InvalidRelatedEntityType => new(
        "Notification.InvalidRelatedEntityType",
        "Related entity type is required when related entity ID is specified",
        ErrorType.Validation);

    public static Error InvalidStatusForRetry => new(
        "Notification.InvalidStatusForRetry",
        "Only failed notifications can be retried",
        ErrorType.Validation);
}
