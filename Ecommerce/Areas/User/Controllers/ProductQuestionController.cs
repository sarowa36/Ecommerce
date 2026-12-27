using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.Questions;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Areas.User.Controllers;

[Area("User")]
[Authorize(Roles = "User")]
public class ProductQuestionController : Controller
{
    private readonly IProductQuestionService _questionService;
    private readonly IIdentityService _identityService;
    private readonly IServiceErrorContainer _errorContainer;
    private readonly IValidator<CreateProductQuestionDTO> _askValidator;

    public ProductQuestionController(
        IProductQuestionService questionService,
        IIdentityService identityService,
        IServiceErrorContainer errorContainer,
        IValidator<CreateProductQuestionDTO> askValidator)
    {
        _questionService = questionService;
        _identityService = identityService;
        _errorContainer = errorContainer;
        _askValidator = askValidator;
    }

    [HttpPost]
    public async Task<IActionResult> Ask(CreateProductQuestionDTO model)
    {
        _errorContainer.BindValidation(await _askValidator.ValidateAsync(model));
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        await _errorContainer.ExecuteAsync(() => _questionService.AskAsync(user!.Id, model));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    public async Task<IActionResult> GetMyQuestions(int page = 1, int pageSize = 20)
    {
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        var paged = await _errorContainer.ExecuteAsync(() => _questionService.GetUserQuestionsPagedAsync(user!.Id, page, pageSize));
        return _errorContainer.IsSuccess
            ? Ok(new { values = paged.Values, count = paged.TotalCount })
            : BadRequest(_errorContainer.Errors);
    }
}
