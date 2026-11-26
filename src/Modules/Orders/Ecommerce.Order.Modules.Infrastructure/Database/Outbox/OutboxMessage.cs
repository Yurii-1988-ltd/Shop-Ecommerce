

using MongoDB.Bson.Serialization.Attributes;

namespace Ecommerce.Order.Modules.Infrastructure.Database.Outbox;

internal sealed class OutboxMessage
{
    [BsonId]
    public Guid Id { get; set; } = Guid.NewGuid();
    [BsonElement("eventType")]
    public string EventType { get; set; } = string.Empty;

    [BsonElement("payload")]
    public string Payload { get; set; } =  string.Empty;

    [BsonElement("createdAtUtc")]
    public DateTime CreatedAtUtc { get; set; } =  DateTime.UtcNow;

    [BsonElement("processedAtUtc")]
    [BsonIgnoreIfNull]
    public DateTime? ProcessAtUtc { get; set; }

    [BsonElement("retryCount")]
    public int RetryCount { get; set; }

    [BsonElement("lastError")]
    [BsonIgnoreIfNull]
    public string ? LastError { get; set; }
}
