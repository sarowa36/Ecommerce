using Ecommerce.Application.DTOs.Addresses;
using FluentValidation;

namespace Ecommerce.Application.Validators;

public class CreateAddressDTOValidator : AbstractValidator<CreateAddressDTO>
{
    public CreateAddressDTOValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MinimumLength(3).MaximumLength(32);
        RuleFor(x => x.Zip).NotEmpty().MinimumLength(5).MaximumLength(5);
        RuleFor(x => x.DistrictId).NotEmpty();
        RuleFor(x => x.CityId).NotEmpty();
        RuleFor(x => x.Detail).NotEmpty().MinimumLength(6);
    }
}

public class UpdateAddressDTOValidator : AbstractValidator<UpdateAddressDTO>
{
    public UpdateAddressDTOValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MinimumLength(3).MaximumLength(32);
        RuleFor(x => x.Zip).NotEmpty().MinimumLength(5).MaximumLength(5);
        RuleFor(x => x.DistrictId).NotEmpty();
        RuleFor(x => x.CityId).NotEmpty();
        RuleFor(x => x.Detail).NotEmpty().MinimumLength(6);
    }
}
