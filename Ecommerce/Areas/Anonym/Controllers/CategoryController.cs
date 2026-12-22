using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.Mappings;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Areas.Anonym.Controllers;

[Area("Anonym")]
public class CategoryController : Controller
{
    private readonly ICategoryService _categoryService;
    private readonly IServiceErrorContainer _errorContainer;

    public CategoryController(ICategoryService categoryService, IServiceErrorContainer errorContainer)
    {
        _categoryService = categoryService;
        _errorContainer = errorContainer;
    }

    public async Task<IActionResult> GetList()
    {
        var categories = await _errorContainer.ExecuteAsync(() => _categoryService.GetAllAsync());
        return _errorContainer.IsSuccess
            ? Ok(categories!.Select(x => x.ToListValueVM()).ToList())
            : BadRequest(_errorContainer.Errors);
    }
}
