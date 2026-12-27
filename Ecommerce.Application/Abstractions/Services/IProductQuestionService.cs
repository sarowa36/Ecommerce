using Ecommerce.Application.DTOs.Questions;
using Ecommerce.Application.ViewModels.Questions;

namespace Ecommerce.Application.Abstractions.Services;

public interface IProductQuestionService
{
    Task<List<ProductQuestionVM>> GetAnsweredByProductAsync(int productId);
    Task<(List<UserProductQuestionVM> Values, int TotalCount)> GetUserQuestionsPagedAsync(string userId, int page = 1, int pageSize = 20);
    Task<(List<AdminProductQuestionVM> Values, int TotalCount)> GetAdminQuestionsPagedAsync(bool onlyUnanswered = false, int page = 1, int pageSize = 20);
    Task AskAsync(string userId, CreateProductQuestionDTO model);
    Task AnswerAsync(AnswerProductQuestionDTO model);
    Task DeleteAsync(int id);
}
