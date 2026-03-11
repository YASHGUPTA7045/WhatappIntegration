namespace Messaging.Core;

public class ProviderConfig
{
    public string AccessToken { get; set; } = string.Empty;
    public string PhoneNumberId { get; set; } = string.Empty;
    public string WabaId { get; set; } = string.Empty;
}

public interface IMessageProvider
{
    string ProviderName { get; }
    Task<string> SendMessageAsync(ProviderConfig config, string to, string messageText, CancellationToken cancellationToken = default);
    Task<string> UploadMediaAsync(ProviderConfig config, byte[] fileBytes, string mimeType, string fileName, CancellationToken cancellationToken = default);
    Task<string> SendMediaMessageAsync(ProviderConfig config, string to, string mediaId, string type, CancellationToken cancellationToken = default);
    Task<string> SendTemplateMessageAsync(ProviderConfig config, string to, string templateName, string languageCode = "en_US", CancellationToken cancellationToken = default);
    Task<string> GetTemplatesAsync(ProviderConfig config, CancellationToken cancellationToken = default);
}
