using Ecommerce.Application.DTOs.CustomerSaves;
using FluentValidation;

namespace Ecommerce.Application.Validators;

public class CreateCustomerSaveDTOValidator : AbstractValidator<CreateCustomerSaveDTO>
{
    public CreateCustomerSaveDTOValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MinimumLength(3).MaximumLength(16);
    }
}

public class UpdateCustomerSaveDTOValidator : AbstractValidator<UpdateCustomerSaveDTO>
{
    public UpdateCustomerSaveDTOValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MinimumLength(3).MaximumLength(16);
    }
}

public class DeleteCustomerSaveDTOValidator : AbstractValidator<DeleteCustomerSaveDTO>
{
    public DeleteCustomerSaveDTOValidator()
    {
        RuleFor(x => x.SaveId).NotEmpty().GreaterThan(0);
    }
}

public class CreateCustomerSaveItemDTOValidator : AbstractValidator<CreateCustomerSaveItemDTO>
{
    public CreateCustomerSaveItemDTOValidator()
    {
        RuleFor(x => x.CustomerSaveId).NotEmpty();
        RuleFor(x => x.ProductId).NotEmpty();
    }
}

public class DeleteCustomerSaveItemDTOValidator : AbstractValidator<DeleteCustomerSaveItemDTO>
{
    public DeleteCustomerSaveItemDTOValidator()
    {
        RuleFor(x => x.SaveId).NotEmpty().GreaterThan(0);
        RuleFor(x => x.ProductId).NotEmpty().GreaterThan(0);
    }
}
