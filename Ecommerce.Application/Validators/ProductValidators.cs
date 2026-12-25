using Ecommerce.Application.DTOs.Products;
using FluentValidation;

namespace Ecommerce.Application.Validators;

public class CreateProductDTOValidator : AbstractValidator<CreateProductDTO>
{
    public CreateProductDTOValidator()
    {
        RuleFor(x => x.Name).Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length is >= 3 and <= 80)
            .WithMessage("Product name must be between 3 and 80 characters.");
        RuleFor(x => x.Description).MaximumLength(5000);
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("Price must be greater than 0.");
        RuleFor(x => x.Images).NotEmpty().WithMessage("Please add at least one product image.");
        RuleForEach(x => x.Variation).ChildRules(child =>
        {
            child.RuleFor(v => v.Name).Must(n => !string.IsNullOrWhiteSpace(n)).WithMessage("Variation name is required.");
            child.RuleFor(v => v.Value).NotEmpty().WithMessage("At least one variation option is required.");
        });
    }
}

public class UpdateProductDTOValidator : AbstractValidator<UpdateProductDTO>
{
    public UpdateProductDTOValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Name).Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length is >= 3 and <= 80)
            .WithMessage("Product name must be between 3 and 80 characters.");
        RuleFor(x => x.Description).MaximumLength(5000);
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("Price must be greater than 0.");
        RuleFor(x => x.Images).NotEmpty().WithMessage("Please keep or upload at least one product image.");
        RuleForEach(x => x.Variation).ChildRules(child =>
        {
            child.RuleFor(v => v.Name).Must(n => !string.IsNullOrWhiteSpace(n)).WithMessage("Variation name is required.");
            child.RuleFor(v => v.Value).NotEmpty().WithMessage("At least one variation option is required.");
        });
    }
}
