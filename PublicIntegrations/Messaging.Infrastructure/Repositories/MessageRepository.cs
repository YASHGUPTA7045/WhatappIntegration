using Messaging.Domain.Entities;
using Messaging.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Messaging.Infrastructure.Repositories;

public class MessageRepository
{
    private readonly MessagingDbContext _context;

    public MessageRepository(MessagingDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Message message)
    {
        _context.Messages.Add(message);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Message message)
    {
        _context.Messages.Update(message);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(string providerMessageId)
    {
        return await _context.Messages.AnyAsync(m => m.ProviderMessageId == providerMessageId);
    }

    public async Task<Message?> GetByProviderIdAsync(string providerMessageId)
    {
        return await _context.Messages.FirstOrDefaultAsync(m => m.ProviderMessageId == providerMessageId);
    }

    public async Task<Message?> GetByIdAsync(Guid id)
    {
        return await _context.Messages.FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<DateTime?> GetLastIncomingMessageDateAsync(string phoneNumber)
    {
        var lastIncomingMessage = await _context.Messages
            .Include(m => m.Conversation)
            .ThenInclude(c => c.Contact)
            .Where(m => m.Conversation.Contact.PhoneNumber == phoneNumber && m.Direction == "Incoming")
            .OrderByDescending(m => m.Timestamp)
            .FirstOrDefaultAsync();

        return lastIncomingMessage?.Timestamp;
    }

    public async Task<List<Message>> GetAllAsync()
    {
        return await _context.Messages
            .OrderByDescending(m => m.Timestamp)
            .ToListAsync();
    }

    public async Task<List<Message>> GetByPhoneNumberAsync(string phoneNumber)
    {
        return await _context.Messages
            .Include(m => m.Conversation)
            .ThenInclude(c => c.Contact)
            .Where(m => m.Conversation.Contact.PhoneNumber == phoneNumber)
            .OrderByDescending(m => m.Timestamp)
            .ToListAsync();
    }
}
