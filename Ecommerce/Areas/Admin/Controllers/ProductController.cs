using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.Products;
using Ecommerce.Models;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Areas.Admin.Controllers;

// TODO: Add [Authorize(Roles = "Admin")] before production deployment.
[Area("Admin")]
public class ProductController : Controller
{
    private readonly IProductService _productService;
    private readonly IServiceErrorContainer _errorContainer;
    private readonly IValidator<CreateProductDTO> _createValidator;
    private readonly IValidator<UpdateProductDTO> _updateValidator;

    public ProductController(
        IProductService productService,
        IServiceErrorContainer errorContainer,
        IValidator<CreateProductDTO> createValidator,
        IValidator<UpdateProductDTO> updateValidator)
    {
        _productService = productService;
        _errorContainer = errorContainer;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateProductRequest model)
    {
        var (dto, streams) = model.ToDto();
        try
        {
            _errorContainer.BindValidation(await _createValidator.ValidateAsync(dto));
            await _errorContainer.ExecuteAsync(() => _productService.CreateAsync(dto));
            return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
        }
        finally
        {
            foreach (var stream in streams)
                await stream.DisposeAsync();
        }
    }

    public async Task<IActionResult> GetList(int page = 1, int itemsPerPage = 20, string? sortKey = null, string? sortOrder = null)
    {
        var (values, totalCount) = await _productService.GetAdminListAsync(page, itemsPerPage, sortKey, sortOrder);
        return Ok(new { values, totalCount });
    }

    public async Task<IActionResult> LowStock(int threshold = 5, int take = 15)
    {
        var values = await _productService.GetLowStockAsync(threshold, take);
        return Ok(values);
    }

    public async Task<IActionResult> Update(int id)
    {
        var product = await _productService.GetForUpdateAsync(id);
        return product != null ? Ok(product) : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Update(UpdateProductRequest model)
    {
        var (dto, streams) = model.ToDto();
        try
        {
            _errorContainer.BindValidation(await _updateValidator.ValidateAsync(dto));
            await _errorContainer.ExecuteAsync(() => _productService.UpdateAsync(dto));
            return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
        }
        finally
        {
            foreach (var stream in streams)
                await stream.DisposeAsync();
        }
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _errorContainer.ExecuteAsync(() => _productService.DeleteAsync(id));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }
}
