namespace Ecommerce.Application.DTOs.Addresses;

public class CreateAddressDTO
{
    public string Name { get; set; } = string.Empty;
    public int CityId { get; set; }
    public int DistrictId { get; set; }
    public string Zip { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
}

public class UpdateAddressDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CityId { get; set; }
    public int DistrictId { get; set; }
    public string Zip { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
}
