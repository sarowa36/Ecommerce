using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Areas.Anonym.Controllers;

[Area("Anonym")]
public class ProductController : Controller
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<IActionResult> GetList(
        [FromQuery(Name = "categories[]")] List<int>? categories,
        ProductSortByEnum sort,
        int? min,
        int? max,
        string? search,
        int page = 1,
        bool inStockOnly = false)
    {
        var (values, count) = await _productService.GetCatalogListAsync(categories, sort, min, max, search, page, inStockOnly);
        return Ok(new { values, count });
    }

    public async Task<IActionResult> Get(int id)
    {
        var product = await _productService.GetByIdAsync(id);
        return product != null ? Ok(product) : NotFound();
    }
}
