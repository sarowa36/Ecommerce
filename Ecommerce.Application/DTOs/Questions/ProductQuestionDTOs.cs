namespace Ecommerce.Application.DTOs.Questions;

public class CreateProductQuestionDTO
{
    public int ProductId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
}

public class AnswerProductQuestionDTO
{
    public int Id { get; set; }
    public string AnswerText { get; set; } = string.Empty;
}
