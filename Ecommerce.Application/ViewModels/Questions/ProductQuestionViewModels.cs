namespace Ecommerce.Application.ViewModels.Questions;

public class ProductQuestionVM
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string QuestionText { get; set; } = string.Empty;
    public string? AnswerText { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime? AnsweredAt { get; set; }
}

public class UserProductQuestionVM : ProductQuestionVM
{
    public string ProductName { get; set; } = string.Empty;
    public string? ProductImage { get; set; }
}

public class AdminProductQuestionVM : UserProductQuestionVM
{
    public string UserEmail { get; set; } = string.Empty;
}
