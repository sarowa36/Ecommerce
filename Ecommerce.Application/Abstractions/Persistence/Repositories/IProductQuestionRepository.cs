using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Abstractions.Persistence.Repositories;

public interface IProductQuestionRepository : IRepository<ProductQuestion>
{
    Task<List<ProductQuestion>> GetAnsweredByProductAsync(int productId, CancellationToken cancellationToken = default);
    Task<List<ProductQuestion>> GetByUserWithProductAsync(string userId, CancellationToken cancellationToken = default);
    Task<List<ProductQuestion>> GetAllWithDetailsAsync(bool onlyUnanswered = false, CancellationToken cancellationToken = default);
}
