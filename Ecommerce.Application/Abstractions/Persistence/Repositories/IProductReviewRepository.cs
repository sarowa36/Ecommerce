using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Abstractions.Persistence.Repositories;

public interface IProductReviewRepository : IRepository<ProductReview>
{
    Task<List<ProductReview>> GetByProductWithDetailsAsync(int productId, CancellationToken cancellationToken = default);
    Task<Dictionary<int, (double AverageRating, int ReviewCount)>> GetRatingStatsByProductIdsAsync(
        IEnumerable<int> productIds,
        CancellationToken cancellationToken = default);
    Task<ProductReviewVote?> GetVoteAsync(int reviewId, string userId, CancellationToken cancellationToken = default);
    Task AddVoteAsync(ProductReviewVote vote, CancellationToken cancellationToken = default);
    void UpdateVote(ProductReviewVote vote);
    void RemoveVote(ProductReviewVote vote);
}
