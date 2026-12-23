using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Domain.Entities;

public class ProductReviewVote : IIntIdentity
{
    public int Id { get; set; }
    public int ProductReviewId { get; set; }

    [ForeignKey(nameof(ProductReviewId))]
    public ProductReview ProductReview { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;

    public bool IsHelpful { get; set; }
}
