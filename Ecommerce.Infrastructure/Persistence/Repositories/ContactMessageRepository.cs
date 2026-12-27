using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Persistence.Repositories;

public class ContactMessageRepository : GenericRepository<ContactMessage>, IContactMessageRepository
{
    public ContactMessageRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<(List<ContactMessage> Items, int TotalCount, int UnreadCount)> GetPagedOrderedAsync(
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        var totalCount = await Table.CountAsync(cancellationToken);
        var unreadCount = await Table.CountAsync(x => !x.IsRead, cancellationToken);

        var items = await Table
            .OrderBy(x => x.IsRead)
            .ThenByDescending(x => x.CreateDate)
            .Skip(Math.Max(0, skip))
            .Take(Math.Clamp(take, 1, 100))
            .ToListAsync(cancellationToken);

        return (items, totalCount, unreadCount);
    }
}
