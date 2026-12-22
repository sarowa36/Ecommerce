using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Persistence.Repositories;

public class CustomerSaveItemRepository : GenericRepository<CustomerSaveItem>, ICustomerSaveItemRepository
{
    public CustomerSaveItemRepository(AppDbContext context) : base(context)
    {
    }

    public Task<CustomerSaveItem?> GetByUserSaveAndProductAsync(string userId, int saveId, int productId, CancellationToken cancellationToken = default)
    {
        return Table.FirstOrDefaultAsync(
            x => x.CustomerSaveId == saveId && x.ProductId == productId && x.CustomerSave.UserId == userId,
            cancellationToken);
    }
}
