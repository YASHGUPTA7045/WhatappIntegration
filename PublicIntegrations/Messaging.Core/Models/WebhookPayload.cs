namespace Messaging.Core.Models;

public class WebhookPayload
{
    public required string ProviderName { get; set; }
    public required string RawData { get; set; }
}
