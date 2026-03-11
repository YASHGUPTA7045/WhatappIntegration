using Messaging.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace WhatappDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConversationsController : ControllerBase
{
    private readonly ConversationRepository _conversationRepository;

    public ConversationsController(ConversationRepository conversationRepository)
    {
        _conversationRepository = conversationRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllConversations()
    {
        var conversations = await _conversationRepository.GetAllAsync();
        return Ok(conversations);
    }
}
