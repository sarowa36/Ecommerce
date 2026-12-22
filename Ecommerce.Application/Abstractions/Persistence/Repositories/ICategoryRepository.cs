using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Abstractions.Persistence.Repositories;

public interface ICategoryRepository : IRepository<Category>
{
    Task<List<Category>> GetAllWithChildrenSortedAsync(bool asNoTracking = false, CancellationToken cancellationToken = default);
    Task UpdateSortIndexAsync(Dictionary<int, int> newIndex, CancellationToken cancellationToken = default);
}
