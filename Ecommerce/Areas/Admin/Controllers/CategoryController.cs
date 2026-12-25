using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.Categories;
using Ecommerce.Application.Mappings;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Areas.Admin.Controllers;

// TODO: Add [Authorize(Roles = "Admin")] before production deployment.
[Area("Admin")]
public class CategoryController : Controller
{
    private readonly ICategoryService _categoryService;
    private readonly IServiceErrorContainer _errorContainer;
    private readonly IValidator<CreateCategoryDTO> _createValidator;
    private readonly IValidator<UpdateCategoryDTO> _updateValidator;

    public CategoryController(
        ICategoryService categoryService,
        IServiceErrorContainer errorContainer,
        IValidator<CreateCategoryDTO> createValidator,
        IValidator<UpdateCategoryDTO> updateValidator)
    {
        _categoryService = categoryService;
        _errorContainer = errorContainer;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<IActionResult> GetList()
    {
        var categories = await _categoryService.GetAllAsync();
        return Ok(categories.Select(x => x.ToListValueVM()).ToList());
    }

    public async Task<IActionResult> GetListWithParentNames(int? id)
    {
        var categories = await _categoryService.GetAllWithParentNameAsync(id);
        return Ok(categories.Select(x => x.ToListValueVM()).ToList());
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateCategoryDTO model)
    {
        _errorContainer.BindValidation(await _createValidator.ValidateAsync(model));
        await _errorContainer.ExecuteAsync(() => _categoryService.CreateAsync(model.ToEntity()));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        var category = await _errorContainer.ExecuteAsync(() => _categoryService.GetAsync(id));
        return _errorContainer.IsSuccess ? Ok(category?.ToUpdateVM()) : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> Update(UpdateCategoryDTO model)
    {
        _errorContainer.BindValidation(await _updateValidator.ValidateAsync(model));
        var category = await _errorContainer.ExecuteAsync(() => _categoryService.GetAsync(model.Id));
        if (_errorContainer.IsSuccess && category != null)
            await _errorContainer.ExecuteAsync(() => _categoryService.UpdateAsync(model.ApplyTo(category)));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateSortIndex(Dictionary<int, int> sortIndex)
    {
        await _errorContainer.ExecuteAsync(() => _categoryService.UpdateSortIndexAsync(sortIndex));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _errorContainer.ExecuteAsync(() => _categoryService.DeleteAsync(id));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }
}
