namespace Messaging.Domain.Entities;

public class Contact
{
    public Guid Id { get; set; }
    public Guid? OrganizationId { get; set; }
    public required string PhoneNumber { get; set; }
    public string? Name { get; set; }
    public DateTime CreatedAt { get; set; }
    public int UnreadCount { get; set; } = 0;
    public DateTime LastActivityAt { get; set; } = DateTime.UtcNow;

    public Organization? Organization { get; set; }
}
