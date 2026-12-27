namespace Ecommerce.Application.DTOs.Payments;

public class StartPaymentDTO
{
    public int SelectedAddressId { get; set; }
    public string TargetName { get; set; } = string.Empty;
    public string TargetPhone { get; set; } = string.Empty;
    public string? CouponCode { get; set; }
}

public class IyziWebhookDTO
{
    public int MerchantId { get; set; }
    public string Token { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string IyziReferenceCode { get; set; } = string.Empty;
    public string IyziEventType { get; set; } = string.Empty;
    public string IyziEventTime { get; set; } = string.Empty;
    public string IyziPaymentId { get; set; } = string.Empty;
    public string? PaymentConversationId { get; set; }
}
