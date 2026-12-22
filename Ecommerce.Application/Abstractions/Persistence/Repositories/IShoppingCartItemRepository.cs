using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Abstractions.Persistence.Repositories;

public interface IShoppingCartItemRepository : IRepository<ShoppingCartItem>
{
    Task<List<ShoppingCartItem>> GetByUserWithProductAsync(string userId, CancellationToken cancellationToken = default);
    Task<List<ShoppingCartItem>> GetByUserAndProductIdsAsync(string userId, IEnumerable<int> productIds, CancellationToken cancellationToken = default);
}
