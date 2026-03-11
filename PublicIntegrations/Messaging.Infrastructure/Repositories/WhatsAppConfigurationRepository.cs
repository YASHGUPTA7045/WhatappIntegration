using Messaging.Domain.Entities;
using Messaging.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Messaging.Infrastructure.Repositories;

public class WhatsAppConfigurationRepository
{
    private readonly MessagingDbContext _context;

    public WhatsAppConfigurationRepository(MessagingDbContext context)
    {
        _context = context;
    }

    public async Task<WhatsAppConfiguration?> GetByOrganizationIdAsync(Guid organizationId)
    {
        return await _context.WhatsAppConfigurations
            .FirstOrDefaultAsync(w => w.OrganizationId == organizationId);
    }

    public async Task<WhatsAppConfiguration?> GetByPhoneNumberIdAsync(string phoneNumberId)
    {
        return await _context.WhatsAppConfigurations
            .FirstOrDefaultAsync(w => w.PhoneNumberId == phoneNumberId);
    }
}
