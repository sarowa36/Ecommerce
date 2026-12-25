using Ecommerce.Application.DTOs.Auth;
using FluentValidation;
using System.Text.RegularExpressions;

namespace Ecommerce.Application.Validators;

public class RegisterDTOValidator : AbstractValidator<RegisterDTO>
{
    public RegisterDTOValidator()
    {
        RuleFor(x => x.Name)
            .Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length is >= 2 and <= 30)
            .WithMessage("First name must be between 2 and 30 characters.");
        RuleFor(x => x.Surname)
            .Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length is >= 2 and <= 30)
            .WithMessage("Last name must be between 2 and 30 characters.");
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.PhoneNumber)
            .Must(x => !string.IsNullOrWhiteSpace(x) && Regex.IsMatch(x.Trim(), "^[0-9]{10,15}$"))
            .WithMessage("Phone number must be 10 to 15 digits.");
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(64);
        RuleFor(x => x.PasswordConfirm)
            .Equal(x => x.Password)
            .WithMessage("Passwords do not match.");
    }
}

public class LoginDTOValidator : AbstractValidator<LoginDTO>
{
    public LoginDTOValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MaximumLength(128);
    }
}

public class ChangePasswordDTOValidator : AbstractValidator<ChangePasswordDTO>
{
    public ChangePasswordDTOValidator()
    {
        RuleFor(x => x.OldPassword).NotEmpty().MaximumLength(128);
        RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(8).MaximumLength(64);
        RuleFor(x => x.NewPasswordConfirm)
            .Equal(x => x.NewPassword)
            .WithMessage("Passwords do not match.");
    }
}

public class ForgotPasswordConfirmDTOValidator : AbstractValidator<ForgotPasswordConfirmDTO>
{
    public ForgotPasswordConfirmDTOValidator()
    {
        RuleFor(x => x.Token).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(8).MaximumLength(64);
        RuleFor(x => x.NewPasswordConfirm)
            .Equal(x => x.NewPassword)
            .WithMessage("Passwords do not match.");
    }
}

public class UpdateProfileDTOValidator : AbstractValidator<UpdateProfileDTO>
{
    public UpdateProfileDTOValidator()
    {
        RuleFor(x => x.Name)
            .Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length is >= 2 and <= 30)
            .WithMessage("First name must be between 2 and 30 characters.");
        RuleFor(x => x.Surname)
            .Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length is >= 2 and <= 30)
            .WithMessage("Last name must be between 2 and 30 characters.");
        RuleFor(x => x.PhoneNumber)
            .Must(x => !string.IsNullOrWhiteSpace(x) && Regex.IsMatch(x.Trim(), "^[0-9]{10,15}$"))
            .WithMessage("Phone number must be 10 to 15 digits.");
    }
}
