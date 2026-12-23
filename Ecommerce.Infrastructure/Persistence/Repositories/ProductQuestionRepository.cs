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
            .ToListAsync(cancellationToken);
    }

    public Task<List<ProductQuestion>> GetByUserWithProductAsync(string userId, CancellationToken cancellationToken = default)
    {
        return Table
            .Where(q => q.UserId == userId)
            .Include(q => q.Product)
            .Include(q => q.User)
            .OrderByDescending(q => q.CreateDate)
            .ToListAsync(cancellationToken);
    }

    public Task<List<ProductQuestion>> GetAllWithDetailsAsync(bool onlyUnanswered = false, CancellationToken cancellationToken = default)
    {
        IQueryable<ProductQuestion> query = Table
            .Include(q => q.Product)
            .Include(q => q.User);

        if (onlyUnanswered)
            query = query.Where(q => q.AnswerText == null || q.AnswerText == "");

        return query
            .OrderBy(q => q.AnswerText != null && q.AnswerText != "")
            .ThenByDescending(q => q.CreateDate)
            .ToListAsync(cancellationToken);
    }
}
