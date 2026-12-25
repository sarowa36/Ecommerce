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
        foreach (var cat in allCategories)
            cat.Childrens = cat.Childrens.OrderBy(y => y.SortIndex).ToList();

        if (id is > 0)
        {
            allCategories = allCategories
                .Where(x => x.ParentId == null)
                .ToList()
                .FindRecursiveValueAndRemoveFromList(id.Value)
                .RecursiveListToDefaultListParentToChild();
        }

        // Snapshot raw names BEFORE formatting so ancestors are never exponentially duplicated.
        var originalNames = allCategories.ToDictionary(x => x.Id, x => x.Name);

        var categories = justChild
            ? allCategories.Where(x => x.Childrens.Count == 0).ToList()
            : new List<Category>(allCategories);

        foreach (var item in categories)
        {
            if (item.ParentId != null)
            {
                var parentNames = RecursiveHelpers
                    .RecursiveListToDefaultListChildToParent(item.Id, allCategories)
                    .Select(x => originalNames.TryGetValue(x.Id, out var rawName) ? rawName : x.Name)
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
        category.Name = category.Name.Trim();
        if (category.ParentId.HasValue)
        {
            if (!await _categoryRepository.AnyAsync(x => x.Id == category.ParentId.Value))
            {
                _errorContainer.AddError("parentId", "Parent category not found.");
                return;
            }
        }

        await _categoryRepository.AddAsync(category);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        category.Name = category.Name.Trim();

        if (category.ParentId.HasValue)
        {
            if (category.ParentId.Value == category.Id)
            {
                _errorContainer.AddError("parentId", "A category cannot be its own parent.");
                return;
            }

            var allCategories = await _categoryRepository.GetAllWithChildrenSortedAsync(asNoTracking: true);
            if (allCategories.All(x => x.Id != category.ParentId.Value))
            {
                _errorContainer.AddError("parentId", "Parent category not found.");
                return;
            }

            var ancestorsOfNewParent = RecursiveHelpers.RecursiveListToDefaultListChildToParent(category.ParentId.Value, allCategories);
            if (ancestorsOfNewParent.Any(x => x.Id == category.Id))
            {
                _errorContainer.AddError("parentId", "Cannot assign a subcategory as the parent of its own ancestor.");
                return;
            }
        }

        _categoryRepository.Update(category);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task UpdateSortIndexAsync(Dictionary<int, int> sortIndex)
    {
        if (sortIndex == null || sortIndex.Count == 0)
            return;

        await _categoryRepository.UpdateSortIndexAsync(sortIndex);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        if (await _categoryRepository.AnyAsync(x => x.ParentId == id))
        {
            _errorContainer.AddModelOnlyError("Please delete or move subcategories before deleting this category.");
            return;
        }

        var removed = await _categoryRepository.RemoveByIdAsync(id);
        if (!removed)
        {
            _errorContainer.AddModelOnlyError("Category not found");
            return;
        }

        await _unitOfWork.SaveChangesAsync();
    }
}
