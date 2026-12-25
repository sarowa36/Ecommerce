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
        var normalizedKey = sortKey?.Trim().ToLowerInvariant();

        query = normalizedKey switch
        {
            "name" => isDesc ? query.OrderByDescending(x => x.Name) : query.OrderBy(x => x.Name),
            "price" => isDesc ? query.OrderByDescending(x => x.Price) : query.OrderBy(x => x.Price),
            "createdate" => isDesc ? query.OrderByDescending(x => x.CreateDate) : query.OrderBy(x => x.CreateDate),
            "id" => isDesc ? query.OrderByDescending(x => x.Id) : query.OrderBy(x => x.Id),
            _ => query.OrderBy(x => x.Id)
        };

        var totalCount = await Table.CountAsync(cancellationToken);
        if (take > 0)
            query = query.Skip(Math.Max(0, skip)).Take(take);

        var items = await query.ToListAsync(cancellationToken);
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

        if (min is >= 0)
            query = query.Where(x => x.Price >= min.Value);

        if (max is > 0)
            query = query.Where(x => x.Price <= max.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var escaped = EscapeLikePattern(search.Trim());
            var pattern = $"%{escaped}%";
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
            _ => query.OrderByDescending(x => x.CreateDate)
        };

        var safePage = Math.Max(1, page);
        var safePageSize = Math.Max(1, pageSize);
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.Skip((safePage - 1) * safePageSize).Take(safePageSize).ToListAsync(cancellationToken);
        return (items, totalCount);
    }

    public Task<List<Product>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
    {
        var idList = ids.Distinct().ToList();
        return Table.Where(x => idList.Contains(x.Id)).ToListAsync(cancellationToken);
    }

    private static string EscapeLikePattern(string input) =>
        input
            .Replace("[", "[[]", StringComparison.Ordinal)
            .Replace("%", "[%]", StringComparison.Ordinal)
            .Replace("_", "[_]", StringComparison.Ordinal);
}
