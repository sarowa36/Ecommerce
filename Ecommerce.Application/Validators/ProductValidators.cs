using Ecommerce.Application.DTOs.Products;
using FluentValidation;

namespace Ecommerce.Application.Validators;

public class CreateProductDTOValidator : AbstractValidator<CreateProductDTO>
{
    public CreateProductDTOValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MinimumLength(3).MaximumLength(45);
        RuleFor(x => x.Description).MaximumLength(1000);
        RuleFor(x => x.Price).NotEmpty().GreaterThan(1);
        RuleFor(x => x.Images).NotEmpty();
        RuleForEach(x => x.Variation).ChildRules(child =>
        {
            child.RuleFor(v => v.Name).NotEmpty();
            child.RuleFor(v => v.Value).NotEmpty();
        });
    }
}

public class UpdateProductDTOValidator : AbstractValidator<UpdateProductDTO>
{
    public UpdateProductDTOValidator()
    {
        RuleFor(x => x.Id).NotEmpty().GreaterThan(0);
        RuleFor(x => x.Price).NotEmpty().GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MinimumLength(3);
        RuleFor(x => x.Images).NotEmpty();
    }
}
