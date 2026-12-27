using Ecommerce.Application.DTOs.Products;
using Ecommerce.Application.ViewModels.Products;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Application.Abstractions.Services;

public interface IProductService
{
    Task CreateAsync(CreateProductDTO model);
    Task<(List<ListProductValueVM> Values, int TotalCount)> GetAdminListAsync(int page, int itemsPerPage, string? sortKey, string? sortOrder);
    Task<List<LowStockProductVM>> GetLowStockAsync(int threshold = 5, int take = 15);
    Task<UpdateProductVM?> GetForUpdateAsync(int id);
    Task UpdateAsync(UpdateProductDTO model);
    Task DeleteAsync(int id);
    Task<(List<ListProductValueVM> Values, int Count)> GetCatalogListAsync(
        List<int>? categories,
        ProductSortByEnum sort,
        int? min,
        int? max,
        string? search,
        int page = 1,
        bool inStockOnly = false);
    Task<GetProductValueVM?> GetByIdAsync(int id);
}
