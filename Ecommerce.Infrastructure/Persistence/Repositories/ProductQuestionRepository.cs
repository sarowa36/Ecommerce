using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Persistence.Repositories;

public class ProductQuestionRepository : GenericRepository<ProductQuestion>, IProductQuestionRepository
{
    public ProductQuestionRepository(AppDbContext context) : base(context)
    {
    }

    public Task<List<ProductQuestion>> GetAnsweredByProductAsync(int productId, CancellationToken cancellationToken = default)
    {
        return Table
            .Where(q => q.ProductId == productId && q.AnswerText != null && q.AnswerText != "")
            .Include(q => q.User)
            .OrderByDescending(q => q.AnsweredAt ?? q.CreateDate)
            .Take(50)
            .ToListAsync(cancellationToken);
    }

    public async Task<(List<ProductQuestion> Items, int TotalCount)> GetByUserPagedWithProductAsync(
        string userId,
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        var baseQuery = Table.Where(q => q.UserId == userId);
        var totalCount = await baseQuery.CountAsync(cancellationToken);

        var items = await baseQuery
            .Include(q => q.Product)
            .Include(q => q.User)
            .OrderByDescending(q => q.CreateDate)
            .Skip(Math.Max(0, skip))
            .Take(Math.Clamp(take, 1, 100))
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<(List<ProductQuestion> Items, int TotalCount)> GetAllPagedWithDetailsAsync(
        bool onlyUnanswered,
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        IQueryable<ProductQuestion> baseQuery = Table;
        if (onlyUnanswered)
            baseQuery = baseQuery.Where(q => q.AnswerText == null || q.AnswerText == "");

        var totalCount = await baseQuery.CountAsync(cancellationToken);
        var items = await baseQuery
            .Include(q => q.Product)
            .Include(q => q.User)
            .OrderBy(q => q.AnswerText != null && q.AnswerText != "")
            .ThenByDescending(q => q.CreateDate)
            .Skip(Math.Max(0, skip))
            .Take(Math.Clamp(take, 1, 100))
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}
