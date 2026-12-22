using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;

namespace Ecommerce.Infrastructure.Services;

public class MailService : IMailService
{
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly IEmailTemplateRenderer _templateRenderer;
    private static readonly FileExtensionContentTypeProvider ContentTypeProvider = new();

    public MailService(
        IConfiguration configuration,
        IWebHostEnvironment webHostEnvironment,
        IEmailTemplateRenderer templateRenderer)
    {
        _configuration = configuration;
        _webHostEnvironment = webHostEnvironment;
        _templateRenderer = templateRenderer;
    }

    public async Task SendConfirmationMailAsync(ApplicationUser user, string token)
    {
        if (string.IsNullOrWhiteSpace(user.Email))
            return;

        var body = await _templateRenderer.RenderConfirmationEmailAsync(user.Email, token);
        await SendMailAsync(new[] { user.Email }, "Email adresinizi doğrulayınız", body);
    }

    public async Task SendApprovedOrderMailAsync(string to, Order order)
    {
        var body = await _templateRenderer.RenderOrderEmailAsync(order);
        var linkedImages = new List<LinkedResource>();

        foreach (var group in order.OrderItems.GroupBy(x => x.ProductId))
        {
            var item = group.First();
            if (string.IsNullOrWhiteSpace(item.ProductImage))
                continue;

            var fullPath = Path.Combine(_webHostEnvironment.WebRootPath, item.ProductImage.TrimStart('/', '\\'));
            if (!File.Exists(fullPath))
                continue;

            if (!ContentTypeProvider.TryGetContentType(fullPath, out var mimeType))
                mimeType = MediaTypeNames.Application.Octet;

            var resource = new LinkedResource(fullPath, mimeType)
            {
                ContentId = $"product_{item.ProductId}"
            };
            resource.ContentType.Name = item.ProductName + Path.GetExtension(item.ProductImage);
            linkedImages.Add(resource);
        }

        await SendMailAsync(new[] { to }, "Siparişiniz onaylandı", body, linkedImages);
    }

    public async Task SendPasswordResetMailAsync(ApplicationUser user, string token)
    {
        if (string.IsNullOrWhiteSpace(user.Email))
            return;

        var body = await _templateRenderer.RenderResetPasswordEmailAsync(user.Email, token);
        await SendMailAsync(new[] { user.Email }, "Şifre yenileme isteği", body);
    }

    private async Task SendMailAsync(string[] tos, string subject, string body, List<LinkedResource>? images = null)
    {
        var username = _configuration["Mail:Username"] ?? string.Empty;
        var password = _configuration["Mail:Password"] ?? string.Empty;
        var host = _configuration["Mail:Host"] ?? string.Empty;

        using var mail = new MailMessage
        {
            IsBodyHtml = true,
            Subject = subject,
            From = new MailAddress(username, "Salsha", Encoding.UTF8)
        };

        foreach (var to in tos)
            mail.To.Add(to);

        using var altView = AlternateView.CreateAlternateViewFromString(body, null, MediaTypeNames.Text.Html);
        LinkedResource? logoResource = null;

        try
        {
            var logoPath = Path.Combine(_webHostEnvironment.WebRootPath, "logo_white.png");
            if (File.Exists(logoPath))
            {
                logoResource = new LinkedResource(logoPath, "image/png")
                {
                    ContentId = "logo_white"
                };
                logoResource.ContentType.Name = "logo_white.png";
                altView.LinkedResources.Add(logoResource);
            }

            if (images is { Count: > 0 })
            {
                foreach (var img in images)
                    altView.LinkedResources.Add(img);
            }

            mail.AlternateViews.Add(altView);

            using var smtp = new SmtpClient
            {
                Credentials = new NetworkCredential(username, password),
                Port = 587,
                EnableSsl = true,
                Host = host
            };

            await smtp.SendMailAsync(mail);
        }
        finally
        {
            logoResource?.Dispose();
            if (images is { Count: > 0 })
            {
                foreach (var img in images)
                    img.Dispose();
            }
        }
    }
}
