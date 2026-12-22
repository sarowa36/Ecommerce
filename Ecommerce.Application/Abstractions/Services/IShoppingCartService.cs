using Ecommerce.Application.ViewModels.ShoppingCart;
using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Abstractions.Services;

public interface IShoppingCartService
{
    Task AddOrUpdateToCookieAsync(int productId, int quantity, Dictionary<string, string> variation);
    Task UpdateCookieCartItemQuantityAsync(string cartId, int quantity);
    Task DeleteCookieCartItemAsync(string cartId);
    Task<List<AnonymShoppingCartListValueVM>> GetListFromCookieAsync();
    Task AddOrUpdateAsync(ApplicationUser user, int productId, int quantity, Dictionary<string, string> variation);
    Task UpdateCartItemQuantityAsync(ApplicationUser user, int cartId, int quantity);
    Task DeleteCartItemAsync(ApplicationUser user, int id);
    Task CookieCartConvertToDbCartAsync(ApplicationUser user);
    Task<List<ShoppingCartItem>> GetListAsync(ApplicationUser user);
    Task SetEmptyToCartAsync(string userId);
}
