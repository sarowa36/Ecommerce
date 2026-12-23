namespace Ecommerce.Application.DTOs.Reviews;

public class CreateProductReviewDTO
{
    public int ProductId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
}

public class VoteProductReviewDTO
{
    public int ReviewId { get; set; }
    public bool IsHelpful { get; set; }
}
