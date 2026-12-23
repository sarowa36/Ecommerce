using Ecommerce.Application.DTOs.Auth;
using FluentValidation;
using System.Text.RegularExpressions;

namespace Ecommerce.Application.Validators;

public class RegisterDTOValidator : AbstractValidator<RegisterDTO>
{
    public RegisterDTOValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MinimumLength(3).MaximumLength(20);
        RuleFor(x => x.Surname).NotEmpty().MinimumLength(3).MaximumLength(20);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.PhoneNumber).NotEmpty().MinimumLength(11).MaximumLength(11);
        RuleFor(x => x.PhoneNumber)
            .Must(x => !string.IsNullOrWhiteSpace(x) && Regex.IsMatch(x, "^[0-9]+$"))
            .WithMessage("'{PropertyName}' must be numeric.");
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(16);
        RuleFor(x => x.PasswordConfirm)
            .Equal(x => x.Password)
            .WithMessage("'{PropertyName}' and '{ComparisonProperty}' are not equal.");
    }
}

public class LoginDTOValidator : AbstractValidator<LoginDTO>
{
    public LoginDTOValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(16);
    }
}

public class ChangePasswordDTOValidator : AbstractValidator<ChangePasswordDTO>
{
    public ChangePasswordDTOValidator()
    {
        RuleFor(x => x.OldPassword).NotEmpty().MinimumLength(8).MaximumLength(16);
        RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(8).MaximumLength(16);
        RuleFor(x => x.NewPasswordConfirm)
            .Equal(x => x.NewPassword)
            .WithMessage("'{PropertyName}' and '{ComparisonProperty}' are not equal.");
    }
}

public class ForgotPasswordConfirmDTOValidator : AbstractValidator<ForgotPasswordConfirmDTO>
{
    public ForgotPasswordConfirmDTOValidator()
    {
        RuleFor(x => x.Token).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(8).MaximumLength(16);
        RuleFor(x => x.NewPasswordConfirm)
            .Equal(x => x.NewPassword)
            .WithMessage("'{PropertyName}' and '{ComparisonProperty}' are not equal.");
    }
}

public class UpdateProfileDTOValidator : AbstractValidator<UpdateProfileDTO>
{
    public UpdateProfileDTOValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MinimumLength(3).MaximumLength(20);
        RuleFor(x => x.Surname).NotEmpty().MinimumLength(3).MaximumLength(20);
        RuleFor(x => x.PhoneNumber).NotEmpty().MinimumLength(11).MaximumLength(11);
        RuleFor(x => x.PhoneNumber)
            .Must(x => !string.IsNullOrWhiteSpace(x) && Regex.IsMatch(x, "^[0-9]+$"))
            .WithMessage("'{PropertyName}' must be numeric.");
    }
}
