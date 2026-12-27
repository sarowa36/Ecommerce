using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Persistence.Repositories;

public class CouponRepository : GenericRepository<Coupon>, ICouponRepository
{
    public CouponRepository(AppDbContext context) : base(context)
    {
    }

    public Task<List<Coupon>> GetAllByCodeOrderedAsync(string normalizedCode, CancellationToken cancellationToken = default)
    {
        return Table
            .Where(x => x.Code == normalizedCode)
            .OrderByDescending(x => x.CreateDate)
            .ThenByDescending(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> HasNonExhaustedCodeAsync(string normalizedCode, DateTime now, CancellationToken cancellationToken = default)
    {
        return Table.AnyAsync(
            x => x.Code == normalizedCode
                 && (!x.UsageLimit.HasValue || x.UsedCount < x.UsageLimit.Value)
                 && (!x.ExpiresAt.HasValue || x.ExpiresAt.Value > now),
            cancellationToken);
    }

    public async Task<(List<Coupon> Items, int TotalCount, int ActiveCount, int ExhaustedCount)> GetPagedAsync(
        bool exhausted,
        int skip,
        int take,
        DateTime now,
        CancellationToken cancellationToken = default)
    {
        var activeQuery = Table.Where(x =>
            (!x.UsageLimit.HasValue || x.UsedCount < x.UsageLimit.Value)
            && (!x.ExpiresAt.HasValue || x.ExpiresAt.Value > now));

        var exhaustedQuery = Table.Where(x =>
            (x.UsageLimit.HasValue && x.UsedCount >= x.UsageLimit.Value)
            || (x.ExpiresAt.HasValue && x.ExpiresAt.Value <= now));

        var activeCount = await activeQuery.CountAsync(cancellationToken);
        var exhaustedCount = await exhaustedQuery.CountAsync(cancellationToken);

        var targetQuery = (exhausted ? exhaustedQuery : activeQuery)
            .OrderByDescending(x => x.CreateDate)
            .ThenByDescending(x => x.Id);

        var totalCount = exhausted ? exhaustedCount : activeCount;
        var items = await targetQuery
            .Skip(Math.Max(0, skip))
            .Take(Math.Clamp(take, 1, 100))
            .ToListAsync(cancellationToken);

        return (items, totalCount, activeCount, exhaustedCount);
    }
}
