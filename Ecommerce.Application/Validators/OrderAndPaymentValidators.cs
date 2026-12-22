using Ecommerce.Application.DTOs.OrderRefunds;
using Ecommerce.Application.DTOs.Payments;
using FluentValidation;

namespace Ecommerce.Application.Validators;

public class CreateOrderRefundDTOValidator : AbstractValidator<CreateOrderRefundDTO>
{
    public CreateOrderRefundDTOValidator()
    {
        RuleFor(x => x.Items).NotEmpty();
        RuleFor(x => x.Message).NotEmpty().MinimumLength(10).MaximumLength(150);
    }
}

public class OrderRefundApproveDTOValidator : AbstractValidator<OrderRefundApproveDTO>
{
    public OrderRefundApproveDTOValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.CargoCode).NotEmpty().MinimumLength(6);
    }
}

public class StartPaymentDTOValidator : AbstractValidator<StartPaymentDTO>
{
    public StartPaymentDTOValidator()
    {
        RuleFor(x => x.SelectedAddressId).NotEmpty();
        RuleFor(x => x.TargetName).NotEmpty().MinimumLength(6).MaximumLength(20);
        RuleFor(x => x.TargetPhone).NotEmpty().MinimumLength(8).MaximumLength(12);
        RuleFor(x => x.TargetPhone).Matches("^[0-9]+$").WithMessage("{PropertyName} must only number");
    }
}
