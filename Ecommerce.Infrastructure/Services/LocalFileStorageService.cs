using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Models;
using Microsoft.AspNetCore.Hosting;
using SkiaSharp;

namespace Ecommerce.Infrastructure.Services;

public class LocalFileStorageService : IFileStorageService
{
    private const int MaxImageWidth = 1920;
    private const int MaxImageHeight = 1080;

    private readonly IWebHostEnvironment _webHostEnvironment;

    public LocalFileStorageService(IWebHostEnvironment webHostEnvironment)
    {
        _webHostEnvironment = webHostEnvironment;
    }

    public async Task<string> SaveFileAsync(FileUploadItem file, string relativeFolder)
    {
        if (file.Content == null || file.Length <= 2 || string.IsNullOrWhiteSpace(file.FileName) || relativeFolder.Length <= 4)
            return string.Empty;

        var safeFileName = Path.GetFileName(file.FileName);
        var baseFolder = Path.Combine(_webHostEnvironment.WebRootPath, relativeFolder);
        Directory.CreateDirectory(baseFolder);

        string uniqueFolder;
        string uniqueId;
        do
        {
            uniqueId = Guid.NewGuid().ToString();
            uniqueFolder = Path.Combine(baseFolder, uniqueId);
        } while (Directory.Exists(uniqueFolder));

        Directory.CreateDirectory(uniqueFolder);
        var physicalPath = Path.Combine(uniqueFolder, safeFileName);

        var isImage = !string.IsNullOrEmpty(file.ContentType)
            && file.ContentType.Contains("image", StringComparison.OrdinalIgnoreCase);

        if (isImage)
        {
            await SaveImageWithMaxBoundsAsync(file.Content, physicalPath, safeFileName);
        }
        else
        {
            await using var fs = new FileStream(physicalPath, FileMode.Create, FileAccess.Write, FileShare.None);
            await file.Content.CopyToAsync(fs);
        }

        var relativeUrl = "/" + Path.Combine(relativeFolder, uniqueId, safeFileName).Replace('\\', '/').TrimStart('/');
        return relativeUrl;
    }

    private static async Task SaveImageWithMaxBoundsAsync(Stream source, string physicalPath, string fileName)
    {
        using var buffer = new MemoryStream();
        await source.CopyToAsync(buffer);
        buffer.Position = 0;

        using var bitmap = SKBitmap.Decode(buffer);
        if (bitmap != null && (bitmap.Width > MaxImageWidth || bitmap.Height > MaxImageHeight))
        {
            var scale = Math.Min((double)MaxImageWidth / bitmap.Width, (double)MaxImageHeight / bitmap.Height);
            var targetWidth = Math.Max(1, (int)Math.Round(bitmap.Width * scale));
            var targetHeight = Math.Max(1, (int)Math.Round(bitmap.Height * scale));

            using var resized = bitmap.Resize(new SKImageInfo(targetWidth, targetHeight), SKSamplingOptions.Default);
            using var image = SKImage.FromBitmap(resized ?? bitmap);
            using var encoded = image.Encode(GetEncodedFormat(fileName), 90);
            if (encoded != null)
            {
                await using var fs = new FileStream(physicalPath, FileMode.Create, FileAccess.Write, FileShare.None);
                encoded.SaveTo(fs);
                return;
            }
        }

        buffer.Position = 0;
        await using var originalFs = new FileStream(physicalPath, FileMode.Create, FileAccess.Write, FileShare.None);
        await buffer.CopyToAsync(originalFs);
    }

    private static SKEncodedImageFormat GetEncodedFormat(string fileName)
    {
        return Path.GetExtension(fileName).ToLowerInvariant() switch
        {
            ".png" => SKEncodedImageFormat.Png,
            ".webp" => SKEncodedImageFormat.Webp,
            ".gif" => SKEncodedImageFormat.Gif,
            ".bmp" => SKEncodedImageFormat.Bmp,
            _ => SKEncodedImageFormat.Jpeg
        };
    }
}
