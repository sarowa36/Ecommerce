namespace Ecommerce.Application.Common.Models;

public class ShippingPricingOptions
{
    public decimal StandardShippingFee { get; set; } = 14.90m;
    public decimal FreeShippingThreshold { get; set; } = 150.00m;

    public decimal CalculateShippingFee(decimal itemsSubtotal)
    {
        if (itemsSubtotal <= 0m)
            return 0m;

        return itemsSubtotal >= FreeShippingThreshold ? 0m : StandardShippingFee;
    }
}
