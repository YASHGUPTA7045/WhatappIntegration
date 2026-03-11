using Messaging.Domain.Enums;

namespace Messaging.Domain.Entities;

public class Message
{
    public Guid Id { get; set; }
    public Guid? OrganizationId { get; set; }
    public Guid ConversationId { get; set; }
    public required string ProviderMessageId { get; set; }
    public string? Text { get; set; }
    public string? MessageType { get; set; }
    public string Direction { get; set; } = "Incoming"; // "Incoming" or "Outgoing"
    public string Status { get; set; } = "Received"; // "Sent", "Delivered", "Read", "Received"
    public string? RawPayload { get; set; }
    
    // Media support
    public string? MediaUrl { get; set; }
    public string? MediaType { get; set; }
    public string? MediaMimeType { get; set; }
    
    // Deletion support
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; }

    public DateTime Timestamp { get; set; }
    public DateTime CreatedAt { get; set; }

    public Organization? Organization { get; set; }
    public Conversation Conversation { get; set; } = null!;
    public ICollection<MessageStatus> Statuses { get; set; } = new List<MessageStatus>();
}
