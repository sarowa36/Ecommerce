using Ecommerce.Application.DTOs.Addresses;
using FluentValidation;

namespace Ecommerce.Application.Validators;

public class CreateAddressDTOValidator : AbstractValidator<CreateAddressDTO>
{
    public CreateAddressDTOValidator()
    {
        RuleFor(x => x.Name)
            .Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length is >= 2 and <= 32)
            .WithMessage("Address name must be between 2 and 32 characters.");
        RuleFor(x => x.Zip)
            .NotEmpty()
            .Matches("^[0-9]{5}$")
            .WithMessage("Zip code must be 5 digits.");
        RuleFor(x => x.CityId).GreaterThan(0).WithMessage("Please select a city.");
        RuleFor(x => x.DistrictId).GreaterThan(0).WithMessage("Please select a district.");
        RuleFor(x => x.Detail)
            .Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length >= 6)
            .WithMessage("Address detail must be at least 6 characters.");
    }
}

public class UpdateAddressDTOValidator : AbstractValidator<UpdateAddressDTO>
{
    public UpdateAddressDTOValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Name)
            .Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length is >= 2 and <= 32)
            .WithMessage("Address name must be between 2 and 32 characters.");
        RuleFor(x => x.Zip)
            .NotEmpty()
            .Matches("^[0-9]{5}$")
            .WithMessage("Zip code must be 5 digits.");
        RuleFor(x => x.CityId).GreaterThan(0).WithMessage("Please select a city.");
        RuleFor(x => x.DistrictId).GreaterThan(0).WithMessage("Please select a district.");
        RuleFor(x => x.Detail)
            .Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length >= 6)
            .WithMessage("Address detail must be at least 6 characters.");
    }
}
