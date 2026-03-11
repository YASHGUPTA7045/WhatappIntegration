namespace Messaging.Domain.Entities;

public class MessageStatus
{
    public Guid Id { get; set; }
    public Guid MessageId { get; set; }
    public required string Status { get; set; } // Delivered, Read, Failed
    public DateTime Timestamp { get; set; }

    public Message Message { get; set; } = null!;
}
