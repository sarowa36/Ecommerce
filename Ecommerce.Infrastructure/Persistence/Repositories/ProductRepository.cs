using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Persistence.Repositories;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<(List<Product> Items, int TotalCount)> GetAdminPagedAsync(
        int skip,
        int take,
        string? sortKey,
        bool isDesc,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Product> query = Table;

        if (!string.IsNullOrWhiteSpace(sortKey))
        {
            query = isDesc
                ? query.OrderByDescending(x => EF.Property<object>(x, sortKey))
                : query.OrderBy(x => EF.Property<object>(x, sortKey));
        }
        else
        {
            query = query.OrderBy(x => x.Id);
        }

        var totalCount = await Table.CountAsync(cancellationToken);
        var items = await query.Skip(skip).Take(take).ToListAsync(cancellationToken);
        return (items, totalCount);
    }

    public async Task<(List<Product> Items, int TotalCount)> GetCatalogFilteredAsync(
        List<int>? categories,
        ProductSortByEnum sort,
        int? min,
        int? max,
        string? search,
        int page,
        int pageSize = 24,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Product> query = Table;

        if (categories is { Count: > 0 })
            query = query.Where(x => x.CategoryId != null && categories.Contains(x.CategoryId.Value));

        if (min is > 0)
            query = query.Where(x => min < x.Price);

        if (max is > 0)
            query = query.Where(x => max > x.Price);

        if (!string.IsNullOrEmpty(search))
        {
            var pattern = $"%{search}%";
            query = query.Where(x =>
                EF.Functions.Like(x.Name, pattern)
                || EF.Functions.Like(x.Description, pattern)
                || (x.Category != null && EF.Functions.Like(x.Category.Name, pattern)));
        }

        query = sort switch
        {
            ProductSortByEnum.NewToOld => query.OrderByDescending(x => x.CreateDate),
            ProductSortByEnum.HigherRate => query
                .OrderByDescending(x => x.Reviews.Any() ? x.Reviews.Average(r => (double)r.Rating) : 0)
                .ThenByDescending(x => x.CreateDate),
            ProductSortByEnum.HigherPrice => query.OrderByDescending(x => x.Price),
            ProductSortByEnum.LowerPrice => query.OrderBy(x => x.Price),
            _ => query
        };

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return (items, totalCount);
    }

    public Task<List<Product>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
    {
        var idList = ids.ToList();
        return Table.Where(x => idList.Contains(x.Id)).ToListAsync(cancellationToken);
    }
}
