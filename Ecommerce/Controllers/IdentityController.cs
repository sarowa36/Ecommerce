using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.Auth;
using Ecommerce.Application.Mappings;
using Ecommerce.Domain.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;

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
    private readonly ILogger<IdentityController> _logger;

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
        IValidator<UpdateProfileDTO> updateProfileValidator,
        ILogger<IdentityController> logger)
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
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterDTO model)
    {
        _errorContainer.BindValidation(await _registerValidator.ValidateAsync(model));

        var user = new ApplicationUser
        {
            Email = model.Email.Trim(),
            PhoneNumber = model.PhoneNumber.Trim(),
            UserName = model.Email.Trim(),
            Name = model.Name.Trim(),
            Surname = model.Surname.Trim()
        };

        await _errorContainer.ExecuteAsync(() => _identityService.CreateUserAsync(user, model.Password));
        await _errorContainer.ExecuteAsync(() => _roleService.AssignUserRoleAsync(user));
        var token = await _errorContainer.ExecuteAsync(() => _identityService.CreateEmailConfirmationTokenAsync(user));

        if (_errorContainer.IsSuccess && !string.IsNullOrEmpty(token))
        {
            try
            {
                await _mailService.SendConfirmationMailAsync(user, token);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Registration succeeded for {Email}, but confirmation email failed to send.", user.Email);
            }
        }

        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> ResendConfirmationEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return BadRequest(new Dictionary<string, string> { ["email"] = "Email is required." });

        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetUserAsync(email));
        if (_errorContainer.IsSuccess && user is { EmailConfirmed: false })
        {
            var token = await _identityService.CreateEmailConfirmationTokenAsync(user);
            await _errorContainer.ExecuteAsync(() => _mailService.SendConfirmationMailAsync(user, token));
        }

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
        if (User.Identity?.IsAuthenticated != true)
            return Ok();

        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        var roles = await _errorContainer.ExecuteAsync(() => _roleService.GetUserRolesAsync(user!));
        if (_errorContainer.IsSuccess && user != null)
            return Ok(user.ToGetUserVM(roles ?? new List<string>()));

        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> EmailConfirm(string userId, string token)
    {
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(token))
        {
            return BadRequest(new Dictionary<string, string>
            {
                ["ModelOnly"] = "Invalid confirmation link."
            });
        }

        var decodedToken = DecodeIdentityToken(token);
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetUserAsync(userId));
        await _errorContainer.ExecuteAsync(() => _identityService.ConfirmEmailAsync(user!, decodedToken));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> ForgotPasswordRequest(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return BadRequest(new Dictionary<string, string> { ["email"] = "Please enter your email address." });

        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetUserAsync(email));
        var token = await _errorContainer.ExecuteAsync(() => _identityService.CreatePasswordResetTokenAsync(user!));
        await _errorContainer.ExecuteAsync(() => _mailService.SendPasswordResetMailAsync(user!, token!));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> ForgotPasswordConfirm(ForgotPasswordConfirmDTO model)
    {
        _errorContainer.BindValidation(await _forgotPasswordValidator.ValidateAsync(model));
        var decodedToken = DecodeIdentityToken(model.Token);
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetUserAsync(model.UserId));
        await _errorContainer.ExecuteAsync(() => _identityService.ResetPasswordAsync(user!, decodedToken, model.NewPassword));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> PasswordChange(ChangePasswordDTO model)
    {
        _errorContainer.BindValidation(await _changePasswordValidator.ValidateAsync(model));
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        await _errorContainer.ExecuteAsync(() => _identityService.ChangePasswordAsync(user!, model));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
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
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await _errorContainer.ExecuteAsync(() => _identityService.LogoutAsync());
        return Ok();
    }

    private static string DecodeIdentityToken(string rawToken)
    {
        if (string.IsNullOrWhiteSpace(rawToken))
            return string.Empty;

        // If already contains standard Base64 '+', '/', or '=' characters, treat as raw Identity token.
        if (rawToken.Contains('+') || rawToken.Contains('/') || rawToken.Contains('='))
            return rawToken;

        try
        {
            var decodedBytes = WebEncoders.Base64UrlDecode(rawToken);
            var decodedString = Encoding.UTF8.GetString(decodedBytes);
            if (!string.IsNullOrWhiteSpace(decodedString) && !decodedString.Contains('\uFFFD'))
                return decodedString;
        }
        catch
        {
            // Fall back to raw token below.
        }

        return rawToken;
    }
}
