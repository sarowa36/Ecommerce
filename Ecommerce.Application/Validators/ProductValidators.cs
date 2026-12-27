using Ecommerce.Application.DTOs.Products;
using FluentValidation;

namespace Ecommerce.Application.Validators;

public class CreateProductDTOValidator : AbstractValidator<CreateProductDTO>
{
    private const long MaxImageSizeBytes = 5 * 1024 * 1024;
    private const int MaxImagesPerProduct = 10;

    public CreateProductDTOValidator()
    {
        RuleFor(x => x.Name).Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length is >= 3 and <= 80)
            .WithMessage("Product name must be between 3 and 80 characters.");
        RuleFor(x => x.Description).MaximumLength(5000);
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("Price must be greater than 0.");
        RuleFor(x => x.CompareAtPrice)
            .GreaterThan(x => x.Price)
            .When(x => x.CompareAtPrice.HasValue)
            .WithMessage("Original (compare-at) price must be greater than the sale price.");
        RuleFor(x => x.Stock).GreaterThanOrEqualTo(0).WithMessage("Stock cannot be negative.");
        RuleFor(x => x.Images)
            .NotEmpty().WithMessage("Please add at least one product image.")
            .Must(imgs => imgs == null || imgs.Count <= MaxImagesPerProduct)
            .WithMessage($"You can upload at most {MaxImagesPerProduct} images per product.")
            .Must(imgs => imgs == null || imgs.All(i => i.Content == null || i.Length <= MaxImageSizeBytes))
            .WithMessage("Each uploaded image must be 5 MB or smaller.");
        RuleForEach(x => x.Variation).ChildRules(child =>
        {
            child.RuleFor(v => v.Name).Must(n => !string.IsNullOrWhiteSpace(n)).WithMessage("Variation name is required.");
            child.RuleFor(v => v.Value).NotEmpty().WithMessage("At least one variation option is required.");
        });
        RuleForEach(x => x.VariantStocks).ChildRules(child =>
        {
            child.RuleFor(v => v.Stock).GreaterThanOrEqualTo(0).WithMessage("Variant stock cannot be negative.");
        });
    }
}

public class UpdateProductDTOValidator : AbstractValidator<UpdateProductDTO>
{
    private const long MaxImageSizeBytes = 5 * 1024 * 1024;
    private const int MaxImagesPerProduct = 10;

    public UpdateProductDTOValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Name).Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length is >= 3 and <= 80)
            .WithMessage("Product name must be between 3 and 80 characters.");
        RuleFor(x => x.Description).MaximumLength(5000);
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("Price must be greater than 0.");
        RuleFor(x => x.CompareAtPrice)
            .GreaterThan(x => x.Price)
            .When(x => x.CompareAtPrice.HasValue)
            .WithMessage("Original (compare-at) price must be greater than the sale price.");
        RuleFor(x => x.Stock).GreaterThanOrEqualTo(0).WithMessage("Stock cannot be negative.");
        RuleFor(x => x.Images)
            .NotEmpty().WithMessage("Please keep or upload at least one product image.")
            .Must(imgs => imgs == null || imgs.Count <= MaxImagesPerProduct)
            .WithMessage($"You can upload at most {MaxImagesPerProduct} images per product.")
            .Must(imgs => imgs == null || imgs.All(i => i.Content == null || i.Length <= MaxImageSizeBytes))
            .WithMessage("Each uploaded image must be 5 MB or smaller.");
        RuleForEach(x => x.Variation).ChildRules(child =>
        {
            child.RuleFor(v => v.Name).Must(n => !string.IsNullOrWhiteSpace(n)).WithMessage("Variation name is required.");
            child.RuleFor(v => v.Value).NotEmpty().WithMessage("At least one variation option is required.");
        });
        RuleForEach(x => x.VariantStocks).ChildRules(child =>
        {
            child.RuleFor(v => v.Stock).GreaterThanOrEqualTo(0).WithMessage("Variant stock cannot be negative.");
        });
    }
}
