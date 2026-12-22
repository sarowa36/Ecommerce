namespace Ecommerce.Application.ViewModels.Addresses;

public class AddressListValueVM
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CityId { get; set; }
    public int DistrictId { get; set; }
    public int Zip { get; set; }
    public string Detail { get; set; } = string.Empty;
}
