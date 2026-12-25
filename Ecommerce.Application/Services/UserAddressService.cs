using Ecommerce.Application.Abstractions.Persistence;
using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Services;

public class UserAddressService : IUserAddressService
{
    private readonly IUserAddressRepository _userAddressRepository;
    private readonly ICitiesAndDistrictsProvider _citiesAndDistrictsProvider;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IServiceErrorContainer _errorContainer;

    public UserAddressService(
        IUserAddressRepository userAddressRepository,
        ICitiesAndDistrictsProvider citiesAndDistrictsProvider,
        IUnitOfWork unitOfWork,
        IServiceErrorContainer errorContainer)
    {
        _userAddressRepository = userAddressRepository;
        _citiesAndDistrictsProvider = citiesAndDistrictsProvider;
        _unitOfWork = unitOfWork;
        _errorContainer = errorContainer;
    }

    public async Task CreateAddressAsync(UserAddress userAddress)
    {
        if (!ValidateCityAndDistrict(userAddress.CityId, userAddress.DistrictId))
            return;

        if (await _userAddressRepository.AnyAsync(x => x.Name == userAddress.Name && x.UserId == userAddress.UserId))
        {
            _errorContainer.AddModelOnlyError("Address Name already using");
            return;
        }

        await _userAddressRepository.AddAsync(userAddress);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task UpdateAddressAsync(UserAddress userAddress)
    {
        if (!ValidateCityAndDistrict(userAddress.CityId, userAddress.DistrictId))
            return;

        var existing = await _userAddressRepository.FirstOrDefaultAsync(
            x => x.Id == userAddress.Id && x.UserId == userAddress.UserId);

        if (existing == null)
        {
            _errorContainer.AddModelOnlyError("Address not found");
            return;
        }

        if (await _userAddressRepository.AnyAsync(
                x => x.Name == userAddress.Name && x.UserId == userAddress.UserId && x.Id != userAddress.Id))
        {
            _errorContainer.AddModelOnlyError("Address Name already using");
            return;
        }

        existing.Name = userAddress.Name;
        existing.CityId = userAddress.CityId;
        existing.DistrictId = userAddress.DistrictId;
        existing.Zip = userAddress.Zip;
        existing.Detail = userAddress.Detail;

        _userAddressRepository.Update(existing);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAddressAsync(ApplicationUser user, int addressId)
    {
        var address = await _userAddressRepository.FirstOrDefaultAsync(x => x.Id == addressId && x.UserId == user.Id);
        if (address == null)
        {
            _errorContainer.AddModelOnlyError("Address not found");
            return;
        }

        _userAddressRepository.Remove(address);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<List<UserAddress>> GetListAsync(ApplicationUser user)
    {
        return await _userAddressRepository.GetListAsync(x => x.UserId == user.Id);
    }

    public async Task<UserAddress?> GetAsync(ApplicationUser user, int addressId)
    {
        var address = await _userAddressRepository.FirstOrDefaultAsync(x => x.Id == addressId && x.UserId == user.Id);
        if (address == null)
            _errorContainer.AddModelOnlyError("Address not found");

        return address;
    }

    private bool ValidateCityAndDistrict(int cityId, int districtId)
    {
        var city = _citiesAndDistrictsProvider.GetCity(cityId);
        if (city == null)
        {
            _errorContainer.AddError("cityId", "Selected city is invalid.");
            return false;
        }

        if (city.Districts == null || !city.Districts.Any(d => d.Id == districtId))
        {
            _errorContainer.AddError("districtId", "Selected district does not belong to the selected city.");
            return false;
        }

        return true;
    }
}
