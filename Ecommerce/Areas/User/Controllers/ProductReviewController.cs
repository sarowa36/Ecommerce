using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.Reviews;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Areas.User.Controllers;

[Area("User")]
[Authorize(Roles = "User")]
public class ProductReviewController : Controller
{
    private readonly IProductReviewService _reviewService;
    private readonly IIdentityService _identityService;
    private readonly IServiceErrorContainer _errorContainer;
    private readonly IValidator<CreateProductReviewDTO> _createValidator;

    public ProductReviewController(
        IProductReviewService reviewService,
        IIdentityService identityService,
        IServiceErrorContainer errorContainer,
        IValidator<CreateProductReviewDTO> createValidator)
    {
        _reviewService = reviewService;
        _identityService = identityService;
        _errorContainer = errorContainer;
        _createValidator = createValidator;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateProductReviewDTO model)
    {
        _errorContainer.BindValidation(await _createValidator.ValidateAsync(model));
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        await _errorContainer.ExecuteAsync(() => _reviewService.CreateAsync(user!.Id, model));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        await _errorContainer.ExecuteAsync(() => _reviewService.DeleteAsync(user!.Id, id));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> Vote(VoteProductReviewDTO model)
    {
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        await _errorContainer.ExecuteAsync(() => _reviewService.VoteAsync(user!.Id, model));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }
}
