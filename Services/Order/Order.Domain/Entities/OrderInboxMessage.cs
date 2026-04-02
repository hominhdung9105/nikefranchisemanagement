namespace Order.Domain.Entities;

public class OrderInboxMessage
{
    public Guid MessageId { get; set; }
    public string Type { get; set; } = string.Empty;
    public Guid AggregateId { get; set; }
    public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
}
