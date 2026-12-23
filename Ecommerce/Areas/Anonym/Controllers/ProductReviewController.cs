using Ecommerce.Application.Abstractions.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Ecommerce.Areas.Anonym.Controllers;

[Area("Anonym")]
public class ProductReviewController : Controller
{
    private readonly IProductReviewService _reviewService;

    public ProductReviewController(IProductReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    public async Task<IActionResult> GetByProduct(int productId)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var summary = await _reviewService.GetByProductAsync(productId, currentUserId);
        return Ok(summary);
    }
}
