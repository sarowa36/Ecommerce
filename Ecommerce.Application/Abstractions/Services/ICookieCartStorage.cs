using Ecommerce.Application.Common.Models;

namespace Ecommerce.Application.Abstractions.Services;

public interface ICookieCartStorage
{
    List<CookieCartValue> GetCart();
    void SaveCart(List<CookieCartValue> items);
    void ClearCart();
}
