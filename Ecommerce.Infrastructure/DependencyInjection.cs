using Ecommerce.Application.Abstractions.Persistence;
using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Models;
using Ecommerce.Domain.Entities;
using System.Globalization;
using Ecommerce.Infrastructure.Identity;
using Ecommerce.Infrastructure.Persistence;
using Ecommerce.Infrastructure.Persistence.Interceptors;
using Ecommerce.Infrastructure.Persistence.Repositories;
using Ecommerce.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ecommerce.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddDataProtection();

        // Persistence
        services.AddSingleton<SoftDeletableInterceptor>();
        services.AddDbContext<AppDbContext>((sp, options) =>
        {
            options.UseSqlServer(configuration.GetConnectionString("Default"));
            options.AddInterceptors(sp.GetRequiredService<SoftDeletableInterceptor>());
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderItemRepository, OrderItemRepository>();
        services.AddScoped<IOrderRefundRepository, OrderRefundRepository>();
        services.AddScoped<IShoppingCartItemRepository, ShoppingCartItemRepository>();
        services.AddScoped<IUserAddressRepository, UserAddressRepository>();
        services.AddScoped<ICustomerSaveRepository, CustomerSaveRepository>();
        services.AddScoped<ICustomerSaveItemRepository, CustomerSaveItemRepository>();
        services.AddScoped<IProductReviewRepository, ProductReviewRepository>();
        services.AddScoped<IProductQuestionRepository, ProductQuestionRepository>();
        services.AddScoped<IContactMessageRepository, ContactMessageRepository>();
        services.AddScoped<ICouponRepository, CouponRepository>();

        var shippingOptions = new ShippingPricingOptions();
        if (decimal.TryParse(configuration["Shipping:StandardFee"], NumberStyles.Number, CultureInfo.InvariantCulture, out var stdFee) && stdFee >= 0m)
            shippingOptions.StandardShippingFee = stdFee;
        if (decimal.TryParse(configuration["Shipping:FreeShippingThreshold"], NumberStyles.Number, CultureInfo.InvariantCulture, out var freeThreshold) && freeThreshold >= 0m)
            shippingOptions.FreeShippingThreshold = freeThreshold;
        services.AddSingleton(shippingOptions);

        // Identity & Auth
        services.Configure<IdentityOptions>(options =>
        {
            options.SignIn.RequireConfirmedEmail = true;
            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        });

        services.Configure<SecurityStampValidatorOptions>(options =>
        {
            options.ValidationInterval = TimeSpan.FromMinutes(5);
        });

        services.AddAuthentication(IdentityConstants.ApplicationScheme)
            .AddIdentityCookies(options =>
            {
                options.ApplicationCookie?.Configure(opt =>
                {
                    opt.LoginPath = "/Login";
                    opt.Cookie.HttpOnly = true;
                    opt.Cookie.SameSite = SameSiteMode.Lax;
                    opt.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                    opt.ExpireTimeSpan = TimeSpan.FromDays(7);
                    opt.SlidingExpiration = true;
                    opt.Events.OnRedirectToLogin = OnRedirectToLoginAsync;
                    opt.Events.OnRedirectToAccessDenied = OnRedirectToAccessDeniedAsync;
                });
            });

        services.AddAuthorization();

        services.AddIdentityCore<ApplicationUser>()
            .AddRoles<IdentityRole>()
            .AddSignInManager()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<IRoleService, RoleService>();

        // External & Platform Services
        services.AddSingleton<ICitiesAndDistrictsProvider, CitiesAndDistrictsProvider>();
        services.AddScoped<IMailService, MailService>();
        services.AddScoped<IPaymentService, IyziPayService>();
        services.AddScoped<IFileStorageService, LocalFileStorageService>();
        services.AddScoped<ICookieCartStorage, CookieCartStorage>();

        return services;
    }

    private static async Task OnRedirectToLoginAsync(RedirectContext<CookieAuthenticationOptions> context)
    {
        if (context.Request.Headers.Referer.Count > 0 &&
            Uri.TryCreate(context.Request.Headers.Referer.ToString(), UriKind.Absolute, out var refererPathUri))
        {
            var refererPath = refererPathUri.PathAndQuery;
            var redirectUriBuilder = new UriBuilder(context.RedirectUri);
            if (refererPathUri.AbsolutePath != redirectUriBuilder.Uri.AbsolutePath)
            {
                redirectUriBuilder.Query = QueryString.Create(context.Options.ReturnUrlParameter, refererPath).Value;
                context.RedirectUri = redirectUriBuilder.Uri.AbsoluteUri;
            }
        }

        context.Response.StatusCode = StatusCodes.Status302Found;
        await context.Response.WriteAsJsonAsync(new { redirect = context.RedirectUri });
    }

    private static async Task OnRedirectToAccessDeniedAsync(RedirectContext<CookieAuthenticationOptions> context)
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        await context.Response.WriteAsJsonAsync(new { modelOnly = "You do not have permission to perform this action." });
    }
}
