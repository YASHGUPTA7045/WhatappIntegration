namespace Messaging.Core;

public interface IMessageSender
{
    Task SendAsync(string to, string messageText, string channelType, CancellationToken cancellationToken = default);
}
