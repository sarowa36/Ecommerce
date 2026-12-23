using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Persistence.Repositories;

public class ContactMessageRepository : GenericRepository<ContactMessage>, IContactMessageRepository
{
    public ContactMessageRepository(AppDbContext context) : base(context)
    {
    }

    public Task<List<ContactMessage>> GetAllOrderedAsync(CancellationToken cancellationToken = default)
    {
        return Table
            .OrderBy(x => x.IsRead)
            .ThenByDescending(x => x.CreateDate)
            .ToListAsync(cancellationToken);
    }
}
