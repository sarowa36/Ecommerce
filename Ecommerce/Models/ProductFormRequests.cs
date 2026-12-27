using Ecommerce.Application.Common.Models;
using Ecommerce.Application.DTOs.Products;
using Ecommerce.Domain.ValueObjects;
using Newtonsoft.Json;
using System.Globalization;

namespace Ecommerce.Models;

public class FormFileAndLinkRequest
{
    public IFormFile? File { get; set; }
    public string? Link { get; set; }
}

public class CreateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Price { get; set; } = string.Empty;
    public string? CompareAtPrice { get; set; }
    public int Stock { get; set; } = 20;
    public int? CategoryId { get; set; }
    public List<FormFileAndLinkRequest> Images { get; set; } = new();
    public List<ProductVariation>? Variation { get; set; }
    public string? VariantStocksJson { get; set; }

    public (CreateProductDTO Dto, List<Stream> OpenedStreams) ToDto()
    {
        var (images, streams) = ProductRequestImageHelper.BuildImages(Images);

        var dto = new CreateProductDTO
        {
            Name = Name?.Trim() ?? string.Empty,
            Description = Description ?? string.Empty,
            Price = ProductRequestImageHelper.ParseInvariantDecimal(Price),
            CompareAtPrice = ProductRequestImageHelper.ParseOptionalInvariantDecimal(CompareAtPrice),
            Stock = Stock,
            CategoryId = CategoryId,
            Images = images,
            Variation = Variation,
            VariantStocks = ProductRequestImageHelper.ParseVariantStocks(VariantStocksJson)
        };

        return (dto, streams);
    }
}

public class UpdateProductRequest
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Price { get; set; } = string.Empty;
    public string? CompareAtPrice { get; set; }
    public int Stock { get; set; } = 20;
    public int? CategoryId { get; set; }
    public List<FormFileAndLinkRequest> Images { get; set; } = new();
    public List<ProductVariation>? Variation { get; set; }
    public string? VariantStocksJson { get; set; }

    public (UpdateProductDTO Dto, List<Stream> OpenedStreams) ToDto()
    {
        var (images, streams) = ProductRequestImageHelper.BuildImages(Images);

        var dto = new UpdateProductDTO
        {
            Id = Id,
            Name = Name?.Trim() ?? string.Empty,
            Description = Description ?? string.Empty,
            Price = ProductRequestImageHelper.ParseInvariantDecimal(Price),
            CompareAtPrice = ProductRequestImageHelper.ParseOptionalInvariantDecimal(CompareAtPrice),
            Stock = Stock,
            CategoryId = CategoryId,
            Images = images,
            Variation = Variation,
            VariantStocks = ProductRequestImageHelper.ParseVariantStocks(VariantStocksJson)
        };

        return (dto, streams);
    }
}

internal static class ProductRequestImageHelper
{
    public static decimal ParseInvariantDecimal(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return 0m;

        var normalized = raw.Trim().Replace(',', '.');
        return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed)
            ? parsed
            : -1m;
    }

    public static decimal? ParseOptionalInvariantDecimal(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return null;

        var normalized = raw.Trim().Replace(',', '.');
        return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed)
            ? parsed
            : -1m;
    }

    public static List<ProductVariantStock>? ParseVariantStocks(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;

        try
        {
            return JsonConvert.DeserializeObject<List<ProductVariantStock>>(json);
        }
        catch
        {
            return null;
        }
    }

    public static (List<FileUploadItem> Images, List<Stream> Streams) BuildImages(List<FormFileAndLinkRequest>? source)
    {
        var streams = new List<Stream>();
        var images = new List<FileUploadItem>();

        foreach (var img in source ?? new List<FormFileAndLinkRequest>())
        {
            if (img.File != null)
            {
                var stream = img.File.OpenReadStream();
                streams.Add(stream);
                images.Add(new FileUploadItem
                {
                    Content = stream,
                    FileName = img.File.FileName,
                    ContentType = img.File.ContentType,
                    Length = img.File.Length,
                    Link = img.Link
                });
            }
            else if (!string.IsNullOrWhiteSpace(img.Link))
            {
                images.Add(new FileUploadItem { Link = img.Link });
            }
        }

        return (images, streams);
    }
}
