namespace Ecommerce.Application.ViewModels.Reviews;

public class ProductReviewVM
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreateDate { get; set; }
    public int HelpfulCount { get; set; }
    public int NotHelpfulCount { get; set; }
    public bool? UserVote { get; set; }
    public bool IsOwner { get; set; }
}

public class ProductReviewSummaryVM
{
    public double AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public bool CanReview { get; set; }
    public bool HasReviewed { get; set; }
    public List<ProductReviewVM> Reviews { get; set; } = new();
}
