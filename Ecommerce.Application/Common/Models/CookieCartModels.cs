namespace Ecommerce.Application.Common.Models;

public class CookieCartValue
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public List<CookieSelectedProductVariation> Variation { get; set; } = new();
}

public class CookieSelectedProductVariation
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}
