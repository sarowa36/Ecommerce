using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Ecommerce.Services;

public class RazorEmailTemplateRenderer : IEmailTemplateRenderer
{
    private readonly IRazorViewEngine _viewEngine;
    private readonly ITempDataProvider _tempDataProvider;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IServiceProvider _serviceProvider;

    public RazorEmailTemplateRenderer(
        IRazorViewEngine viewEngine,
        ITempDataProvider tempDataProvider,
        IHttpContextAccessor httpContextAccessor,
        IServiceProvider serviceProvider)
    {
        _viewEngine = viewEngine;
        _tempDataProvider = tempDataProvider;
        _httpContextAccessor = httpContextAccessor;
        _serviceProvider = serviceProvider;
    }

    public Task<string> RenderConfirmationEmailAsync(string userId, string token)
    {
        var viewData = new Dictionary<string, object?>
        {
            ["userId"] = userId,
            ["token"] = token
        };
        return RenderViewAsync("/Views/Email/ConfirmationEmail.cshtml", model: null, viewData);
    }

    public Task<string> RenderOrderEmailAsync(Order order)
    {
        return RenderViewAsync("/Views/Email/OrderEmail.cshtml", model: order);
    }

    public Task<string> RenderOrderShippedEmailAsync(Order order)
    {
        return RenderViewAsync("/Views/Email/OrderShippedEmail.cshtml", model: order);
    }

    public Task<string> RenderOrderRefundStatusEmailAsync(OrderRefund refund)
    {
        return RenderViewAsync("/Views/Email/OrderRefundStatusEmail.cshtml", model: refund);
    }

    public Task<string> RenderResetPasswordEmailAsync(string userId, string token)
    {
        var viewData = new Dictionary<string, object?>
        {
            ["userId"] = userId,
            ["token"] = token
        };
        return RenderViewAsync("/Views/Email/ResetPasswordEmail.cshtml", model: null, viewData);
    }

    private async Task<string> RenderViewAsync(string viewPath, object? model, Dictionary<string, object?>? extraViewData = null)
    {
        var httpContext = _httpContextAccessor.HttpContext ?? new DefaultHttpContext
        {
            RequestServices = _serviceProvider
        };

        var routeData = new RouteData();
        routeData.Values["controller"] = "Email";

        var actionContext = new ActionContext(httpContext, routeData, new ActionDescriptor());
        var viewResult = _viewEngine.GetView(executingFilePath: null, viewPath: viewPath, isMainPage: true);

        if (!viewResult.Success)
            throw new InvalidOperationException($"Email view '{viewPath}' could not be found.");

        var viewDictionary = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary())
        {
            Model = model
        };

        if (extraViewData != null)
        {
            foreach (var kvp in extraViewData)
                viewDictionary[kvp.Key] = kvp.Value;
        }

        var tempData = new TempDataDictionary(httpContext, _tempDataProvider);
        await using var writer = new StringWriter();
        var viewContext = new ViewContext(
            actionContext,
            viewResult.View,
            viewDictionary,
            tempData,
            writer,
            new HtmlHelperOptions());

        await viewResult.View.RenderAsync(viewContext);
        return writer.ToString();
    }
}
