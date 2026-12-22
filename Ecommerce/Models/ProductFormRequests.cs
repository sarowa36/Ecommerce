using Ecommerce.Application.Common.Models;
using Ecommerce.Application.DTOs.Products;
using Ecommerce.Domain.ValueObjects;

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
    public decimal Price { get; set; }
    public int? CategoryId { get; set; }
    public List<FormFileAndLinkRequest> Images { get; set; } = new();
    public List<ProductVariation>? Variation { get; set; }

    public (CreateProductDTO Dto, List<Stream> OpenedStreams) ToDto()
    {
        var streams = new List<Stream>();
        var images = new List<FileUploadItem>();

        foreach (var img in Images ?? new List<FormFileAndLinkRequest>())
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
            else
            {
                images.Add(new FileUploadItem { Link = img.Link });
            }
        }

        var dto = new CreateProductDTO
        {
            Name = Name,
            Description = Description,
            Price = Price,
            CategoryId = CategoryId,
            Images = images,
            Variation = Variation
        };

        return (dto, streams);
    }
}

public class UpdateProductRequest
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int? CategoryId { get; set; }
    public List<FormFileAndLinkRequest> Images { get; set; } = new();
    public List<ProductVariation>? Variation { get; set; }

    public (UpdateProductDTO Dto, List<Stream> OpenedStreams) ToDto()
    {
        var streams = new List<Stream>();
        var images = new List<FileUploadItem>();

        foreach (var img in Images ?? new List<FormFileAndLinkRequest>())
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
            else
            {
                images.Add(new FileUploadItem { Link = img.Link });
            }
        }

        var dto = new UpdateProductDTO
        {
            Id = Id,
            Name = Name,
            Description = Description,
            Price = Price,
            CategoryId = CategoryId,
            Images = images,
            Variation = Variation
        };

        return (dto, streams);
    }
}
