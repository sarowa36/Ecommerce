using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Abstractions.Services;

public interface ICategoryService
{
    Task<List<Category>> GetAllAsync();
    Task<List<Category>> GetAllWithParentNameAsync(int? id = null, bool justChild = false);
    Task<Category?> GetAsync(int id);
    Task CreateAsync(Category category);
    Task UpdateAsync(Category category);
    Task UpdateSortIndexAsync(Dictionary<int, int> sortIndex);
    Task DeleteAsync(int id);
}
