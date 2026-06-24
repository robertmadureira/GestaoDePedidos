namespace OrderManagement.Domain.Entities;

public class OutboxMessage
{
    public Guid Id { get; private set; }
    public string Type { get; private set; } = string.Empty;
    public string Payload { get; private set; } = string.Empty;
    public string Status { get; private set; } = "pending"; // pending | sent | failed
    public string? IdempotencyKey { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ProcessedAt { get; private set; }

    // Required for EF Core
    private OutboxMessage() { }

    public OutboxMessage(Guid id, string type, string payload, string? idempotencyKey = null)
    {
        Id = id;
        Type = type;
        Payload = payload;
        Status = "pending";
        IdempotencyKey = idempotencyKey;
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkAsSent()
    {
        Status = "sent";
        ProcessedAt = DateTime.UtcNow;
    }

    public void MarkAsFailed()
    {
        Status = "failed";
        ProcessedAt = DateTime.UtcNow;
    }
}
