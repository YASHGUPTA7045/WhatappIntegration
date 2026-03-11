using Messaging.Domain.Entities;
using Messaging.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Messaging.Infrastructure.Repositories;

public class ContactRepository
{
    private readonly MessagingDbContext _context;

    public ContactRepository(MessagingDbContext context)
    {
        _context = context;
    }

    public async Task<Contact?> GetByPhoneNumberAsync(string phoneNumber)
    {
        return await _context.Contacts.FirstOrDefaultAsync(c => c.PhoneNumber == phoneNumber);
    }

    public async Task AddAsync(Contact contact)
    {
        _context.Contacts.Add(contact);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Contact contact)
    {
        _context.Contacts.Update(contact);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Contact>> GetAllAsync()
    {
        return await _context.Contacts.OrderByDescending(c => c.LastActivityAt).ToListAsync();
    }
}
