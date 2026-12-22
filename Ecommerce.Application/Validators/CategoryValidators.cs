using Ecommerce.Application.DTOs.Categories;
using FluentValidation;

namespace Ecommerce.Application.Validators;

public class CreateCategoryDTOValidator : AbstractValidator<CreateCategoryDTO>
{
    public CreateCategoryDTOValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
    }
}

public class UpdateCategoryDTOValidator : AbstractValidator<UpdateCategoryDTO>
{
    public UpdateCategoryDTOValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
    }
}
