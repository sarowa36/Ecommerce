using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Application.Abstractions.Persistence.Repositories;

public interface IProductRepository : IRepository<Product>
{
    Task<(List<Product> Items, int TotalCount)> GetAdminPagedAsync(
        int skip,
        int take,
        string? sortKey,
        bool isDesc,
        CancellationToken cancellationToken = default);

    Task<(List<Product> Items, int TotalCount)> GetCatalogFilteredAsync(
        List<int>? categories,
        ProductSortByEnum sort,
        int? min,
        int? max,
        string? search,
        int page,
        int pageSize = 24,
        CancellationToken cancellationToken = default);

    Task<List<Product>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);
}
