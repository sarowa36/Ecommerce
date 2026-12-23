using Ecommerce.Application.DTOs.Reviews;
using Ecommerce.Application.ViewModels.Reviews;

namespace Ecommerce.Application.Abstractions.Services;

public interface IProductReviewService
{
    Task<ProductReviewSummaryVM> GetByProductAsync(int productId, string? currentUserId = null);
    Task CreateAsync(string userId, CreateProductReviewDTO model);
    Task DeleteAsync(string userId, int reviewId);
    Task VoteAsync(string userId, VoteProductReviewDTO model);
}
