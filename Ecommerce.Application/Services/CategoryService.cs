using Ecommerce.Application.Abstractions.Persistence;
using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Helpers;
using Ecommerce.Application.Common.Results;
using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IServiceErrorContainer _errorContainer;

    public CategoryService(
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork,
        IServiceErrorContainer errorContainer)
    {
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _errorContainer = errorContainer;
    }

    public async Task<List<Category>> GetAllAsync()
    {
        var allCategories = await _categoryRepository.GetAllWithChildrenSortedAsync();
        foreach (var cat in allCategories)
            cat.Childrens = cat.Childrens.OrderBy(y => y.SortIndex).ToList();

        return allCategories;
    }

    public async Task<List<Category>> GetAllWithParentNameAsync(int? id = null, bool justChild = false)
    {
        var allCategories = await _categoryRepository.GetAllWithChildrenSortedAsync(asNoTracking: true);

        if (id is > 0)
        {
            allCategories = allCategories
                .Where(x => x.ParentId == null)
                .ToList()
                .FindRecursiveValueAndRemoveFromList(id.Value)
                .RecursiveListToDefaultListParentToChild();
        }

        var categories = justChild
            ? allCategories.Where(x => x.Childrens.Count == 0).ToList()
            : new List<Category>(allCategories);

        foreach (var item in categories)
        {
            if (item.ParentId != null)
            {
                var parentNames = RecursiveHelpers
                    .RecursiveListToDefaultListChildToParent(item.Id, allCategories)
                    .Select(x => x.Name)
                    .ToList();

                if (parentNames.Count > 4)
                {
                    var trimmed = new List<string>();
                    trimmed.AddRange(parentNames.GetRange(0, 2));
                    trimmed.Add("...");
                    trimmed.AddRange(parentNames.GetRange(parentNames.Count - 2, 2));
                    parentNames = trimmed;
                }

                parentNames.Reverse();
                item.Name = string.Join(" / ", parentNames);
            }
        }

        return categories;
    }

    public async Task<Category?> GetAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category != null)
        {
            category.Childrens = category.Childrens.OrderBy(x => x.SortIndex).ToList();
            return category;
        }

        _errorContainer.AddModelOnlyError("Category not found");
        return null;
    }

    public async Task CreateAsync(Category category)
    {
        await _categoryRepository.AddAsync(category);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        _categoryRepository.Update(category);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task UpdateSortIndexAsync(Dictionary<int, int> sortIndex)
    {
        await _categoryRepository.UpdateSortIndexAsync(sortIndex);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var removed = await _categoryRepository.RemoveByIdAsync(id);
        if (!removed)
        {
            _errorContainer.AddModelOnlyError("Category not found");
            return;
        }

        await _unitOfWork.SaveChangesAsync();
    }
}
