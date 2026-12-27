namespace Ecommerce.Domain.ValueObjects;

public class ProductVariantStock
{
    public string Key { get; set; } = string.Empty;
    public Dictionary<string, string> Selections { get; set; } = new();
    public int Stock { get; set; }
}
