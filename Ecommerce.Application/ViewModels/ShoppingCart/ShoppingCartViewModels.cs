using Ecommerce.Application.ViewModels.Common;

namespace Ecommerce.Application.ViewModels.ShoppingCart;

public class AnonymShoppingCartListValueVM
{
    public string Id { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public string? ProductImage { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal ProductPrice { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public int Quantity { get; set; }
    public int AvailableStock { get; set; }
    public List<SelectedProductVariationVM> SelectedVariation { get; set; } = new();
}

public class ShoppingCartItemValueVM
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string? ProductImage { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal ProductPrice { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public int Quantity { get; set; }
    public int AvailableStock { get; set; }
    public List<SelectedProductVariationVM> Variation { get; set; } = new();
}
