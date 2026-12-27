using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Ecommerce.Filters;

public class SpaAntiforgeryFilter : IAsyncAuthorizationFilter, IOrderedFilter
{
    private readonly IAntiforgery _antiforgery;

    public int Order => 1000;

    public SpaAntiforgeryFilter(IAntiforgery antiforgery)
    {
        _antiforgery = antiforgery;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var method = context.HttpContext.Request.Method;
        if (HttpMethods.IsGet(method)
            || HttpMethods.IsHead(method)
            || HttpMethods.IsOptions(method)
            || HttpMethods.IsTrace(method))
        {
            return;
        }

        // Respect [IgnoreAntiforgeryToken] on external gateway callbacks/webhooks.
        if (context.Filters.OfType<IgnoreAntiforgeryTokenAttribute>().Any()
            || context.ActionDescriptor.EndpointMetadata.OfType<IgnoreAntiforgeryTokenAttribute>().Any())
        {
            return;
        }

        try
        {
            await _antiforgery.ValidateRequestAsync(context.HttpContext);
        }
        catch (AntiforgeryValidationException)
        {
            var tokens = _antiforgery.GetAndStoreTokens(context.HttpContext);
            if (!string.IsNullOrEmpty(tokens.RequestToken))
            {
                context.HttpContext.Response.Cookies.Append("XSRF-TOKEN", tokens.RequestToken, new CookieOptions
                {
                    HttpOnly = false,
                    IsEssential = true,
                    SameSite = SameSiteMode.Lax,
                    Secure = context.HttpContext.Request.IsHttps,
                    Path = "/"
                });
            }

            context.Result = new BadRequestObjectResult(new
            {
                modelOnly = "Security token refreshed. Please try your action again.",
                antiforgeryRequired = true
            });
        }
    }
}
