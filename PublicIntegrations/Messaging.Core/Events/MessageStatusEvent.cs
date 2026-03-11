namespace Messaging.Core.Events;

public class MessageStatusEvent
{
    public required string MessageId { get; set; } // wamid of the original message
    public required string Status { get; set; } // sent, delivered, read, failed
    public required string RecipientId { get; set; } // Phone number of the recipient
    public required string PhoneNumberId { get; set; } // Identifies the organization
    public DateTime Timestamp { get; set; }
}
