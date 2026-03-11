using System.Text.Json;
using Messaging.Core;
using Messaging.Core.Events;

namespace Messaging.WhatsApp;

public class WhatsAppMessageParser : IMessageParser
{
    public Task<(IEnumerable<MessageReceivedEvent> Messages, IEnumerable<MessageStatusEvent> Statuses)> ParseWebhookPayloadAsync(string payload, CancellationToken cancellationToken = default)
    {
        var messagesList = new List<MessageReceivedEvent>();
        var statusesList = new List<MessageStatusEvent>();

        try
        {
            var json = JsonDocument.Parse(payload);
            var root = json.RootElement;

            if (root.TryGetProperty("entry", out var entries) && entries.ValueKind == JsonValueKind.Array)
            {
                foreach (var entry in entries.EnumerateArray())
                {
                    if (entry.TryGetProperty("changes", out var changes) && changes.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var change in changes.EnumerateArray())
                        {
                            if (change.TryGetProperty("value", out var value) && value.ValueKind == JsonValueKind.Object)
                            {
                                string phoneNumberId = "";
                                if (value.TryGetProperty("metadata", out var meta) && meta.TryGetProperty("phone_number_id", out var phoneId))
                                {
                                    phoneNumberId = phoneId.ToString() ?? "";
                                }

                                // Parse Receiving standard messages
                                if (value.TryGetProperty("messages", out var messages) && messages.ValueKind == JsonValueKind.Array)
                                {
                                    var senderName = "Unknown";
                                    if (value.TryGetProperty("contacts", out var contacts) && contacts.ValueKind == JsonValueKind.Array && contacts.GetArrayLength() > 0)
                                    {
                                        if (contacts[0].TryGetProperty("profile", out var profile) && profile.TryGetProperty("name", out var name))
                                        {
                                            senderName = name.GetString() ?? "Unknown";
                                        }
                                    }

                                    foreach (var message in messages.EnumerateArray())
                                    {
                                        var from = message.TryGetProperty("from", out var fromP) ? fromP.GetString() : null;
                                        var id = message.TryGetProperty("id", out var idP) ? idP.GetString() : null;
                                        var type = message.TryGetProperty("type", out var typeProp) ? typeProp.GetString() : "text";

                                        var text = "";
                                        string? mediaId = null;
                                        
                                        if (type == "text" && message.TryGetProperty("text", out var textObj))
                                        {
                                            text = textObj.TryGetProperty("body", out var bodyP) ? bodyP.GetString() : null;
                                        }
                                        else if (type == "image" && message.TryGetProperty("image", out var imgObj))
                                        {
                                            mediaId = imgObj.TryGetProperty("id", out var idProp) ? idProp.GetString() : null;
                                            text = "📷 Image";
                                        }
                                        else if (type == "document" && message.TryGetProperty("document", out var docObj))
                                        {
                                            mediaId = docObj.TryGetProperty("id", out var idProp) ? idProp.GetString() : null;
                                            text = "📄 Document";
                                        }
                                        else if (type == "audio" && message.TryGetProperty("audio", out var audObj))
                                        {
                                            mediaId = audObj.TryGetProperty("id", out var idProp) ? idProp.GetString() : null;
                                            text = "🎵 Audio";
                                        }
                                        else if (type == "video" && message.TryGetProperty("video", out var vidObj))
                                        {
                                            mediaId = vidObj.TryGetProperty("id", out var idProp) ? idProp.GetString() : null;
                                            text = "🎥 Video";
                                        }

                                        if (!string.IsNullOrEmpty(from) && !string.IsNullOrEmpty(id))
                                        {
                                            messagesList.Add(new MessageReceivedEvent
                                            {
                                                MessageId = id,
                                                SenderPhone = from,
                                                SenderName = senderName,
                                                MessageText = text ?? "",
                                                ChannelType = "WhatsApp",
                                                PhoneNumberId = phoneNumberId,
                                                MediaType = type,
                                                MediaUrl = mediaId != null ? $"/api/messages/media/{mediaId}" : null,
                                                RawPayload = payload,
                                                Timestamp = DateTime.UtcNow
                                            });
                                        }
                                    }
                                }

                                // Parse updating delivery Status receipts
                                if (value.TryGetProperty("statuses", out var statuses) && statuses.ValueKind == JsonValueKind.Array)
                                {
                                    foreach (var status in statuses.EnumerateArray())
                                    {
                                        var id = status.TryGetProperty("id", out var sidP) ? sidP.GetString() : null;
                                        var statusStr = status.TryGetProperty("status", out var statusP) ? statusP.GetString() : null;
                                        var recipientId = status.TryGetProperty("recipient_id", out var recipientIdP) ? recipientIdP.GetString() : null;
                                        
                                        if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(statusStr) && !string.IsNullOrEmpty(recipientId))
                                        {
                                            statusesList.Add(new MessageStatusEvent
                                            {
                                                MessageId = id,
                                                Status = statusStr,
                                                RecipientId = recipientId,
                                                PhoneNumberId = phoneNumberId,
                                                Timestamp = DateTime.UtcNow
                                            });
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        catch (JsonException)
        {
            // Invalid JSON
        }

        return Task.FromResult<(IEnumerable<MessageReceivedEvent>, IEnumerable<MessageStatusEvent>)>((messagesList, statusesList));
    }
}
