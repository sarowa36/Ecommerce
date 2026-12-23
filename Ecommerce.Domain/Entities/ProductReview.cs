using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Domain.Entities;

public class ProductReview : IIntIdentity, ICreateDate, ISoftDeletable
{
    public int Id { get; set; }
    public int ProductId { get; set; }

    [ForeignKey(nameof(ProductId))]
    public Product Product { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;

    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreateDate { get; set; }
    public bool IsDeleted { get; set; }
    public List<ProductReviewVote> Votes { get; set; } = new();
}
