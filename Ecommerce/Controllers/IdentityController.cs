using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.Auth;
using Ecommerce.Application.Mappings;
using Ecommerce.Domain.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Controllers;

public class IdentityController : Controller
{
    private readonly IIdentityService _identityService;
    private readonly IMailService _mailService;
    private readonly IShoppingCartService _shoppingCartService;
    private readonly IServiceErrorContainer _errorContainer;
    private readonly IRoleService _roleService;
    private readonly IValidator<RegisterDTO> _registerValidator;
    private readonly IValidator<LoginDTO> _loginValidator;
    private readonly IValidator<ForgotPasswordConfirmDTO> _forgotPasswordValidator;
    private readonly IValidator<ChangePasswordDTO> _changePasswordValidator;
    private readonly IValidator<UpdateProfileDTO> _updateProfileValidator;

    public IdentityController(
        IIdentityService identityService,
        IShoppingCartService shoppingCartService,
        IServiceErrorContainer errorContainer,
        IRoleService roleService,
        IMailService mailService,
        IValidator<RegisterDTO> registerValidator,
        IValidator<LoginDTO> loginValidator,
        IValidator<ForgotPasswordConfirmDTO> forgotPasswordValidator,
        IValidator<ChangePasswordDTO> changePasswordValidator,
        IValidator<UpdateProfileDTO> updateProfileValidator)
    {
        _identityService = identityService;
        _shoppingCartService = shoppingCartService;
        _errorContainer = errorContainer;
        _roleService = roleService;
        _mailService = mailService;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
        _forgotPasswordValidator = forgotPasswordValidator;
        _changePasswordValidator = changePasswordValidator;
        _updateProfileValidator = updateProfileValidator;
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterDTO model)
    {
        _errorContainer.BindValidation(await _registerValidator.ValidateAsync(model));

        var user = new ApplicationUser
        {
            Email = model.Email,
            PhoneNumber = model.PhoneNumber,
            UserName = model.Email,
            Name = model.Name,
            Surname = model.Surname
        };

        await _errorContainer.ExecuteAsync(() => _identityService.CreateUserAsync(user, model.Password));
        await _errorContainer.ExecuteAsync(() => _roleService.AssignUserRoleAsync(user));
        var token = await _errorContainer.ExecuteAsync(() => _identityService.CreateEmailConfirmationTokenAsync(user));
        await _errorContainer.ExecuteAsync(() => _mailService.SendConfirmationMailAsync(user, token!));

        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginDTO model)
    {
        _errorContainer.BindValidation(await _loginValidator.ValidateAsync(model));

        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetUserAsync(model.Email));
        await _errorContainer.ExecuteAsync(() => _identityService.LoginAsync(user!, model.Password));
        await _errorContainer.ExecuteAsync(() => _shoppingCartService.CookieCartConvertToDbCartAsync(user!));

        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    public async Task<IActionResult> GetUser()
    {
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        var roles = await _errorContainer.ExecuteAsync(() => _roleService.GetUserRolesAsync(user!));
        if (_errorContainer.IsSuccess && user != null)
            return Ok(user.ToGetUserVM(roles ?? new List<string>()));

        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> EmailConfirm(string userId, string token)
    {
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetUserAsync(userId));
        await _errorContainer.ExecuteAsync(() => _identityService.ConfirmEmailAsync(user!, token));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> ForgotPasswordRequest(string email)
    {
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetUserAsync(email));
        var token = await _errorContainer.ExecuteAsync(() => _identityService.CreatePasswordResetTokenAsync(user!));
        await _errorContainer.ExecuteAsync(() => _mailService.SendPasswordResetMailAsync(user!, token!));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> ForgotPasswordConfirm(ForgotPasswordConfirmDTO model)
    {
        _errorContainer.BindValidation(await _forgotPasswordValidator.ValidateAsync(model));
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetUserAsync(model.UserId));
        await _errorContainer.ExecuteAsync(() => _identityService.ResetPasswordAsync(user!, model.Token, model.NewPassword));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> PasswordChange(ChangePasswordDTO model)
    {
        _errorContainer.BindValidation(await _changePasswordValidator.ValidateAsync(model));
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        await _errorContainer.ExecuteAsync(() => _identityService.ChangePasswordAsync(user!, model));
        return _errorContainer.IsSuccess ? Ok(new { redirect = "/Login" }) : BadRequest(_errorContainer.Errors);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> UpdateProfile(UpdateProfileDTO model)
    {
        _errorContainer.BindValidation(await _updateProfileValidator.ValidateAsync(model));
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        await _errorContainer.ExecuteAsync(() => _identityService.UpdateProfileAsync(user!, model));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await _errorContainer.ExecuteAsync(() => _identityService.LogoutAsync());
        return Ok(new { redirect = "/" });
    }
}
