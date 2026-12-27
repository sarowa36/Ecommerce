using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Enums;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Configuration;
using MimeKit;
using System.Net.Mime;
using ContentDisposition = MimeKit.ContentDisposition;
using ContentType = MimeKit.ContentType;

namespace Ecommerce.Infrastructure.Services;

public class MailService : IMailService
{
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly IEmailTemplateRenderer _templateRenderer;
    private static readonly FileExtensionContentTypeProvider ContentTypeProvider = new();

    private sealed record InlineImage(string FilePath, string ContentId, string FileName, string MimeType);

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
        var linkedImages = CollectOrderProductImages(order.OrderItems);
        await SendMailAsync(new[] { to }, $"Siparişiniz onaylandı (#{order.Id})", body, linkedImages);
    }

    public async Task SendOrderShippedMailAsync(string to, Order order)
    {
        var body = await _templateRenderer.RenderOrderShippedEmailAsync(order);
        var linkedImages = CollectOrderProductImages(order.OrderItems);
        await SendMailAsync(new[] { to }, $"Siparişiniz kargoya verildi (#{order.Id})", body, linkedImages);
    }

    public async Task SendRefundStatusMailAsync(string to, OrderRefund refund)
    {
        var body = await _templateRenderer.RenderOrderRefundStatusEmailAsync(refund);
        var subject = refund.OrderRefundStatus switch
        {
            OrderRefundStatus.ApprovedAndWaitingDelivery => $"İade talebiniz onaylandı (#{refund.Id})",
            OrderRefundStatus.Accepted => $"İade tutarınız ödendi (#{refund.Id})",
            OrderRefundStatus.Ignored => $"İade talebiniz sonuçlandı (#{refund.Id})",
            _ => $"İade talebi bilgilendirmesi (#{refund.Id})"
        };
        await SendMailAsync(new[] { to }, subject, body);
    }

    public async Task SendPasswordResetMailAsync(ApplicationUser user, string token)
    {
        if (string.IsNullOrWhiteSpace(user.Email))
            return;

        var body = await _templateRenderer.RenderResetPasswordEmailAsync(user.Email, token);
        await SendMailAsync(new[] { user.Email }, "Şifre yenileme isteği", body);
    }

    private List<InlineImage> CollectOrderProductImages(IEnumerable<OrderItem>? orderItems)
    {
        var linkedImages = new List<InlineImage>();
        if (orderItems == null)
            return linkedImages;

        var webRoot = _webHostEnvironment.WebRootPath;
        var webRootFull = string.IsNullOrWhiteSpace(webRoot)
            ? string.Empty
            : Path.GetFullPath(webRoot).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;

        if (string.IsNullOrEmpty(webRootFull))
            return linkedImages;

        foreach (var group in orderItems.GroupBy(x => x.ProductId))
        {
            var item = group.First();
            if (string.IsNullOrWhiteSpace(item.ProductImage))
                continue;

            if (item.ProductImage.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                || item.ProductImage.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var fullPath = Path.GetFullPath(Path.Combine(webRoot, item.ProductImage.TrimStart('/', '\\')));
            if (!fullPath.StartsWith(webRootFull, StringComparison.OrdinalIgnoreCase) || !File.Exists(fullPath))
                continue;

            if (!ContentTypeProvider.TryGetContentType(fullPath, out var mimeType))
                mimeType = MediaTypeNames.Application.Octet;

            linkedImages.Add(new InlineImage(
                fullPath,
                $"product_{item.ProductId}",
                item.ProductName + Path.GetExtension(item.ProductImage),
                mimeType));
        }

        return linkedImages;
    }

    private async Task SendMailAsync(string[] tos, string subject, string body, List<InlineImage>? images = null)
    {
        var username = _configuration["Mail:Username"] ?? string.Empty;
        var password = _configuration["Mail:Password"] ?? string.Empty;
        var host = _configuration["Mail:Host"] ?? string.Empty;
        var port = _configuration.GetValue<int>("Mail:Port", 465);

        using var message = new MimeMessage();
        message.From.Add(new MailboxAddress("Salsha", username));

        foreach (var to in tos)
            message.To.Add(MailboxAddress.Parse(to));

        message.Subject = subject;

        var builder = new BodyBuilder
        {
            HtmlBody = body
        };

        var logoPath = Path.Combine(_webHostEnvironment.WebRootPath, "logo_white.png");
        if (File.Exists(logoPath))
        {
            var logoBytes = await File.ReadAllBytesAsync(logoPath);
            var logo = builder.LinkedResources.Add("logo_white.png", logoBytes, ContentType.Parse("image/png"));
            logo.ContentId = "logo_white";
            logo.ContentDisposition = new ContentDisposition(ContentDisposition.Inline);
        }

        if (images is { Count: > 0 })
        {
            foreach (var img in images)
            {
                var bytes = await File.ReadAllBytesAsync(img.FilePath);
                var resource = builder.LinkedResources.Add(img.FileName, bytes, ContentType.Parse(img.MimeType));
                resource.ContentId = img.ContentId;
                resource.ContentDisposition = new ContentDisposition(ContentDisposition.Inline);
            }
        }

        message.Body = builder.ToMessageBody();

        var socketOptions = port switch
        {
            465 => SecureSocketOptions.SslOnConnect,
            587 => SecureSocketOptions.StartTls,
            _ => SecureSocketOptions.Auto
        };

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(host, port, socketOptions);
        if (!string.IsNullOrWhiteSpace(username))
            await smtp.AuthenticateAsync(username, password);
        await smtp.SendAsync(new MailKit.SendRequest(message));
        await smtp.DisconnectAsync(quit: true);
    }
}
