using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Ecommerce.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddValidatorsFromAssembly(assembly);

        services.AddScoped<IServiceErrorContainer, ServiceErrorContainer>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IOrderRefundService, OrderRefundService>();
        services.AddScoped<IShoppingCartService, ShoppingCartService>();
        services.AddScoped<IUserAddressService, UserAddressService>();
        services.AddScoped<ICustomerSaveService, CustomerSaveService>();
        services.AddScoped<IProductReviewService, ProductReviewService>();
        services.AddScoped<IProductQuestionService, ProductQuestionService>();
        services.AddScoped<IContactService, ContactService>();
        services.AddScoped<ICouponService, CouponService>();

        return services;
    }
}
