using Ecommerce.Application.Abstractions.Persistence;
using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.Questions;
using Ecommerce.Application.Mappings;
using Ecommerce.Application.ViewModels.Questions;
using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Services;

public class ProductQuestionService : IProductQuestionService
{
    private readonly IProductQuestionRepository _questionRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IServiceErrorContainer _errorContainer;

    public ProductQuestionService(
        IProductQuestionRepository questionRepository,
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        IServiceErrorContainer errorContainer)
    {
        _questionRepository = questionRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _errorContainer = errorContainer;
    }

    public async Task<List<ProductQuestionVM>> GetAnsweredByProductAsync(int productId)
    {
        var items = await _questionRepository.GetAnsweredByProductAsync(productId);
        return items.Select(x => x.ToVM()).ToList();
    }

    public async Task<List<UserProductQuestionVM>> GetUserQuestionsAsync(string userId)
    {
        var items = await _questionRepository.GetByUserWithProductAsync(userId);
        return items.Select(x => x.ToUserVM()).ToList();
    }

    public async Task<List<AdminProductQuestionVM>> GetAdminQuestionsAsync(bool onlyUnanswered = false)
    {
        var items = await _questionRepository.GetAllWithDetailsAsync(onlyUnanswered);
        return items.Select(x => x.ToAdminVM()).ToList();
    }

    public async Task AskAsync(string userId, CreateProductQuestionDTO model)
    {
        if (!await _productRepository.AnyAsync(p => p.Id == model.ProductId))
        {
            _errorContainer.AddModelOnlyError("Product not found.");
            return;
        }

        var question = new ProductQuestion
        {
            ProductId = model.ProductId,
            UserId = userId,
            QuestionText = model.QuestionText.Trim()
        };

        await _questionRepository.AddAsync(question);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task AnswerAsync(AnswerProductQuestionDTO model)
    {
        var question = await _questionRepository.GetByIdAsync(model.Id);
        if (question == null)
        {
            _errorContainer.AddModelOnlyError("Question not found.");
            return;
        }

        question.AnswerText = model.AnswerText.Trim();
        question.AnsweredAt = DateTime.Now;
        _questionRepository.Update(question);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var removed = await _questionRepository.RemoveByIdAsync(id);
        if (!removed)
        {
            _errorContainer.AddModelOnlyError("Question not found.");
            return;
        }

        await _unitOfWork.SaveChangesAsync();
    }
}
