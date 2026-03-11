using Messaging.Core;

namespace Messaging.WhatsApp;

public class WhatsAppProvider : IMessageProvider
{
    private readonly WhatsAppApiClient _apiClient;

    public WhatsAppProvider(WhatsAppApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public string ProviderName => "WhatsApp";

    public async Task<string> SendMessageAsync(ProviderConfig config, string to, string messageText, CancellationToken cancellationToken = default)
    {
        return await _apiClient.SendMessageAsync(config, to, messageText, cancellationToken);
    }

    public async Task<string> UploadMediaAsync(ProviderConfig config, byte[] fileBytes, string mimeType, string fileName, CancellationToken cancellationToken = default)
    {
        return await _apiClient.UploadMediaAsync(config, fileBytes, mimeType, fileName, cancellationToken);
    }

    public async Task<string> SendMediaMessageAsync(ProviderConfig config, string to, string mediaId, string type, CancellationToken cancellationToken = default)
    {
        return await _apiClient.SendMediaMessageAsync(config, to, mediaId, type, cancellationToken);
    }

    public async Task<string> SendTemplateMessageAsync(ProviderConfig config, string to, string templateName, string languageCode = "en_US", CancellationToken cancellationToken = default)
    {
        return await _apiClient.SendTemplateMessageAsync(config, to, templateName, languageCode, cancellationToken);
    }

    public async Task<string> GetTemplatesAsync(ProviderConfig config, CancellationToken cancellationToken = default)
    {
        return await _apiClient.GetTemplatesAsync(config, cancellationToken);
    }
}
