using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Persistence.Repositories;

public class OrderRepository : GenericRepository<Order>, IOrderRepository
{
    public OrderRepository(AppDbContext context) : base(context)
    {
    }

    public Task<Order?> GetByIdWithItemsAsync(int id, bool includeUser = false, CancellationToken cancellationToken = default)
    {
        IQueryable<Order> query = Table.Include(x => x.OrderItems);
        if (includeUser)
            query = query.Include(x => x.User);

        return query.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task<Order?> GetUserOrderWithItemsAsync(string userId, int id, CancellationToken cancellationToken = default)
    {
        return Table
            .Include(x => x.OrderItems)
            .FirstOrDefaultAsync(x => x.UserId == userId && x.Id == id, cancellationToken);
    }

    public Task<List<Order>> GetUserOrdersWithItemsAsync(string userId, int? index = null, int? count = null, CancellationToken cancellationToken = default)
    {
        IQueryable<Order> query = Table
            .Where(x => x.UserId == userId && x.OrderStatus != OrderStatus.PaymentFail)
            .Include(x => x.OrderItems)
            .OrderByDescending(x => x.CreateDate);

        if (index != null && count is > 0)
            query = query.Skip(Math.Max(0, index.Value)).Take(count.Value);

        return query.ToListAsync(cancellationToken);
    }

    public Task<List<Order>> GetAllOrdersWithItemsAsync(OrderStatus? orderStatus, int? index = null, int? count = null, CancellationToken cancellationToken = default)
    {
        IQueryable<Order> query = Table
            .Include(x => x.OrderItems)
            .Include(x => x.User)
            .OrderByDescending(x => x.CreateDate);

        if (orderStatus != null)
            query = query.Where(x => x.OrderStatus == orderStatus);

        if (index != null && count is > 0)
            query = query.Skip(Math.Max(0, index.Value)).Take(count.Value);

        return query.ToListAsync(cancellationToken);
    }

    public Task<bool> HasUserDeliveredProductAsync(string userId, int productId, CancellationToken cancellationToken = default)
    {
        return Table.AnyAsync(
            o => o.UserId == userId
                 && o.OrderStatus == OrderStatus.Delivered
                 && o.OrderItems.Any(i => i.ProductId == productId),
            cancellationToken);
    }
}
