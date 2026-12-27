namespace Ecommerce.Application.Common.Models;

public class PaymentInitResult
{
    public bool IsSuccess { get; set; }
    public string? Token { get; set; }
    public string? PaymentPageUrl { get; set; }
    public string? ErrorMessage { get; set; }
    public string? ErrorCode { get; set; }
    public string? ErrorGroup { get; set; }
}

public class PaymentCallbackRequest
{
    public string? Token { get; set; }
    public string? Locale { get; set; }
    public string? ConversationId { get; set; }
}

public class PaymentCallbackResult
{
    public string? BasketId { get; set; }
    public string? Token { get; set; }
    public string? PaymentId { get; set; }
    public string? PaymentStatus { get; set; }
    public string? Status { get; set; }
    public string? ErrorMessage { get; set; }
    public string? ErrorCode { get; set; }
    public string? ErrorGroup { get; set; }
    public string? RawJson { get; set; }
}

public class PaymentOperationResult
{
    public bool IsSuccess { get; set; }
    public string? RawJson { get; set; }
    public string? ErrorMessage { get; set; }
}
