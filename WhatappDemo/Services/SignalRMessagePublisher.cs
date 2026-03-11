using Messaging.Core;
using Messaging.Core.Events;
using Microsoft.AspNetCore.SignalR;
using WhatappDemo.Hubs;

namespace WhatappDemo.Services;

public class SignalRMessagePublisher : IMessageEventPublisher
{
    private readonly IHubContext<ChatHub> _hubContext;

    public SignalRMessagePublisher(IHubContext<ChatHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task PublishMessageReceivedAsync(MessageReceivedEvent messageEvent, CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            id = messageEvent.MessageId,
            phoneNumber = messageEvent.SenderPhone,
            text = messageEvent.MessageText,
            timestamp = messageEvent.Timestamp.ToString("O"), // ISO 8601
            direction = "Incoming",
            type = "text"
        };

        // Broadcast to all clients so contacts list updates
        await _hubContext.Clients.All.SendAsync("ReceiveMessage", payload, cancellationToken: cancellationToken);
    }
}
