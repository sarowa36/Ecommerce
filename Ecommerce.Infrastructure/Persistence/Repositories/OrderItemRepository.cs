using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Persistence.Repositories;

public class OrderItemRepository : GenericRepository<OrderItem>, IOrderItemRepository
{
    public OrderItemRepository(AppDbContext context) : base(context)
    {
    }

    public Task<List<OrderItem>> GetByIdsForUserWithOrderAsync(IEnumerable<int> ids, string userId, CancellationToken cancellationToken = default)
    {
        var idList = ids.ToList();
        return Table
            .Where(x => idList.Contains(x.Id) && x.Order.UserId == userId)
            .Include(x => x.Order)
            .ToListAsync(cancellationToken);
    }
}
