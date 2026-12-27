using Ecommerce.Application.Abstractions.Persistence;
using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Helpers;
using Ecommerce.Application.Common.Models;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.Products;
using Ecommerce.Application.Mappings;
using Ecommerce.Application.ViewModels.Products;
using Ecommerce.Domain.Common;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IProductReviewRepository _reviewRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFileStorageService _fileStorageService;
    private readonly IServiceErrorContainer _errorContainer;

    public ProductService(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        IProductReviewRepository reviewRepository,
        IUnitOfWork unitOfWork,
        IFileStorageService fileStorageService,
        IServiceErrorContainer errorContainer)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _reviewRepository = reviewRepository;
        _unitOfWork = unitOfWork;
        _fileStorageService = fileStorageService;
        _errorContainer = errorContainer;
    }

    public async Task CreateAsync(CreateProductDTO model)
    {
        if (!await ValidateCategoryExistsAsync(model.CategoryId))
            return;

        var savedImages = await SaveImagesAsync(model.Images);
        if (savedImages.Count == 0)
        {
            _errorContainer.AddError("images", "Please upload at least one valid product image (.jpg, .jpeg, .png, .webp).");
            return;
        }

        var product = model.ToEntity();
        product.Description = HtmlContentSanitizer.Sanitize(product.Description);
        product.Images = savedImages;
        ProductStockHelper.NormalizeInventory(product);

        await _productRepository.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<(List<ListProductValueVM> Values, int TotalCount)> GetAdminListAsync(
        int page,
        int itemsPerPage,
        string? sortKey,
        string? sortOrder)
    {
        var safePage = Math.Max(1, page);
        var skip = itemsPerPage > 0 ? (safePage - 1) * itemsPerPage : 0;
        var isDesc = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);

        var (items, totalCount) = await _productRepository.GetAdminPagedAsync(
            skip,
            itemsPerPage,
            sortKey,
            isDesc);

        var stats = await _reviewRepository.GetRatingStatsByProductIdsAsync(items.Select(x => x.Id));
        var vms = items.Select(x =>
        {
            var vm = x.ToListValueVM();
            if (stats.TryGetValue(x.Id, out var stat))
            {
                vm.Rating = stat.AverageRating;
                vm.ReviewCount = stat.ReviewCount;
            }
            return vm;
        }).ToList();

        return (vms, totalCount);
    }

    public async Task<List<LowStockProductVM>> GetLowStockAsync(int threshold = 5, int take = 15)
    {
        var items = await _productRepository.GetLowStockAsync(threshold, take);
        return items.Select(x => new LowStockProductVM
        {
            Id = x.Id,
            Name = x.Name,
            Price = x.Price,
            Stock = x.Stock,
            Image = x.Images.FirstOrDefault(),
            VariantCount = x.VariantStocks?.Count ?? 0,
            OutOfStockVariantCount = x.VariantStocks?.Count(v => v.Stock <= 0) ?? 0
        }).ToList();
    }

    public async Task<UpdateProductVM?> GetForUpdateAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        return product?.ToUpdateVM();
    }

    public async Task UpdateAsync(UpdateProductDTO model)
    {
        var existing = await _productRepository.GetByIdAsync(model.Id);
        if (existing == null)
        {
            _errorContainer.AddModelOnlyError("This value doesnt exist");
            return;
        }

        if (!await ValidateCategoryExistsAsync(model.CategoryId))
            return;

        var savedImages = await SaveImagesAsync(model.Images);
        if (savedImages.Count == 0)
        {
            _errorContainer.AddError("images", "Please keep or upload at least one valid product image.");
            return;
        }

        model.ApplyTo(existing);
        existing.Description = HtmlContentSanitizer.Sanitize(existing.Description);
        existing.Images = savedImages;
        ProductStockHelper.NormalizeInventory(existing);

        _productRepository.Update(existing);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var removed = await _productRepository.RemoveByIdAsync(id);
        if (!removed)
        {
            _errorContainer.AddModelOnlyError("Object not found");
            return;
        }

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<(List<ListProductValueVM> Values, int Count)> GetCatalogListAsync(
        List<int>? categories,
        ProductSortByEnum sort,
        int? min,
        int? max,
        string? search,
        int page = 1,
        bool inStockOnly = false)
    {
        var (items, count) = await _productRepository.GetCatalogFilteredAsync(
            categories,
            sort,
            min,
            max,
            search,
            Math.Max(1, page),
            inStockOnly: inStockOnly);

        var stats = await _reviewRepository.GetRatingStatsByProductIdsAsync(items.Select(x => x.Id));
        var vms = items.Select(x =>
        {
            var vm = x.ToListValueVM();
            if (stats.TryGetValue(x.Id, out var stat))
            {
                vm.Rating = stat.AverageRating;
                vm.ReviewCount = stat.ReviewCount;
            }
            return vm;
        }).ToList();

        return (vms, count);
    }

    public async Task<GetProductValueVM?> GetByIdAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null)
            return null;

        var vm = product.ToGetValueVM();
        var stats = await _reviewRepository.GetRatingStatsByProductIdsAsync(new[] { product.Id });
        if (stats.TryGetValue(product.Id, out var stat))
        {
            vm.Rating = stat.AverageRating;
            vm.ReviewCount = stat.ReviewCount;
        }
        return vm;
    }

    private async Task<bool> ValidateCategoryExistsAsync(int? categoryId)
    {
        if (!categoryId.HasValue)
            return true;

        if (categoryId.Value <= 0 || !await _categoryRepository.AnyAsync(x => x.Id == categoryId.Value))
        {
            _errorContainer.AddError("categoryId", "Selected category was not found.");
            return false;
        }

        return true;
    }

    private async Task<List<string>> SaveImagesAsync(List<FileUploadItem> images)
    {
        var result = new List<string>();
        foreach (var img in images)
        {
            if (img.Content != null)
            {
                var savedPath = await _fileStorageService.SaveFileAsync(img, Path.Combine("Admin", "Product"));
                if (!string.IsNullOrEmpty(savedPath))
                    result.Add(savedPath);
            }
            else if (IsSafeExistingImageLink(img.Link))
            {
                result.Add(img.Link!.Trim());
            }
        }
        return result;
    }

    private static bool IsSafeExistingImageLink(string? link)
    {
        if (string.IsNullOrWhiteSpace(link))
            return false;

        var trimmed = link.Trim();
        if (trimmed.Contains("..", StringComparison.Ordinal))
            return false;

        if (trimmed.StartsWith("/Admin/Product/", StringComparison.OrdinalIgnoreCase)
            || trimmed.StartsWith("Admin/Product/", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return Uri.TryCreate(trimmed, UriKind.Absolute, out var uri)
               && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp);
    }
}
