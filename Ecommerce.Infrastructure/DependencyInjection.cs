using Ecommerce.Application.Abstractions.Persistence;
using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Domain.Entities;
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

        // Identity & Auth
        services.Configure<IdentityOptions>(options =>
        {
            options.SignIn.RequireConfirmedEmail = true;
        });

        services.AddAuthentication(IdentityConstants.ApplicationScheme)
            .AddIdentityCookies(options =>
            {
                options.ApplicationCookie?.Configure(opt =>
                {
                    opt.LoginPath = "/Login";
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
