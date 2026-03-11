using Messaging.Core.Events;

namespace Messaging.Core;

public interface IMessageEventPublisher
{
    Task PublishMessageReceivedAsync(MessageReceivedEvent messageEvent, CancellationToken cancellationToken = default);
}
