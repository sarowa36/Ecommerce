using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Persistence.Repositories;

public class ProductReviewRepository : GenericRepository<ProductReview>, IProductReviewRepository
{
    public ProductReviewRepository(AppDbContext context) : base(context)
    {
    }

    public Task<List<ProductReview>> GetByProductWithDetailsAsync(int productId, CancellationToken cancellationToken = default)
    {
        return Table
            .Where(r => r.ProductId == productId)
            .Include(r => r.User)
            .Include(r => r.Votes)
            .OrderByDescending(r => r.CreateDate)
            .Take(50)
            .ToListAsync(cancellationToken);
    }

    public async Task<Dictionary<int, (double AverageRating, int ReviewCount)>> GetRatingStatsByProductIdsAsync(
        IEnumerable<int> productIds,
        CancellationToken cancellationToken = default)
    {
        var idList = productIds.Distinct().ToList();
        if (idList.Count == 0)
            return new Dictionary<int, (double, int)>();

        var grouped = await Table
            .Where(r => idList.Contains(r.ProductId))
            .GroupBy(r => r.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                Avg = g.Average(r => (double)r.Rating),
                Count = g.Count()
            })
            .ToListAsync(cancellationToken);

        return grouped.ToDictionary(
            x => x.ProductId,
            x => (Math.Round(x.Avg, 1), x.Count));
    }

    public Task<ProductReviewVote?> GetVoteAsync(int reviewId, string userId, CancellationToken cancellationToken = default)
    {
        return Context.ProductReviewVotes
            .FirstOrDefaultAsync(v => v.ProductReviewId == reviewId && v.UserId == userId, cancellationToken);
    }

    public async Task AddVoteAsync(ProductReviewVote vote, CancellationToken cancellationToken = default)
    {
        await Context.ProductReviewVotes.AddAsync(vote, cancellationToken);
    }

    public void UpdateVote(ProductReviewVote vote)
    {
        Context.ProductReviewVotes.Update(vote);
    }

    public void RemoveVote(ProductReviewVote vote)
    {
        Context.ProductReviewVotes.Remove(vote);
    }
}
