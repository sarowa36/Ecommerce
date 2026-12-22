using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Abstractions.Services;

public interface IUserAddressService
{
    Task CreateAddressAsync(UserAddress userAddress);
    Task UpdateAddressAsync(UserAddress userAddress);
    Task<List<UserAddress>> GetListAsync(ApplicationUser user);
    Task<UserAddress?> GetAsync(ApplicationUser user, int addressId);
}
