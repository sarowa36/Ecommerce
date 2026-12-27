using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Persistence.Repositories;

public class OrderRefundRepository : GenericRepository<OrderRefund>, IOrderRefundRepository
{
    public OrderRefundRepository(AppDbContext context) : base(context)
    {
    }

    public Task<List<OrderRefund>> GetUserRefundsWithItemsAsync(string userId, int? index = null, int? count = null, CancellationToken cancellationToken = default)
    {
        IQueryable<OrderRefund> query = Table
            .Include(x => x.OrderRefundOrderItems)
                .ThenInclude(x => x.OrderItem)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreateDate);

        if (index != null && count is > 0)
            query = query.Skip(Math.Max(0, index.Value)).Take(count.Value);

        return query.ToListAsync(cancellationToken);
    }

    public Task<List<OrderRefund>> GetAllRefundsWithItemsAsync(OrderRefundStatus? status = null, int? index = null, int? count = null, CancellationToken cancellationToken = default)
    {
        IQueryable<OrderRefund> query = Table
            .Include(x => x.OrderRefundOrderItems)
                .ThenInclude(x => x.OrderItem)
            .OrderByDescending(x => x.CreateDate);

        if (status != null)
            query = query.Where(x => x.OrderRefundStatus == status);

        if (index != null && count is > 0)
            query = query.Skip(Math.Max(0, index.Value)).Take(count.Value);

        return query.ToListAsync(cancellationToken);
    }

    public Task<OrderRefund?> GetByIdWithOrderAsync(int id, CancellationToken cancellationToken = default)
    {
        return Table
            .Include(x => x.Order)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task<OrderRefund?> GetByIdWithOrderAndItemsAsync(int id, CancellationToken cancellationToken = default)
    {
        return Table
            .Include(x => x.Order)
            .Include(x => x.User)
            .Include(x => x.OrderRefundOrderItems)
                .ThenInclude(x => x.OrderItem)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task<OrderRefund?> GetByIdWithItemsAsync(int id, string? userId = null, CancellationToken cancellationToken = default)
    {
        IQueryable<OrderRefund> query = Table
            .Include(x => x.User)
            .Include(x => x.OrderRefundOrderItems)
                .ThenInclude(x => x.OrderItem);

        return userId != null
            ? query.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, cancellationToken)
            : query.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
}
