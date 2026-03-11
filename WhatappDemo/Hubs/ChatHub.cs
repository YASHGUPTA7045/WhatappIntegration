using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;

namespace WhatappDemo.Hubs;

public class ChatHub : Hub
{
    private static readonly ConcurrentDictionary<string, string> _connectedUsers = new();
    public async Task JoinConversation(string phoneNumber)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, phoneNumber);
    }

    public async Task LeaveConversation(string phoneNumber)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, phoneNumber);
    }

    public async Task UserOnline(string phoneNumber)
    {
        _connectedUsers[Context.ConnectionId] = phoneNumber;
        await Groups.AddToGroupAsync(Context.ConnectionId, phoneNumber);
        await Clients.Group(phoneNumber).SendAsync("UserStatus", phoneNumber, "online");
    }

    public async Task UserTyping(string phoneNumber)
    {
        await Clients.Group(phoneNumber).SendAsync("TypingIndicator", phoneNumber);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (_connectedUsers.TryRemove(Context.ConnectionId, out var phoneNumber))
        {
            var time = DateTime.Now.ToString("h:mm tt");
            await Clients.All.SendAsync("UserStatus", phoneNumber, $"last seen today at {time}");
        }
        await base.OnDisconnectedAsync(exception);
    }

    public async Task SendMessage(string phoneNumber, string message)
    {
        // This is an optional direct UI-to-Hub method.
        // The main implementation uses POST /api/messages/send
        await Clients.Group(phoneNumber).SendAsync("ReceiveMessage", new 
        {
            phoneNumber = phoneNumber,
            text = message,
            timestamp = DateTime.UtcNow,
            direction = "outgoing"
        });
    }
}
