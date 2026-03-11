using Messaging.Core;
using Messaging.Core.Models;
using Messaging.Infrastructure.Queue;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Messaging.Application.Services;

public class MessageProcessingService : BackgroundService
{
    private readonly WebhookQueue<WebhookPayload> _queue;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<MessageProcessingService> _logger;

    public MessageProcessingService(
        WebhookQueue<WebhookPayload> queue,
        IServiceProvider serviceProvider,
        ILogger<MessageProcessingService> logger)
    {
        _queue = queue;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("MessageProcessingService started.");

        await foreach (var payload in _queue.DequeueAsync(stoppingToken))
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var parsers = scope.ServiceProvider.GetServices<IMessageParser>();
                var orchestrator = scope.ServiceProvider.GetRequiredService<MessagingOrchestrator>();

                // In a real system, would have a way to match parser to provider.
                // For now, assuming WhatsApp parser is registered and we just use the first/matching one.
                var parser = parsers.FirstOrDefault(); // simplified
                if (parser != null)
                {
                    _logger.LogInformation("RAW PAYLOAD RECEIVED: {RawData}", payload.RawData);
                    var (messages, statuses) = await parser.ParseWebhookPayloadAsync(payload.RawData, stoppingToken);
                    foreach (var evt in messages)
                    {
                        await orchestrator.ProcessReceivedMessageAsync(evt);
                        _logger.LogInformation($"Processed message {evt.MessageId} from {evt.SenderPhone}");
                    }
                    foreach (var statusEvent in statuses)
                    {
                        await orchestrator.ProcessMessageStatusAsync(statusEvent);
                        _logger.LogInformation($"Processed status update for {statusEvent.MessageId}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing webhook payload");
            }
        }
    }
}
