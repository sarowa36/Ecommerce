using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Abstractions.Persistence.Repositories;

public interface IProductQuestionRepository : IRepository<ProductQuestion>
{
    Task<List<ProductQuestion>> GetAnsweredByProductAsync(int productId, CancellationToken cancellationToken = default);
    Task<(List<ProductQuestion> Items, int TotalCount)> GetByUserPagedWithProductAsync(
        string userId,
        int skip,
        int take,
        CancellationToken cancellationToken = default);
    Task<(List<ProductQuestion> Items, int TotalCount)> GetAllPagedWithDetailsAsync(
        bool onlyUnanswered,
        int skip,
        int take,
        CancellationToken cancellationToken = default);
}
