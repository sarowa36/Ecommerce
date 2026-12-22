namespace Ecommerce.Application.DTOs.OrderRefunds;

public class CreateOrderRefundDTO
{
    public Dictionary<int, int> Items { get; set; } = new();
    public string Message { get; set; } = string.Empty;
}

public class OrderRefundApproveDTO
{
    public int Id { get; set; }
    public string CargoCode { get; set; } = string.Empty;
}
