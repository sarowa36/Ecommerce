using Ecommerce.Application.DTOs.Questions;
using Ecommerce.Application.ViewModels.Questions;

namespace Ecommerce.Application.Abstractions.Services;

public interface IProductQuestionService
{
    Task<List<ProductQuestionVM>> GetAnsweredByProductAsync(int productId);
    Task<List<UserProductQuestionVM>> GetUserQuestionsAsync(string userId);
    Task<List<AdminProductQuestionVM>> GetAdminQuestionsAsync(bool onlyUnanswered = false);
    Task AskAsync(string userId, CreateProductQuestionDTO model);
    Task AnswerAsync(AnswerProductQuestionDTO model);
    Task DeleteAsync(int id);
}
