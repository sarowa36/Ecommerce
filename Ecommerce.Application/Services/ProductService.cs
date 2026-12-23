using Ecommerce.Application.Abstractions.Persistence;
using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Models;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.Products;
using Ecommerce.Application.Mappings;
using Ecommerce.Application.ViewModels.Products;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IProductReviewRepository _reviewRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFileStorageService _fileStorageService;
    private readonly IServiceErrorContainer _errorContainer;

    public ProductService(
        IProductRepository productRepository,
        IProductReviewRepository reviewRepository,
        IUnitOfWork unitOfWork,
        IFileStorageService fileStorageService,
        IServiceErrorContainer errorContainer)
    {
        _productRepository = productRepository;
        _reviewRepository = reviewRepository;
        _unitOfWork = unitOfWork;
        _fileStorageService = fileStorageService;
        _errorContainer = errorContainer;
    }

    public async Task CreateAsync(CreateProductDTO model)
    {
        var product = model.ToEntity();
        product.Images = await SaveImagesAsync(model.Images);

        await _productRepository.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<(List<ListProductValueVM> Values, int TotalCount)> GetAdminListAsync(
        int page,
        int itemsPerPage,
        string? sortKey,
        string? sortOrder)
    {
        if (!string.IsNullOrWhiteSpace(sortKey))
            sortKey = char.ToUpper(sortKey[0]) + sortKey[1..];

        var isDesc = !string.IsNullOrWhiteSpace(sortOrder) && sortOrder == "desc";
        var (items, totalCount) = await _productRepository.GetAdminPagedAsync(
            (page - 1) * itemsPerPage,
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

        model.ApplyTo(existing);
        existing.Images = await SaveImagesAsync(model.Images);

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
        int page = 1)
    {
        var (items, count) = await _productRepository.GetCatalogFilteredAsync(
            categories,
            sort,
            min,
            max,
            search,
            page);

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
            else if (!string.IsNullOrWhiteSpace(img.Link))
            {
                result.Add(img.Link);
            }
        }
        return result;
    }
}
