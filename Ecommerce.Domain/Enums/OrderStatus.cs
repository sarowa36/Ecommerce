namespace Ecommerce.Domain.Enums;

public enum OrderStatus
{
    PaymentFail,
    WaitingApprove,
    ApprovedAndPreparing,
    Ignored,
    OnCargo,
    Delivered,
    Cancelled
}
