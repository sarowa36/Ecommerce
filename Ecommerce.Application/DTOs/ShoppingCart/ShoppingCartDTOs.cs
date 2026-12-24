namespace Ecommerce.Application.DTOs.ShoppingCart;

public class AddOrUpdateCartItemDTO
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public Dictionary<string, string>? Variation { get; set; }
}
