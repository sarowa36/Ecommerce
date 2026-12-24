using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.ShoppingCart;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Areas.Anonym.Controllers;

[Area("Anonym")]
public class ShoppingCartController : Controller
{
    private readonly IShoppingCartService _shoppingCartService;
    private readonly IServiceErrorContainer _errorContainer;

    public ShoppingCartController(IShoppingCartService shoppingCartService, IServiceErrorContainer errorContainer)
    {
        _shoppingCartService = shoppingCartService;
        _errorContainer = errorContainer;
    }

    [HttpPost]
    public async Task<IActionResult> AddOrUpdate(AddOrUpdateCartItemDTO model)
    {
        await _errorContainer.ExecuteAsync(() =>
            _shoppingCartService.AddOrUpdateToCookieAsync(
                model.ProductId,
                model.Quantity,
                model.Variation ?? new Dictionary<string, string>()));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateQuantity(string cartId, int quantity)
    {
        await _errorContainer.ExecuteAsync(() => _shoppingCartService.UpdateCookieCartItemQuantityAsync(cartId, quantity));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(string cartId)
    {
        await _errorContainer.ExecuteAsync(() => _shoppingCartService.DeleteCookieCartItemAsync(cartId));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    public async Task<IActionResult> GetList()
    {
        var response = await _errorContainer.ExecuteAsync(() => _shoppingCartService.GetListFromCookieAsync());
        return _errorContainer.IsSuccess ? Ok(response) : BadRequest(_errorContainer.Errors);
    }
}
