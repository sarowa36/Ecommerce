using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Models;
using Microsoft.AspNetCore.Hosting;
using SkiaSharp;

namespace Ecommerce.Infrastructure.Services;

public class LocalFileStorageService : IFileStorageService
{
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB
    private const int MaxSourcePixelDimension = 6000;
    private const long MaxSourceTotalPixels = 25_000_000; // 25 MP decompression bomb ceiling
    private const int MaxImageWidth = 1920;
    private const int MaxImageHeight = 1080;

    private static readonly HashSet<string> AllowedImageExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    };

    private readonly IWebHostEnvironment _webHostEnvironment;

    public LocalFileStorageService(IWebHostEnvironment webHostEnvironment)
    {
        _webHostEnvironment = webHostEnvironment;
    }

    public async Task<string> SaveFileAsync(FileUploadItem file, string relativeFolder)
    {
        if (file.Content == null
            || file.Length <= 2
            || file.Length > MaxFileSizeBytes
            || string.IsNullOrWhiteSpace(file.FileName)
            || string.IsNullOrWhiteSpace(relativeFolder)
            || string.IsNullOrWhiteSpace(_webHostEnvironment.WebRootPath))
        {
            return string.Empty;
        }

        var ext = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(ext) || !AllowedImageExtensions.Contains(ext))
            return string.Empty;

        var normalizedExt = ext.ToLowerInvariant();
        var safeFileName = $"{Guid.NewGuid():N}{normalizedExt}";
        var baseFolder = Path.Combine(_webHostEnvironment.WebRootPath, relativeFolder);
        Directory.CreateDirectory(baseFolder);

        var uniqueId = Guid.NewGuid().ToString();
        var uniqueFolder = Path.Combine(baseFolder, uniqueId);
        Directory.CreateDirectory(uniqueFolder);
        var physicalPath = Path.Combine(uniqueFolder, safeFileName);

        var saved = await SaveVerifiedImageWithMaxBoundsAsync(file.Content, physicalPath, normalizedExt);
        if (!saved)
        {
            try
            {
                if (Directory.Exists(uniqueFolder))
                    Directory.Delete(uniqueFolder, recursive: true);
            }
            catch
            {
                // Best-effort cleanup of empty folder.
            }
            return string.Empty;
        }

        var relativeUrl = "/" + Path.Combine(relativeFolder, uniqueId, safeFileName).Replace('\\', '/').TrimStart('/');
        return relativeUrl;
    }

    private static async Task<bool> SaveVerifiedImageWithMaxBoundsAsync(Stream source, string physicalPath, string ext)
    {
        using var buffer = new MemoryStream();
        var chunk = new byte[16 * 1024];
        long totalRead = 0;
        int bytesRead;

        while ((bytesRead = await source.ReadAsync(chunk.AsMemory(0, chunk.Length))) > 0)
        {
            totalRead += bytesRead;
            if (totalRead > MaxFileSizeBytes)
                return false;

            buffer.Write(chunk, 0, bytesRead);
        }

        buffer.Position = 0;

        // Inspect image header dimensions via SKCodec BEFORE allocating full pixel memory (decompression bomb defense).
        using (var codec = SKCodec.Create(buffer))
        {
            if (codec == null)
                return false;

            var info = codec.Info;
            if (info.Width <= 0
                || info.Height <= 0
                || info.Width > MaxSourcePixelDimension
                || info.Height > MaxSourcePixelDimension
                || (long)info.Width * info.Height > MaxSourceTotalPixels)
            {
                return false;
            }
        }

        buffer.Position = 0;
        using var bitmap = SKBitmap.Decode(buffer);
        if (bitmap == null || bitmap.Width <= 0 || bitmap.Height <= 0)
            return false;

        if (bitmap.Width > MaxImageWidth || bitmap.Height > MaxImageHeight)
        {
            var scale = Math.Min((double)MaxImageWidth / bitmap.Width, (double)MaxImageHeight / bitmap.Height);
            var targetWidth = Math.Max(1, (int)Math.Round(bitmap.Width * scale));
            var targetHeight = Math.Max(1, (int)Math.Round(bitmap.Height * scale));

            using var resized = bitmap.Resize(new SKImageInfo(targetWidth, targetHeight), SKSamplingOptions.Default);
            using var image = SKImage.FromBitmap(resized ?? bitmap);
            using var encoded = image.Encode(GetEncodedFormat(ext), 90);
            if (encoded != null)
            {
                await using var fs = new FileStream(physicalPath, FileMode.Create, FileAccess.Write, FileShare.None);
                encoded.SaveTo(fs);
                return true;
            }
        }

        using var originalImage = SKImage.FromBitmap(bitmap);
        using var originalEncoded = originalImage.Encode(GetEncodedFormat(ext), 92);
        if (originalEncoded == null)
            return false;

        await using var originalFs = new FileStream(physicalPath, FileMode.Create, FileAccess.Write, FileShare.None);
        originalEncoded.SaveTo(originalFs);
        return true;
    }

    private static SKEncodedImageFormat GetEncodedFormat(string ext)
    {
        return ext switch
        {
            ".png" => SKEncodedImageFormat.Png,
            ".webp" => SKEncodedImageFormat.Webp,
            _ => SKEncodedImageFormat.Jpeg
        };
    }
}
