namespace Ecommerce.Domain.Enums;

public enum OrderRefundStatus
{
    WaitingApprove,
    ApprovedAndWaitingDelivery,
    Ignored,
    Accepted,
    Canceled
}
