using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.Questions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Areas.Admin.Controllers;

// TODO: Add [Authorize(Roles = "Admin")] before production deployment.
[Area("Admin")]
public class ProductQuestionController : Controller
{
    private readonly IProductQuestionService _questionService;
    private readonly IServiceErrorContainer _errorContainer;
    private readonly IValidator<AnswerProductQuestionDTO> _answerValidator;

    public ProductQuestionController(
        IProductQuestionService questionService,
        IServiceErrorContainer errorContainer,
        IValidator<AnswerProductQuestionDTO> answerValidator)
    {
        _questionService = questionService;
        _errorContainer = errorContainer;
        _answerValidator = answerValidator;
    }

    public async Task<IActionResult> GetList(bool onlyUnanswered = false, int page = 1, int pageSize = 20)
    {
        var (values, count) = await _questionService.GetAdminQuestionsPagedAsync(onlyUnanswered, page, pageSize);
        return Ok(new { values, count });
    }

    [HttpPost]
    public async Task<IActionResult> Answer(AnswerProductQuestionDTO model)
    {
        _errorContainer.BindValidation(await _answerValidator.ValidateAsync(model));
        await _errorContainer.ExecuteAsync(() => _questionService.AnswerAsync(model));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _errorContainer.ExecuteAsync(() => _questionService.DeleteAsync(id));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }
}
