using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Abstractions.Persistence.Repositories;

public interface ICouponRepository : IRepository<Coupon>
{
    Task<List<Coupon>> GetAllByCodeOrderedAsync(string normalizedCode, CancellationToken cancellationToken = default);
    Task<bool> HasNonExhaustedCodeAsync(string normalizedCode, DateTime now, CancellationToken cancellationToken = default);
    Task<(List<Coupon> Items, int TotalCount, int ActiveCount, int ExhaustedCount)> GetPagedAsync(
        bool exhausted,
        int skip,
        int take,
        DateTime now,
        CancellationToken cancellationToken = default);
}
