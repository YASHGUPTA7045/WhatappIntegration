namespace Messaging.Core;

public interface IWebhookHandler
{
    Task HandleWebhookAsync(string payload, IDictionary<string, string> queryParams, CancellationToken cancellationToken = default);
    bool VerifyWebhook(IDictionary<string, string> queryParams, out string challengeResponse);
}
