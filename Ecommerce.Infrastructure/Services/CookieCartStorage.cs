using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Models;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace Ecommerce.Infrastructure.Services;

public class CookieCartStorage : ICookieCartStorage
{
    private const string ShoppingCartCookieName = "shoppingCart";
    private const int MaxGuestCartLines = 30;

    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDataProtector _protector;

    public CookieCartStorage(IHttpContextAccessor httpContextAccessor, IDataProtectionProvider dataProtectionProvider)
    {
        _httpContextAccessor = httpContextAccessor;
        _protector = dataProtectionProvider.CreateProtector("Ecommerce.ShoppingCart.v1");
    }

    public List<CookieCartValue> GetCart()
    {
        var context = _httpContextAccessor.HttpContext;
        if (context == null || !context.Request.Cookies.TryGetValue(ShoppingCartCookieName, out var protectedValue))
            return new List<CookieCartValue>();

        try
        {
            var json = _protector.Unprotect(protectedValue);
            return (JsonConvert.DeserializeObject<List<CookieCartValue>>(json) ?? new List<CookieCartValue>())
                .Take(MaxGuestCartLines)
                .ToList();
        }
        catch
        {
            return new List<CookieCartValue>();
        }
    }

    public void SaveCart(List<CookieCartValue> items)
    {
        var context = _httpContextAccessor.HttpContext;
        if (context == null)
            return;

        var boundedItems = items.Take(MaxGuestCartLines).ToList();
        var json = JsonConvert.SerializeObject(boundedItems);
        var protectedValue = _protector.Protect(json);
        context.Response.Cookies.Append(ShoppingCartCookieName, protectedValue, new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            SameSite = SameSiteMode.Lax,
            Secure = context.Request.IsHttps,
            Expires = DateTimeOffset.UtcNow.AddDays(14),
            Path = "/"
        });
    }

    public void ClearCart()
    {
        _httpContextAccessor.HttpContext?.Response.Cookies.Delete(ShoppingCartCookieName);
    }
}
