using Messaging.Domain.Entities;
using Messaging.Domain.Enums;
using Messaging.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Messaging.Infrastructure.Repositories;

public class ConversationRepository
{
    private readonly MessagingDbContext _context;

    public ConversationRepository(MessagingDbContext context)
    {
        _context = context;
    }

    public async Task<Conversation?> GetActiveConversationAsync(Guid contactId, ChannelType channel)
    {
        return await _context.Conversations
            .Include(c => c.Contact)
            .FirstOrDefaultAsync(c => c.ContactId == contactId && c.Channel == channel);
    }

    public async Task AddAsync(Conversation conversation)
    {
        _context.Conversations.Add(conversation);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Conversation conversation)
    {
        _context.Conversations.Update(conversation);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Conversation>> GetAllAsync()
    {
        return await _context.Conversations.Include(c => c.Contact).ToListAsync();
    }
}
