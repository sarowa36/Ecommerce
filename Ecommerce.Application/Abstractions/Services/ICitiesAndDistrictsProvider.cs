using Ecommerce.Domain.ValueObjects;

namespace Ecommerce.Application.Abstractions.Services;

public interface ICitiesAndDistrictsProvider
{
    List<City> Cities { get; }
    City? GetCity(int id);
    District? GetDistrict(int id);
}
