using Ecommerce.Application.Abstractions.Persistence;
using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Services;

public class CustomerSaveService : ICustomerSaveService
{
    private readonly ICustomerSaveRepository _customerSaveRepository;
    private readonly ICustomerSaveItemRepository _customerSaveItemRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IServiceErrorContainer _errorContainer;

    public CustomerSaveService(
        ICustomerSaveRepository customerSaveRepository,
        ICustomerSaveItemRepository customerSaveItemRepository,
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        IServiceErrorContainer errorContainer)
    {
        _customerSaveRepository = customerSaveRepository;
        _customerSaveItemRepository = customerSaveItemRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _errorContainer = errorContainer;
    }

    public async Task AddItemAsync(string userId, int saveId, int productId)
    {
        if (!await _customerSaveRepository.AnyAsync(x => x.Id == saveId && x.UserId == userId))
        {
            _errorContainer.AddModelOnlyError("Saved list not found.");
            return;
        }

        if (!await _productRepository.AnyAsync(x => x.Id == productId))
        {
            _errorContainer.AddModelOnlyError("Product not found.");
            return;
        }

        if (await _customerSaveItemRepository.AnyAsync(x => x.CustomerSaveId == saveId && x.ProductId == productId))
        {
            _errorContainer.AddModelOnlyError("Product is already in this list.");
            return;
        }

        await _customerSaveItemRepository.AddAsync(new CustomerSaveItem
        {
            CustomerSaveId = saveId,
            ProductId = productId
        });
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task CreateAsync(CustomerSave customerSave)
    {
        customerSave.Name = customerSave.Name.Trim();

        if (await _customerSaveRepository.AnyAsync(x => x.Name == customerSave.Name && x.UserId == customerSave.UserId))
        {
            _errorContainer.AddError("name", "A list with this name already exists.");
            return;
        }

        if (await _customerSaveRepository.CountAsync(x => x.UserId == customerSave.UserId) >= 12)
        {
            _errorContainer.AddModelOnlyError("You can create up to 12 saved lists.");
            return;
        }

        if (customerSave.Items is { Count: > 0 })
        {
            var validItems = new List<CustomerSaveItem>();
            foreach (var item in customerSave.Items)
            {
                if (item.ProductId <= 0 || !await _productRepository.AnyAsync(x => x.Id == item.ProductId))
                {
                    _errorContainer.AddModelOnlyError("Product not found.");
                    return;
                }
                validItems.Add(item);
            }
            customerSave.Items = validItems;
        }

        await _customerSaveRepository.AddAsync(customerSave);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<CustomerSave?> GetAsync(int id, string userId)
    {
        var entity = await _customerSaveRepository.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        if (entity == null)
            _errorContainer.AddModelOnlyError("Saved list not found.");

        return entity;
    }

    public async Task<CustomerSave?> GetWithItemsAsync(int id, string userId)
    {
        var entity = await _customerSaveRepository.GetWithItemsAsync(id, userId);
        if (entity == null)
            _errorContainer.AddModelOnlyError("Saved list not found.");

        return entity;
    }

    public async Task<List<CustomerSave>> GetListAsync(string userId)
    {
        return await _customerSaveRepository.GetListAsync(x => x.UserId == userId);
    }

    public async Task<List<CustomerSave>> GetListWithItemsAsync(string userId)
    {
        return await _customerSaveRepository.GetListWithItemsAsync(userId);
    }

    public async Task UpdateAsync(CustomerSave customerSave)
    {
        customerSave.Name = customerSave.Name.Trim();

        var existing = await _customerSaveRepository.FirstOrDefaultAsync(
            x => x.Id == customerSave.Id && x.UserId == customerSave.UserId);
        if (existing == null)
        {
            _errorContainer.AddModelOnlyError("Saved list not found.");
            return;
        }

        if (await _customerSaveRepository.AnyAsync(x =>
                x.Id != customerSave.Id
                && x.Name == customerSave.Name
                && x.UserId == customerSave.UserId))
        {
            _errorContainer.AddError("name", "A list with this name already exists.");
            return;
        }

        existing.Name = customerSave.Name;
        _customerSaveRepository.Update(existing);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id, string userId)
    {
        var entity = await _customerSaveRepository.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        if (entity == null)
        {
            _errorContainer.AddModelOnlyError("Saved list not found.");
            return;
        }

        _customerSaveRepository.Remove(entity);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteItemAsync(string userId, int saveId, int productId)
    {
        var item = await _customerSaveItemRepository.GetByUserSaveAndProductAsync(userId, saveId, productId);
        if (item == null)
        {
            _errorContainer.AddModelOnlyError("Item not found in this list.");
            return;
        }

        _customerSaveItemRepository.Remove(item);
        await _unitOfWork.SaveChangesAsync();
    }
}
