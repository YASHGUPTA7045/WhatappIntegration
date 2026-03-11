using Messaging.Application.Exceptions;
using Messaging.Core;
using Messaging.Infrastructure.Repositories;
using Microsoft.Extensions.Logging;

namespace Messaging.Application.Services;

public class MessageSenderService
{
    private readonly IMessageProvider _messageProvider;
    private readonly MessageRepository _messageRepository;
    private readonly WhatsAppConfigurationRepository _configRepository;
    private readonly ILogger<MessageSenderService> _logger;

    public MessageSenderService(
        IMessageProvider messageProvider, 
        MessageRepository messageRepository, 
        WhatsAppConfigurationRepository configRepository,
        ILogger<MessageSenderService> logger)
    {
        _messageProvider = messageProvider;
        _messageRepository = messageRepository;
        _configRepository = configRepository;
        _logger = logger;
    }

    public async Task<string> SendTextMessageAsync(Guid organizationId, string phoneNumber, string message, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("MessageSenderService.SendTextMessageAsync called for {PhoneNumber} under Org {OrgId}", phoneNumber, organizationId);
        
        // 1. Check the 24-hour rule
        var lastIncomingDate = await _messageRepository.GetLastIncomingMessageDateAsync(phoneNumber);
        
        // 2. Determine if within 24 hours
        bool within24Hours = false;
        if (lastIncomingDate.HasValue)
        {
            var timeDifference = DateTime.UtcNow - lastIncomingDate.Value;
            within24Hours = timeDifference.TotalHours <= 24;
        }

        if (!within24Hours)
        {
            _logger.LogWarning("Blocked sending normal message to {PhoneNumber}. 24-hour window expired.", phoneNumber);
            throw new ConversationWindowExpiredException();
        }

        // Resolve Tenant credentials
        var config = await _configRepository.GetByOrganizationIdAsync(organizationId);
        if (config == null)
            throw new InvalidOperationException("WhatsApp configuration not found for organization.");

        var providerConfig = new ProviderConfig 
        { 
            AccessToken = config.AccessToken, 
            PhoneNumberId = config.PhoneNumberId,
            WabaId = config.WabaId
        };

        // Within 24 hours -> send normal custom text message
        return await _messageProvider.SendMessageAsync(providerConfig, phoneNumber, message, cancellationToken);
    }

    public async Task<string> SendTemplateMessageAsync(Guid organizationId, string phoneNumber, string templateName, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("MessageSenderService.SendTemplateMessageAsync called for {PhoneNumber} with template {TemplateName}", phoneNumber, templateName);
        
        // Resolve Tenant credentials
        var config = await _configRepository.GetByOrganizationIdAsync(organizationId);
        if (config == null)
            throw new InvalidOperationException("WhatsApp configuration not found for organization.");

        var providerConfig = new ProviderConfig 
        { 
            AccessToken = config.AccessToken, 
            PhoneNumberId = config.PhoneNumberId,
            WabaId = config.WabaId
        };

        // Templates bypass the 24-hour rule constraint.
        return await _messageProvider.SendTemplateMessageAsync(providerConfig, phoneNumber, templateName, "en_US", cancellationToken);
    }
}
