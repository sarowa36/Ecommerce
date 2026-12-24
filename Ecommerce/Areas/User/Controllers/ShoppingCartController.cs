using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.ShoppingCart;
using Ecommerce.Application.Mappings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Areas.User.Controllers;

[Area("User")]
[Authorize(Roles = "User")]
public class ShoppingCartController : Controller
{
    private readonly IShoppingCartService _shoppingCartService;
    private readonly IIdentityService _identityService;
    private readonly IServiceErrorContainer _errorContainer;

    public ShoppingCartController(
        IShoppingCartService shoppingCartService,
        IServiceErrorContainer errorContainer,
        IIdentityService identityService)
    {
        _shoppingCartService = shoppingCartService;
        _errorContainer = errorContainer;
        _identityService = identityService;
    }

    [HttpPost]
    public async Task<IActionResult> AddOrUpdate(AddOrUpdateCartItemDTO model)
    {
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        await _errorContainer.ExecuteAsync(() =>
            _shoppingCartService.AddOrUpdateAsync(
                user!,
                model.ProductId,
                model.Quantity,
                model.Variation ?? new Dictionary<string, string>()));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateQuantity(int cartId, int quantity)
    {
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        await _errorContainer.ExecuteAsync(() => _shoppingCartService.UpdateCartItemQuantityAsync(user!, cartId, quantity));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int cartId)
    {
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        await _errorContainer.ExecuteAsync(() => _shoppingCartService.DeleteCartItemAsync(user!, cartId));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    public async Task<IActionResult> GetList()
    {
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        var response = await _errorContainer.ExecuteAsync(() => _shoppingCartService.GetListAsync(user!));
        return _errorContainer.IsSuccess
            ? Ok(response!.Select(x => x.ToVM()).ToList())
            : BadRequest(_errorContainer.Errors);
    }
}
