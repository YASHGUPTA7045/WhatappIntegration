namespace Messaging.Core.Events;

public class MessageReceivedEvent
{
    public required string MessageId { get; set; }
    public required string SenderPhone { get; set; }
    public required string SenderName { get; set; }
    public required string MessageText { get; set; }
    public required string ChannelType { get; set; }
    public required string PhoneNumberId { get; set; }
    public string? MediaType { get; set; }
    public string? MediaUrl { get; set; }
    public required string RawPayload { get; set; }
    public DateTime Timestamp { get; set; }
}
