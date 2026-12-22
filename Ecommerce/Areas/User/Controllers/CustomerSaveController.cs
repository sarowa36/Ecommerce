using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.CustomerSaves;
using Ecommerce.Application.Mappings;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Areas.User.Controllers;

[Area("User")]
[Authorize(Roles = "User")]
public class CustomerSaveController : Controller
{
    private readonly ICustomerSaveService _service;
    private readonly IServiceErrorContainer _errorContainer;
    private readonly IIdentityService _identityService;
    private readonly IValidator<CreateCustomerSaveDTO> _createValidator;
    private readonly IValidator<CreateCustomerSaveItemDTO> _addItemValidator;
    private readonly IValidator<UpdateCustomerSaveDTO> _updateValidator;
    private readonly IValidator<DeleteCustomerSaveDTO> _deleteValidator;
    private readonly IValidator<DeleteCustomerSaveItemDTO> _deleteItemValidator;

    public CustomerSaveController(
        ICustomerSaveService service,
        IServiceErrorContainer errorContainer,
        IIdentityService identityService,
        IValidator<CreateCustomerSaveDTO> createValidator,
        IValidator<CreateCustomerSaveItemDTO> addItemValidator,
        IValidator<UpdateCustomerSaveDTO> updateValidator,
        IValidator<DeleteCustomerSaveDTO> deleteValidator,
        IValidator<DeleteCustomerSaveItemDTO> deleteItemValidator)
    {
        _service = service;
        _errorContainer = errorContainer;
        _identityService = identityService;
        _createValidator = createValidator;
        _addItemValidator = addItemValidator;
        _updateValidator = updateValidator;
        _deleteValidator = deleteValidator;
        _deleteItemValidator = deleteItemValidator;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateCustomerSaveDTO model)
    {
        _errorContainer.BindValidation(await _createValidator.ValidateAsync(model));
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());

        var entity = model.ToEntity();
        if (_errorContainer.IsSuccess && user != null)
            entity.UserId = user.Id;

        await _errorContainer.ExecuteAsync(() => _service.CreateAsync(entity));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> AddItem(CreateCustomerSaveItemDTO model)
    {
        _errorContainer.BindValidation(await _addItemValidator.ValidateAsync(model));
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        await _errorContainer.ExecuteAsync(() => _service.AddItemAsync(user!.Id, model.CustomerSaveId, model.ProductId));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    public async Task<IActionResult> Get(int id)
    {
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        var entity = await _errorContainer.ExecuteAsync(() => _service.GetWithItemsAsync(id, user!.Id));
        return _errorContainer.IsSuccess ? Ok(entity?.ToVM()) : BadRequest(_errorContainer.Errors);
    }

    public async Task<IActionResult> GetList()
    {
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        var entities = await _errorContainer.ExecuteAsync(() => _service.GetListWithItemsAsync(user!.Id));
        return _errorContainer.IsSuccess
            ? Ok(entities!.Select(x => x.ToVM()).ToList())
            : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> Update(UpdateCustomerSaveDTO model)
    {
        _errorContainer.BindValidation(await _updateValidator.ValidateAsync(model));
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        var entity = await _errorContainer.ExecuteAsync(() => _service.GetAsync(model.Id, user!.Id));
        if (_errorContainer.IsSuccess && entity != null && user != null)
        {
            entity.UserId = user.Id;
            model.ApplyTo(entity);
        }

        await _errorContainer.ExecuteAsync(() => _service.UpdateAsync(entity!));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(DeleteCustomerSaveDTO model)
    {
        _errorContainer.BindValidation(await _deleteValidator.ValidateAsync(model));
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        await _errorContainer.ExecuteAsync(() => _service.DeleteAsync(model.SaveId, user!.Id));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteItem(DeleteCustomerSaveItemDTO model)
    {
        _errorContainer.BindValidation(await _deleteItemValidator.ValidateAsync(model));
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        await _errorContainer.ExecuteAsync(() => _service.DeleteItemAsync(user!.Id, model.SaveId, model.ProductId));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }
}
