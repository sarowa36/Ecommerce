using Ecommerce.Application.DTOs.OrderRefunds;
using Ecommerce.Application.DTOs.Payments;
using FluentValidation;

namespace Ecommerce.Application.Validators;

public class CreateOrderRefundDTOValidator : AbstractValidator<CreateOrderRefundDTO>
{
    public CreateOrderRefundDTOValidator()
    {
        RuleFor(x => x.Items).NotEmpty();
        RuleFor(x => x.Message)
            .Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length is >= 10 and <= 300)
            .WithMessage("Refund reason must be between 10 and 300 characters.");
    }
}

public class OrderRefundApproveDTOValidator : AbstractValidator<OrderRefundApproveDTO>
{
    public OrderRefundApproveDTOValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.CargoCode)
            .Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length >= 4)
            .WithMessage("Cargo code must be at least 4 characters.");
    }
}

public class StartPaymentDTOValidator : AbstractValidator<StartPaymentDTO>
{
    public StartPaymentDTOValidator()
    {
        RuleFor(x => x.SelectedAddressId).GreaterThan(0).WithMessage("Please select a delivery address.");
        RuleFor(x => x.TargetName)
            .Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length is >= 3 and <= 60)
            .WithMessage("Recipient full name must be between 3 and 60 characters.");
        RuleFor(x => x.TargetPhone)
            .NotEmpty()
            .Matches("^[0-9]{10,15}$")
            .WithMessage("Recipient phone number must be 10 to 15 digits.");
    }
}
