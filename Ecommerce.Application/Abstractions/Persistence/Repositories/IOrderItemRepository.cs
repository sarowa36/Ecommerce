using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Abstractions.Persistence.Repositories;

public interface IOrderItemRepository : IRepository<OrderItem>
{
    Task<List<OrderItem>> GetByIdsForUserWithOrderAsync(IEnumerable<int> ids, string userId, CancellationToken cancellationToken = default);
}
