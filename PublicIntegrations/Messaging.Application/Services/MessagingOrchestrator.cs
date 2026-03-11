using Messaging.Core;
using Messaging.Core.Events;
using Messaging.Domain.Entities;
using Messaging.Domain.Enums;
using Messaging.Infrastructure.Repositories;
using Microsoft.Extensions.Logging;

namespace Messaging.Application.Services;

public class MessagingOrchestrator
{
    private readonly ContactRepository _contactRepository;
    private readonly ConversationRepository _conversationRepository;
    private readonly MessageRepository _messageRepository;
    private readonly WhatsAppConfigurationRepository _configRepository;
    private readonly IMessageEventPublisher? _messageEventPublisher;
    private readonly ILogger<MessagingOrchestrator>? _logger;

    public MessagingOrchestrator(
        ContactRepository contactRepository,
        ConversationRepository conversationRepository,
        MessageRepository messageRepository,
        WhatsAppConfigurationRepository configRepository,
        IMessageEventPublisher? messageEventPublisher = null,
        ILogger<MessagingOrchestrator>? logger = null)
    {
        _contactRepository = contactRepository;
        _conversationRepository = conversationRepository;
        _messageRepository = messageRepository;
        _configRepository = configRepository;
        _messageEventPublisher = messageEventPublisher;
        _logger = logger;
    }

    public async Task ProcessReceivedMessageAsync(MessageReceivedEvent messageEvent)
    {
        messageEvent.SenderPhone = Messaging.Core.Helpers.PhoneNormalizer.Normalize(messageEvent.SenderPhone);

        // Check if message already exists
        if (await _messageRepository.ExistsAsync(messageEvent.MessageId))
            return;

        _logger?.LogInformation("Extracted PhoneNumberId from webhook: {PhoneNumberId}", messageEvent.PhoneNumberId);

        // Resolve Tenant
        var config = await _configRepository.GetByPhoneNumberIdAsync(messageEvent.PhoneNumberId);
        if (config == null)
        {
            _logger?.LogWarning("Cannot process webhook, no WhatsApp Configuration found for PhoneNumberId '{PhoneNumberId}'", messageEvent.PhoneNumberId);
            return;
        }

        _logger?.LogInformation("Found WhatsApp Configuration for Organization: {OrganizationId}", config.OrganizationId);
        var organizationId = config.OrganizationId;

        // Find or create contact
        // In a real multi-tenant app, ContactRepository would filter by OrganizationId
        var contact = await _contactRepository.GetByPhoneNumberAsync(messageEvent.SenderPhone);
        if (contact == null)
        {
            contact = new Contact
            {
                Id = Guid.NewGuid(),
                OrganizationId = organizationId,
                PhoneNumber = messageEvent.SenderPhone,
                Name = messageEvent.SenderName,
                CreatedAt = DateTime.UtcNow,
                LastActivityAt = DateTime.UtcNow,
                UnreadCount = 1 // Init with 1 unread
            };
            await _contactRepository.AddAsync(contact);
        }
        else
        {
            contact.UnreadCount++;
            contact.LastActivityAt = DateTime.UtcNow;
            await _contactRepository.UpdateAsync(contact);
        }

        // Determine Channel Type
        var channelType = Enum.Parse<ChannelType>(messageEvent.ChannelType, ignoreCase: true);

        // Find or create conversation
        var conversation = await _conversationRepository.GetActiveConversationAsync(contact.Id, channelType);
        if (conversation == null)
        {
            conversation = new Conversation
            {
                Id = Guid.NewGuid(),
                OrganizationId = organizationId,
                ContactId = contact.Id,
                Channel = channelType,
                CreatedAt = DateTime.UtcNow,
                LastActivityAt = DateTime.UtcNow
            };
            await _conversationRepository.AddAsync(conversation);
        }
        else
        {
            conversation.LastActivityAt = DateTime.UtcNow;
            await _conversationRepository.UpdateAsync(conversation);
        }

        // Store message
        var message = new Message
        {
            Id = Guid.NewGuid(),
            OrganizationId = organizationId,
            ConversationId = conversation.Id,
            ProviderMessageId = messageEvent.MessageId,
            Text = messageEvent.MessageText,
            Direction = "Incoming",
            Status = "Received",
            MediaType = messageEvent.MediaType,
            MediaUrl = messageEvent.MediaUrl,
            RawPayload = messageEvent.RawPayload,
            Timestamp = messageEvent.Timestamp,
            CreatedAt = DateTime.UtcNow
        };

        await _messageRepository.AddAsync(message);

        _logger?.LogInformation("Successfully created message {ProviderMessageId} in database for contact {ContactId}", message.ProviderMessageId, contact.Id);

        // Broadcast real-time event if publisher exists
        if (_messageEventPublisher != null)
        {
            await _messageEventPublisher.PublishMessageReceivedAsync(messageEvent);
        }
    }

    public async Task ProcessMessageStatusAsync(MessageStatusEvent statusEvent)
    {
        // 1. Find the exact message by Wamid (ProviderMessageId)
        var message = await _messageRepository.GetByProviderIdAsync(statusEvent.MessageId);
        if (message != null)
        {
            // 2. Map standard meta status payload (e.g., 'sent', 'delivered', 'read')
            // Only upgrade status linearly (don't override 'read' with 'delivered' if queued backwards)
            var newStatus = char.ToUpper(statusEvent.Status[0]) + statusEvent.Status.Substring(1);

            if (message.Status != "Read" || newStatus == "Read")
            {
                message.Status = newStatus;
                await _messageRepository.UpdateAsync(message);
            }
        }
    }
}
