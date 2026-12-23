using Ecommerce.Application.Abstractions.Services;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Areas.Anonym.Controllers;

[Area("Anonym")]
public class ProductQuestionController : Controller
{
    private readonly IProductQuestionService _questionService;

    public ProductQuestionController(IProductQuestionService questionService)
    {
        _questionService = questionService;
    }

    public async Task<IActionResult> GetByProduct(int productId)
    {
        var questions = await _questionService.GetAnsweredByProductAsync(productId);
        return Ok(questions);
    }
}
