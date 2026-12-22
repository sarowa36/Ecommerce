using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Persistence.Repositories;

public class CustomerSaveRepository : GenericRepository<CustomerSave>, ICustomerSaveRepository
{
    public CustomerSaveRepository(AppDbContext context) : base(context)
    {
    }

    public Task<CustomerSave?> GetWithItemsAsync(int id, string userId, CancellationToken cancellationToken = default)
    {
        return Table
            .Include(x => x.Items)
                .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, cancellationToken);
    }

    public Task<List<CustomerSave>> GetListWithItemsAsync(string userId, CancellationToken cancellationToken = default)
    {
        return Table
            .Include(x => x.Items)
                .ThenInclude(x => x.Product)
            .Where(x => x.UserId == userId)
            .ToListAsync(cancellationToken);
    }
}
