namespace Messaging.Core;

public interface IMessageParser
{
    Task<(IEnumerable<Events.MessageReceivedEvent> Messages, IEnumerable<Events.MessageStatusEvent> Statuses)> ParseWebhookPayloadAsync(string payload, CancellationToken cancellationToken = default);
}
