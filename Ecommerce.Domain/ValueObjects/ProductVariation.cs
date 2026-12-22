namespace Ecommerce.Domain.ValueObjects;

public class ProductVariation
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public List<string> Value { get; set; } = new();
}
