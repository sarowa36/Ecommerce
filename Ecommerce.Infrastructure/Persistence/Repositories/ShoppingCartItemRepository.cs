using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Persistence.Repositories;

public class ShoppingCartItemRepository : GenericRepository<ShoppingCartItem>, IShoppingCartItemRepository
{
    public ShoppingCartItemRepository(AppDbContext context) : base(context)
    {
    }

    public Task<List<ShoppingCartItem>> GetByUserWithProductAsync(string userId, CancellationToken cancellationToken = default)
    {
        return Table
            .Where(x => x.UserId == userId)
            .Include(x => x.Product)
            .ToListAsync(cancellationToken);
    }

    public Task<List<ShoppingCartItem>> GetByUserAndProductIdsAsync(string userId, IEnumerable<int> productIds, CancellationToken cancellationToken = default)
    {
        var idList = productIds.ToList();
        return Table
            .Where(x => x.UserId == userId && idList.Contains(x.ProductId))
            .ToListAsync(cancellationToken);
    }
}
