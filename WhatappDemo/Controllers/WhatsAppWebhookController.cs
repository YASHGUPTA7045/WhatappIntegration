using System.Text.Json;
using System.Text.Json.Serialization;
using Messaging.Core.Models;
using Messaging.Infrastructure.Queue;
using Microsoft.AspNetCore.Mvc;

namespace WhatappDemo.Controllers;

[ApiController]
[Route("webhook")]
public class WhatsAppWebhookController : ControllerBase
{
    private readonly WebhookQueue<WebhookPayload> _queue;

    public WhatsAppWebhookController(WebhookQueue<WebhookPayload> queue)
    {
        _queue = queue;
    }

    [HttpGet]
    public IActionResult VerifyWebhook(
        [FromQuery(Name = "hub.mode")] string mode,
        [FromQuery(Name = "hub.verify_token")] string verifyToken,
        [FromQuery(Name = "hub.challenge")] string challenge)
    {
        // For testing, hard-coding token validation or checking from Config
        // Note: The user request asks for GET /webhook -> verification validation
        if (mode == "subscribe" && verifyToken == "test_token")
        {
            return Ok(challenge);
        }

        return Forbid();
    }

    [HttpPost]
    public async Task<IActionResult> ReceiveWebhook([FromBody] WhatsAppWebhookPayload payload)
    {
        if (payload != null)
        {
            var json = JsonSerializer.Serialize(payload);
            
            var webhookPayload = new WebhookPayload
            {
                ProviderName = "WhatsApp",
                RawData = json
            };

            await _queue.QueueWebhookAsync(webhookPayload);
        }

        return Ok(); // Fast 200 OK response
    }
}

public class WhatsAppWebhookPayload
{
    [JsonPropertyName("object")]
    public string? Object { get; set; }

    [JsonPropertyName("entry")]
    public List<WhatsAppWebhookEntry>? Entry { get; set; }
}

public class WhatsAppWebhookEntry
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("changes")]
    public List<WhatsAppWebhookChange>? Changes { get; set; }
}

public class WhatsAppWebhookChange
{
    [JsonPropertyName("field")]
    public string? Field { get; set; }

    [JsonPropertyName("value")]
    public WhatsAppWebhookValue? Value { get; set; }
}

public class WhatsAppWebhookValue
{
    [JsonPropertyName("messaging_product")]
    public string? MessagingProduct { get; set; }

    [JsonPropertyName("contacts")]
    public List<WhatsAppWebhookContact>? Contacts { get; set; }

    [JsonPropertyName("messages")]
    public List<WhatsAppWebhookMessage>? Messages { get; set; }

    [JsonPropertyName("statuses")]
    public List<WhatsAppWebhookStatus>? Statuses { get; set; }

    [JsonPropertyName("metadata")]
    public WhatsAppWebhookMetadata? Metadata { get; set; }
}

public class WhatsAppWebhookMetadata
{
    [JsonPropertyName("display_phone_number")]
    public string? DisplayPhoneNumber { get; set; }

    [JsonPropertyName("phone_number_id")]
    public string? PhoneNumberId { get; set; }
}

public class WhatsAppWebhookContact
{
    [JsonPropertyName("profile")]
    public WhatsAppWebhookProfile? Profile { get; set; }

    [JsonPropertyName("wa_id")]
    public string? WaId { get; set; }
}

public class WhatsAppWebhookProfile
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }
}

public class WhatsAppWebhookMessage
{
    [JsonPropertyName("from")]
    public string? From { get; set; }

    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("text")]
    public WhatsAppWebhookText? Text { get; set; }
}

public class WhatsAppWebhookText
{
    [JsonPropertyName("body")]
    public string? Body { get; set; }
}

public class WhatsAppWebhookStatus
{
    [JsonPropertyName("id")]
    public string? Id { get; set; } // wamid string

    [JsonPropertyName("status")]
    public string? Status { get; set; } // e.g. "sent", "delivered", "read"

    [JsonPropertyName("timestamp")]
    public string? Timestamp { get; set; }
}
