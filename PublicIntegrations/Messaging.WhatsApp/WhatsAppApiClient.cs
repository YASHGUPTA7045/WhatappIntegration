using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Messaging.WhatsApp;

public class WhatsAppApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<WhatsAppApiClient> _logger;

    public WhatsAppApiClient(HttpClient httpClient, ILogger<WhatsAppApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<string> SendMessageAsync(Messaging.Core.ProviderConfig config, string to, string messageText, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(config.PhoneNumberId) || string.IsNullOrEmpty(config.AccessToken))
        {
            _logger.LogError("WhatsApp credentials are missing. Cannot send message.");
            return string.Empty;
        }

        var endpoint = $"https://graph.facebook.com/v22.0/{config.PhoneNumberId}/messages";
        
        var payload = new
        {
            messaging_product = "whatsapp",
            to = to,
            type = "text",
            text = new { body = messageText }
        };

        var json = JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", config.AccessToken);

        _logger.LogInformation("Sending WhatsApp message to {PhoneNumber}", to);

        var response = await _httpClient.PostAsync(endpoint, content, cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (response.IsSuccessStatusCode)
        {
            _logger.LogInformation("Successfully sent WhatsApp message. Graph API Response: {Response}", responseBody);
        }
        else
        {
            _logger.LogError("Failed to send WhatsApp message. Status: {StatusCode}, Response: {Response}", response.StatusCode, responseBody);
        }
        
        return responseBody;
    }

    public async Task<string> UploadMediaAsync(Messaging.Core.ProviderConfig config, byte[] fileBytes, string mimeType, string fileName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(config.PhoneNumberId) || string.IsNullOrEmpty(config.AccessToken))
            return string.Empty;

        var endpoint = $"https://graph.facebook.com/v22.0/{config.PhoneNumberId}/media";

        using var content = new MultipartFormDataContent();
        content.Add(new StringContent("whatsapp"), "messaging_product");
        
        var fileContent = new ByteArrayContent(fileBytes);
        fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse(mimeType);
        content.Add(fileContent, "file", fileName);

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", config.AccessToken);
        
        var response = await _httpClient.PostAsync(endpoint, content, cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
        
        if (response.IsSuccessStatusCode)
        {
            var json = JsonDocument.Parse(responseBody);
            if (json.RootElement.TryGetProperty("id", out var idElement))
                return idElement.GetString() ?? string.Empty;
        }
        else
        {
            _logger.LogError("Failed to upload media. Status: {StatusCode}, Response: {Response}", response.StatusCode, responseBody);
        }

        return string.Empty;
    }

    public async Task<string> SendMediaMessageAsync(Messaging.Core.ProviderConfig config, string to, string mediaId, string type, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(config.PhoneNumberId) || string.IsNullOrEmpty(config.AccessToken))
            return string.Empty;

        var endpoint = $"https://graph.facebook.com/v22.0/{config.PhoneNumberId}/messages";
        
        var payload = new Dictionary<string, object>
        {
            { "messaging_product", "whatsapp" },
            { "to", to },
            { "type", type }
        };

        payload.Add(type, new { id = mediaId });

        var json = JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", config.AccessToken);

        var response = await _httpClient.PostAsync(endpoint, content, cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (response.IsSuccessStatusCode)
        {
            _logger.LogInformation("Successfully sent WhatsApp {Type} message. Graph API Response: {Response}", type, responseBody);
        }
        else
        {
            _logger.LogError("Failed to send WhatsApp {Type} message. Status: {StatusCode}, Response: {Response}", type, response.StatusCode, responseBody);
        }
        
        return responseBody;
    }

    public async Task<string> SendTemplateMessageAsync(Messaging.Core.ProviderConfig config, string to, string templateName, string languageCode = "en_US", CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(config.PhoneNumberId) || string.IsNullOrEmpty(config.AccessToken))
            return string.Empty;

        var endpoint = $"https://graph.facebook.com/v22.0/{config.PhoneNumberId}/messages";
        
        var payload = new
        {
            messaging_product = "whatsapp",
            to = to,
            type = "template",
            template = new
            {
                name = templateName,
                language = new { code = languageCode },
                components = templateName == "good_afternoon_test" ? new[] 
                {
                    new
                    {
                        type = "header",
                        parameters = new[]
                        {
                            new
                            {
                                type = "image",
                                image = new { link = "https://www.w3.org/html/logo/downloads/HTML5_Logo_512.png" }
                            }
                        }
                    }
                } : null
            }
        };

        var json = JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", config.AccessToken);

        var response = await _httpClient.PostAsync(endpoint, content, cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (response.IsSuccessStatusCode)
        {
            _logger.LogInformation("Successfully sent WhatsApp template message. Graph API Response: {Response}", responseBody);
        }
        else
        {
            _logger.LogError("Failed to send WhatsApp template message. Status: {StatusCode}, Response: {Response}", response.StatusCode, responseBody);
        }
        
        
        return responseBody;
    }

    public async Task<string> GetTemplatesAsync(Messaging.Core.ProviderConfig config, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(config.WabaId) || string.IsNullOrEmpty(config.AccessToken))
            return string.Empty;

        var endpoint = $"https://graph.facebook.com/v19.0/{config.WabaId}/message_templates";
        
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", config.AccessToken);

        var response = await _httpClient.GetAsync(endpoint, cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (response.IsSuccessStatusCode)
        {
            _logger.LogInformation("Successfully fetched WhatsApp message templates.");
        }
        else
        {
            _logger.LogError("Failed to fetch templates. Status: {StatusCode}, Response: {Response}", response.StatusCode, responseBody);
        }
        
        return responseBody;
    }
}
