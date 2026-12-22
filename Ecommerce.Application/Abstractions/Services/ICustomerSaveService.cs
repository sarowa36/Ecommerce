using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Abstractions.Services;

public interface ICustomerSaveService
{
    Task AddItemAsync(string userId, int saveId, int productId);
    Task CreateAsync(CustomerSave customerSave);
    Task<CustomerSave?> GetAsync(int id, string userId);
    Task<CustomerSave?> GetWithItemsAsync(int id, string userId);
    Task<List<CustomerSave>> GetListAsync(string userId);
    Task<List<CustomerSave>> GetListWithItemsAsync(string userId);
    Task UpdateAsync(CustomerSave customerSave);
    Task DeleteAsync(int id, string userId);
    Task DeleteItemAsync(string userId, int saveId, int productId);
}
