using Messaging.Application.Services;
using Messaging.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace WhatappDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MessagesController : ControllerBase
{
    private readonly MessageRepository _messageRepository;
    private readonly MessageSenderService _messageSenderService;
    private readonly ContactRepository _contactRepository;
    private readonly ConversationRepository _conversationRepository;
    private readonly IConfiguration _configuration;

    public MessagesController(
        MessageRepository messageRepository, 
        MessageSenderService messageSenderService,
        ContactRepository contactRepository,
        ConversationRepository conversationRepository,
        IConfiguration configuration)
    {
        _messageRepository = messageRepository;
        _messageSenderService = messageSenderService;
        _contactRepository = contactRepository;
        _conversationRepository = conversationRepository;
        _configuration = configuration;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllMessages()
    {
        var messages = await _messageRepository.GetAllAsync();
        return Ok(messages);
    }

    [HttpGet("{phoneNumber}")]
    public async Task<IActionResult> GetMessagesByPhone(string phoneNumber)
    {
        var normalizedPhone = Messaging.Core.Helpers.PhoneNormalizer.Normalize(phoneNumber);
        var messages = await _messageRepository.GetByPhoneNumberAsync(normalizedPhone);
        return Ok(messages);
    }

    [HttpPost("send")]
    public async Task<IActionResult> SendMessage([FromBody] SendMessageRequest request)
    {
        if (request.OrganizationId == Guid.Empty)
        {
            return BadRequest("Valid OrganizationId is required.");
        }
        if (string.IsNullOrEmpty(request.PhoneNumber) || string.IsNullOrEmpty(request.Message))
        {
            return BadRequest("Phone number and message are required.");
        }

        var normalizedPhone = Messaging.Core.Helpers.PhoneNormalizer.Normalize(request.PhoneNumber);
        string messageId;
        
        try
        {
            messageId = await _messageSenderService.SendTextMessageAsync(request.OrganizationId, normalizedPhone, request.Message);
        }
        catch (Messaging.Application.Exceptions.ConversationWindowExpiredException ex)
        {
            return BadRequest(new { error = "WINDOW_EXPIRED", message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message, code = "INVALID_OPERATION" });
        }
        
        // Ensure Sent Message is catalogued properly in CRM
        var contact = await _contactRepository.GetByPhoneNumberAsync(normalizedPhone);
        if (contact == null)
        {
            contact = new Messaging.Domain.Entities.Contact
            {
                Id = Guid.NewGuid(),
                PhoneNumber = normalizedPhone,
                Name = normalizedPhone, // Default name to phone number
                CreatedAt = DateTime.UtcNow,
                LastActivityAt = DateTime.UtcNow,
                UnreadCount = 0
            };
            await _contactRepository.AddAsync(contact);
        }

        var conversation = await _conversationRepository.GetActiveConversationAsync(contact.Id, Messaging.Domain.Enums.ChannelType.WhatsApp);
        if (conversation == null)
        {
            conversation = new Messaging.Domain.Entities.Conversation
            {
                Id = Guid.NewGuid(),
                ContactId = contact.Id,
                Channel = Messaging.Domain.Enums.ChannelType.WhatsApp,
                CreatedAt = DateTime.UtcNow,
                LastActivityAt = DateTime.UtcNow
            };
            await _conversationRepository.AddAsync(conversation);
        }

        var msg = new Messaging.Domain.Entities.Message
        {
            Id = Guid.NewGuid(),
            OrganizationId = request.OrganizationId,
            ConversationId = conversation.Id,
            ProviderMessageId = messageId, // Meta returns the WAid string!
            Text = request.Message,
            Direction = "Outgoing",
            Status = "Sent",
            Timestamp = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };
        await _messageRepository.AddAsync(msg);
        
        conversation.LastActivityAt = DateTime.UtcNow;
        await _conversationRepository.UpdateAsync(conversation);

        return Ok(new { Response = messageId, Status = "Message Sent to Provider" });
    }

    [HttpPost("send-template")]
    public async Task<IActionResult> SendTemplateMessage([FromBody] SendTemplateRequest request)
    {
        if (request.OrganizationId == Guid.Empty)
        {
            return BadRequest("Valid OrganizationId is required.");
        }
        if (string.IsNullOrEmpty(request.PhoneNumber) || string.IsNullOrEmpty(request.TemplateName))
        {
            return BadRequest("Phone number and template name are required.");
        }

        var normalizedPhone = Messaging.Core.Helpers.PhoneNormalizer.Normalize(request.PhoneNumber);
        var messageId = await _messageSenderService.SendTemplateMessageAsync(request.OrganizationId, normalizedPhone, request.TemplateName);
        
        // Ensure Sent Message is catalogued properly in CRM
        var contact = await _contactRepository.GetByPhoneNumberAsync(normalizedPhone);
        if (contact == null)
        {
            contact = new Messaging.Domain.Entities.Contact
            {
                Id = Guid.NewGuid(),
                PhoneNumber = normalizedPhone,
                Name = normalizedPhone,
                CreatedAt = DateTime.UtcNow, LastActivityAt = DateTime.UtcNow, UnreadCount = 0
            };
            await _contactRepository.AddAsync(contact);
        }

        var conversation = await _conversationRepository.GetActiveConversationAsync(contact.Id, Messaging.Domain.Enums.ChannelType.WhatsApp);
        if (conversation == null)
        {
            conversation = new Messaging.Domain.Entities.Conversation
            {
                Id = Guid.NewGuid(), ContactId = contact.Id, Channel = Messaging.Domain.Enums.ChannelType.WhatsApp,
                CreatedAt = DateTime.UtcNow, LastActivityAt = DateTime.UtcNow
            };
            await _conversationRepository.AddAsync(conversation);
        }

        var msg = new Messaging.Domain.Entities.Message
        {
            Id = Guid.NewGuid(),
            OrganizationId = request.OrganizationId,
            ConversationId = conversation.Id,
            ProviderMessageId = messageId,
            Text = $"[Template Message: {request.TemplateName}]",
            Direction = "Outgoing",
            Status = "Sent",
            Timestamp = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };
        await _messageRepository.AddAsync(msg);
        
        conversation.LastActivityAt = DateTime.UtcNow;
        await _conversationRepository.UpdateAsync(conversation);

        return Ok(new { Response = messageId, Status = "Template Sent" });
    }

    [HttpPost("mark-read/{phoneNumber}")]
    public async Task<IActionResult> MarkMessagesAsRead(string phoneNumber)
    {
        var normalizedPhone = Messaging.Core.Helpers.PhoneNormalizer.Normalize(phoneNumber);
        var contact = await _contactRepository.GetByPhoneNumberAsync(normalizedPhone);
        
        if (contact != null)
        {
            contact.UnreadCount = 0;
            await _contactRepository.UpdateAsync(contact);
            return Ok(new { success = true });
        }
        
        return NotFound();
    }

    [HttpGet("templates")]
    public async Task<IActionResult> GetTemplates([FromQuery] Guid organizationId)
    {
        if (organizationId == Guid.Empty)
        {
            return BadRequest("Valid OrganizationId is required.");
        }
        var configRepository = HttpContext.RequestServices.GetRequiredService<WhatsAppConfigurationRepository>();
        var config = await configRepository.GetByOrganizationIdAsync(organizationId);
        
        if (config == null || string.IsNullOrEmpty(config.WabaId))
        {
            return BadRequest("WhatsApp configuration or WABA ID not found for this organization.");
        }

        var provider = HttpContext.RequestServices.GetRequiredService<Messaging.Core.IMessageProvider>();
        
        var providerConfig = new Messaging.Core.ProviderConfig 
        { 
            AccessToken = config.AccessToken, 
            PhoneNumberId = config.PhoneNumberId,
            WabaId = config.WabaId
        };

        var response = await provider.GetTemplatesAsync(providerConfig);
        
        return Content(response, "application/json");
    }

    [HttpPost("send-media")]
    public async Task<IActionResult> SendMediaMessage([FromForm] Guid organizationId, [FromForm] IFormFile media, [FromForm] string phoneNumber)
    {
        if (organizationId == Guid.Empty)
        {
            return BadRequest("Valid OrganizationId is required.");
        }
        if (media == null || media.Length == 0 || string.IsNullOrEmpty(phoneNumber))
            return BadRequest("Media file and phone number are required.");

        var normalizedPhone = Messaging.Core.Helpers.PhoneNormalizer.Normalize(phoneNumber);
        
        using var memoryStream = new MemoryStream();
        await media.CopyToAsync(memoryStream);
        var fileBytes = memoryStream.ToArray();

        // 1. Resolve Tenant Config
        var configRepository = HttpContext.RequestServices.GetRequiredService<WhatsAppConfigurationRepository>();
        var config = await configRepository.GetByOrganizationIdAsync(organizationId);
        
        if (config == null)
            return BadRequest("WhatsApp configuration not found for organization.");

        var providerConfig = new Messaging.Core.ProviderConfig 
        { 
            AccessToken = config.AccessToken, 
            PhoneNumberId = config.PhoneNumberId,
            WabaId = config.WabaId
        };

        // 2. Upload to Meta API
        var provider = HttpContext.RequestServices.GetRequiredService<Messaging.Core.IMessageProvider>();

        var mediaId = await provider.UploadMediaAsync(providerConfig, fileBytes, media.ContentType, media.FileName);
        if (string.IsNullOrEmpty(mediaId))
            return StatusCode(500, "Failed to upload media to WhatsApp API.");

        string mediaType = "document";
        if (media.ContentType.StartsWith("image/")) mediaType = "image";
        else if (media.ContentType.StartsWith("audio/")) mediaType = "audio";
        else if (media.ContentType.StartsWith("video/")) mediaType = "video";

        // 3. Send Media Message
        var responseBody = await provider.SendMediaMessageAsync(providerConfig, normalizedPhone, mediaId, mediaType);

        // 3. Save locally
        var contact = await _contactRepository.GetByPhoneNumberAsync(normalizedPhone);
        if (contact == null)
        {
            contact = new Messaging.Domain.Entities.Contact
            {
                Id = Guid.NewGuid(),
                PhoneNumber = normalizedPhone,
                Name = normalizedPhone,
                CreatedAt = DateTime.UtcNow, LastActivityAt = DateTime.UtcNow, UnreadCount = 0
            };
            await _contactRepository.AddAsync(contact);
        }

        var conversation = await _conversationRepository.GetActiveConversationAsync(contact.Id, Messaging.Domain.Enums.ChannelType.WhatsApp);
        if (conversation == null)
        {
            conversation = new Messaging.Domain.Entities.Conversation
            {
                Id = Guid.NewGuid(), ContactId = contact.Id, Channel = Messaging.Domain.Enums.ChannelType.WhatsApp,
                CreatedAt = DateTime.UtcNow, LastActivityAt = DateTime.UtcNow
            };
            await _conversationRepository.AddAsync(conversation);
        }

        var msg = new Messaging.Domain.Entities.Message
        {
            Id = Guid.NewGuid(),
            OrganizationId = organizationId,
            ConversationId = conversation.Id,
            ProviderMessageId = "meta-" + mediaId, // Fallback since actual msg ID is in JSON
            Text = media.FileName,
            Direction = "Outgoing",
            Status = "Sent",
            MediaType = mediaType,
            MediaMimeType = media.ContentType,
            MediaUrl = $"/api/messages/media/{mediaId}",
            Timestamp = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };
        await _messageRepository.AddAsync(msg);
        
        conversation.LastActivityAt = DateTime.UtcNow;
        await _conversationRepository.UpdateAsync(conversation);

        // Parse WAid from response if possible
        try {
            var json = System.Text.Json.JsonDocument.Parse(responseBody);
            if (json.RootElement.TryGetProperty("messages", out var msgs) && msgs.GetArrayLength() > 0)
            {
                msg.ProviderMessageId = msgs[0].GetProperty("id").GetString() ?? msg.ProviderMessageId;
                await _messageRepository.UpdateAsync(msg);
            }
        } catch { }

        return Ok(new { Response = responseBody, MediaUrl = msg.MediaUrl, MediaType = msg.MediaType });
    }

    [HttpGet("media/{mediaId}")]
    public async Task<IActionResult> DownloadMediaProxy(string mediaId)
    {
        var token = _configuration["WhatsApp:AccessToken"];
        if (string.IsNullOrEmpty(token)) return NotFound();

        using var client = new HttpClient();
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        
        // 1. Get media URL
        var metaResponse = await client.GetAsync($"https://graph.facebook.com/v22.0/{mediaId}");
        if (!metaResponse.IsSuccessStatusCode) return NotFound();

        var metaJsonStr = await metaResponse.Content.ReadAsStringAsync();
        var metaJson = System.Text.Json.JsonDocument.Parse(metaJsonStr);
        if (!metaJson.RootElement.TryGetProperty("url", out var urlElement)) return NotFound();
        
        var downloadUrl = urlElement.GetString();
        var mimeType = metaJson.RootElement.TryGetProperty("mime_type", out var mimeEl) ? mimeEl.GetString() : "application/octet-stream";

        // 2. Download bytes
        var fileResponse = await client.GetAsync(downloadUrl);
        if (!fileResponse.IsSuccessStatusCode) return NotFound();

        var stream = await fileResponse.Content.ReadAsStreamAsync();
        return File(stream, mimeType ?? "application/octet-stream");
    }

    [HttpDelete("{messageId}")]
    public async Task<IActionResult> DeleteMessage(Guid messageId)
    {
        var message = await _messageRepository.GetByIdAsync(messageId);
        if (message == null) return NotFound();

        message.IsDeleted = true;
        message.DeletedAt = DateTime.UtcNow;
        await _messageRepository.UpdateAsync(message);

        // Using dynamically resolved hub context or simple return (Hub logic usually in Orchestrator/Event layer, 
        // For now, signalR client triggers reload or handles local UI state optimistic delete)
        
        return Ok(new { success = true, deletedMessageId = messageId });
    }
}

public class SendMessageRequest
{
    public Guid OrganizationId { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public class SendTemplateRequest
{
    public Guid OrganizationId { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string TemplateName { get; set; } = string.Empty;
}
