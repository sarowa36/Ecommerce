using Ecommerce.Application.Abstractions.Persistence;
using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.Reviews;
using Ecommerce.Application.Mappings;
using Ecommerce.Application.ViewModels.Reviews;
using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Services;

public class ProductReviewService : IProductReviewService
{
    private readonly IProductReviewRepository _reviewRepository;
    private readonly IProductRepository _productRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IServiceErrorContainer _errorContainer;

    public ProductReviewService(
        IProductReviewRepository reviewRepository,
        IProductRepository productRepository,
        IOrderRepository orderRepository,
        IUnitOfWork unitOfWork,
        IServiceErrorContainer errorContainer)
    {
        _reviewRepository = reviewRepository;
        _productRepository = productRepository;
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
        _errorContainer = errorContainer;
    }

    public async Task<ProductReviewSummaryVM> GetByProductAsync(int productId, string? currentUserId = null)
    {
        var reviews = await _reviewRepository.GetByProductWithDetailsAsync(productId);
        var hasReviewed = !string.IsNullOrEmpty(currentUserId) && reviews.Any(r => r.UserId == currentUserId);
        var canReview = !string.IsNullOrEmpty(currentUserId)
            && !hasReviewed
            && await _orderRepository.HasUserDeliveredProductAsync(currentUserId, productId);

        var avgRating = reviews.Count > 0 ? Math.Round(reviews.Average(r => r.Rating), 1) : 0;

        return new ProductReviewSummaryVM
        {
            AverageRating = avgRating,
            ReviewCount = reviews.Count,
            CanReview = canReview,
            HasReviewed = hasReviewed,
            Reviews = reviews.Select(r => r.ToVM(currentUserId)).ToList()
        };
    }

    public async Task CreateAsync(string userId, CreateProductReviewDTO model)
    {
        if (!await _productRepository.AnyAsync(p => p.Id == model.ProductId))
        {
            _errorContainer.AddModelOnlyError("Product not found.");
            return;
        }

        if (!await _orderRepository.HasUserDeliveredProductAsync(userId, model.ProductId))
        {
            _errorContainer.AddModelOnlyError("Only customers who have received this product can leave a review.");
            return;
        }

        if (await _reviewRepository.AnyAsync(r => r.ProductId == model.ProductId && r.UserId == userId))
        {
            _errorContainer.AddModelOnlyError("You have already reviewed this product.");
            return;
        }

        var review = new ProductReview
        {
            ProductId = model.ProductId,
            UserId = userId,
            Rating = model.Rating,
            Comment = model.Comment.Trim()
        };

        await _reviewRepository.AddAsync(review);
        try
        {
            await _unitOfWork.SaveChangesAsync();
        }
        catch (Exception ex) when (ex.GetType().Name == "DbUpdateException")
        {
            _errorContainer.AddModelOnlyError("You have already reviewed this product.");
        }
    }

    public async Task DeleteAsync(string userId, int reviewId)
    {
        var review = await _reviewRepository.FirstOrDefaultAsync(r => r.Id == reviewId && r.UserId == userId);
        if (review == null)
        {
            _errorContainer.AddModelOnlyError("Review not found.");
            return;
        }

        _reviewRepository.Remove(review);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task VoteAsync(string userId, VoteProductReviewDTO model)
    {
        var review = await _reviewRepository.FirstOrDefaultAsync(r => r.Id == model.ReviewId);
        if (review == null)
        {
            _errorContainer.AddModelOnlyError("Review not found.");
            return;
        }

        if (review.UserId == userId)
        {
            _errorContainer.AddModelOnlyError("You cannot vote on your own review.");
            return;
        }

        var existingVote = await _reviewRepository.GetVoteAsync(model.ReviewId, userId);
        if (existingVote == null)
        {
            await _reviewRepository.AddVoteAsync(new ProductReviewVote
            {
                ProductReviewId = model.ReviewId,
                UserId = userId,
                IsHelpful = model.IsHelpful
            });
        }
        else if (existingVote.IsHelpful == model.IsHelpful)
        {
            _reviewRepository.RemoveVote(existingVote);
        }
        else
        {
            existingVote.IsHelpful = model.IsHelpful;
            _reviewRepository.UpdateVote(existingVote);
        }

        try
        {
            await _unitOfWork.SaveChangesAsync();
        }
        catch (Exception ex) when (ex.GetType().Name == "DbUpdateException")
        {
            _errorContainer.AddModelOnlyError("Your vote could not be saved due to a concurrent update. Please try again.");
        }
    }
}
