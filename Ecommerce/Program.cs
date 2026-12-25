using Ecommerce.Application;
using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Infrastructure;
using Ecommerce.Services;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllersWithViews()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
        options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
    });

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<IEmailTemplateRenderer, RazorEmailTemplateRenderer>();

builder.Services.AddSpaStaticFiles(options =>
{
    options.RootPath = "dist";
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("iyzico", policy =>
    {
        policy
            .WithOrigins("https://sandbox-api.iyzipay.com", "https://api.iyzipay.com")
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

var app = builder.Build();

// Ensure default Identity roles exist on startup so registration never fails on a fresh DB.
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    foreach (var roleName in new[] { "User", "Admin" })
    {
        if (!await roleManager.RoleExistsAsync(roleName))
            await roleManager.CreateAsync(new IdentityRole(roleName));
    }
}

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
    app.UseSpaStaticFiles();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseCors("iyzico");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute("defaultArea", "api/{area}/{controller}/{action}/{id?}");
app.MapControllerRoute("defaultController", "api/{controller}/{action}/{id?}");

app.MapWhen(
    context => !context.Request.Path.StartsWithSegments("/api"),
    spaApp =>
    {
        spaApp.UseSpa(options =>
        {
            if (app.Environment.IsDevelopment())
                options.UseProxyToSpaDevelopmentServer("http://localhost:5173/");
        });
    });

app.Run();
