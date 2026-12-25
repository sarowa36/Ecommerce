using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Persistence.Repositories;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context)
    {
    }

    public Task<List<Category>> GetAllWithChildrenSortedAsync(bool asNoTracking = false, CancellationToken cancellationToken = default)
    {
        IQueryable<Category> query = Table.Include(x => x.Childrens).OrderBy(x => x.SortIndex);
        if (asNoTracking)
            query = query.AsNoTrackingWithIdentityResolution();

        return query.ToListAsync(cancellationToken);
    }

    public async Task UpdateSortIndexAsync(Dictionary<int, int> newIndex, CancellationToken cancellationToken = default)
    {
        foreach (var pair in newIndex)
        {
            await Table
                .Where(x => x.Id == pair.Key)
                .ExecuteUpdateAsync(s => s.SetProperty(y => y.SortIndex, pair.Value), cancellationToken);
        }
    }
}
