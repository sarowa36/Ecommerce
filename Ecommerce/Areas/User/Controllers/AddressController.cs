using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.Addresses;
using Ecommerce.Application.Mappings;
using Ecommerce.Domain.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Areas.User.Controllers;

[Area("User")]
[Authorize(Roles = "User")]
public class AddressController : Controller
{
    private readonly IUserAddressService _userAddressService;
    private readonly IServiceErrorContainer _errorContainer;
    private readonly IIdentityService _identityService;
    private readonly IValidator<CreateAddressDTO> _createValidator;
    private readonly IValidator<UpdateAddressDTO> _updateValidator;

    public AddressController(
        IUserAddressService userAddressService,
        IServiceErrorContainer errorContainer,
        IIdentityService identityService,
        IValidator<CreateAddressDTO> createValidator,
        IValidator<UpdateAddressDTO> updateValidator)
    {
        _userAddressService = userAddressService;
        _errorContainer = errorContainer;
        _identityService = identityService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateAddressDTO model)
    {
        _errorContainer.BindValidation(await _createValidator.ValidateAsync(model));
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());

        UserAddress address = new();
        if (_errorContainer.IsSuccess && user != null)
        {
            address = model.ToEntity();
            address.User = user;
            address.UserId = user.Id;
        }

        await _errorContainer.ExecuteAsync(() => _userAddressService.CreateAddressAsync(address));
        return _errorContainer.IsSuccess ? Ok(new { id = address.Id }) : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> Update(UpdateAddressDTO model)
    {
        _errorContainer.BindValidation(await _updateValidator.ValidateAsync(model));
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());

        UserAddress address = new();
        if (_errorContainer.IsSuccess && user != null)
        {
            address = model.ToEntity();
            address.UserId = user.Id;
        }

        await _errorContainer.ExecuteAsync(() => _userAddressService.UpdateAddressAsync(address));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    public async Task<IActionResult> GetList()
    {
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        var addresses = await _errorContainer.ExecuteAsync(() => _userAddressService.GetListAsync(user!));
        return _errorContainer.IsSuccess
            ? Ok(addresses!.Select(x => x.ToListValueVM()).ToList())
            : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        await _errorContainer.ExecuteAsync(() => _userAddressService.DeleteAddressAsync(user!, id));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }
}
