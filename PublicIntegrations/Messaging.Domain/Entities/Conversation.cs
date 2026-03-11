using Messaging.Domain.Enums;

namespace Messaging.Domain.Entities;

public class Conversation
{
    public Guid Id { get; set; }
    public Guid? OrganizationId { get; set; }
    public Guid ContactId { get; set; }
    public ChannelType Channel { get; set; }
    public DateTime LastActivityAt { get; set; }
    public DateTime CreatedAt { get; set; }

    public Organization? Organization { get; set; }
    public Contact Contact { get; set; } = null!;
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}
