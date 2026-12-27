using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.Auth;
using Ecommerce.Application.Mappings;
using Ecommerce.Domain.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.WebUtilities;
using System.Security.Claims;
using System.Text;

namespace Ecommerce.Controllers;

public class IdentityController : Controller
{
    private readonly IIdentityService _identityService;
    private readonly IMailService _mailService;
    private readonly IShoppingCartService _shoppingCartService;
    private readonly IServiceErrorContainer _errorContainer;
    private readonly IRoleService _roleService;
    private readonly IAntiforgery _antiforgery;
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
        IAntiforgery antiforgery,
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
        _antiforgery = antiforgery;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
        _forgotPasswordValidator = forgotPasswordValidator;
        _changePasswordValidator = changePasswordValidator;
        _updateProfileValidator = updateProfileValidator;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult CsrfToken()
    {
        IssueXsrfCookie();
        return NoContent();
    }

    [HttpPost]
    [EnableRateLimiting("auth")]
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
    [EnableRateLimiting("mail")]
    public async Task<IActionResult> ResendConfirmationEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return BadRequest(new Dictionary<string, string> { ["email"] = "Email is required." });

        // Always return 200 OK regardless of whether the email exists to prevent account enumeration.
        var user = await _identityService.FindUserSilentlyAsync(email);
        if (user is { EmailConfirmed: false })
        {
            try
            {
                var token = await _identityService.CreateEmailConfirmationTokenAsync(user);
                await _mailService.SendConfirmationMailAsync(user, token);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to resend confirmation email for {Email}.", email);
            }
        }

        return Ok();
    }

    [HttpPost]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Login(LoginDTO model)
    {
        _errorContainer.BindValidation(await _loginValidator.ValidateAsync(model));

        var user = await _errorContainer.ExecuteAsync(() =>
            _identityService.LoginWithCredentialsAsync(model.Email, model.Password));

        if (_errorContainer.IsSuccess && user != null)
        {
            await _errorContainer.ExecuteAsync(() => _shoppingCartService.CookieCartConvertToDbCartAsync(user));
            // Update HttpContext.User immediately so the refreshed XSRF-TOKEN matches the newly authenticated identity.
            HttpContext.User = new ClaimsPrincipal(new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.Name, user.UserName ?? user.Email ?? string.Empty) },
                "Identity.Application"));
            IssueXsrfCookie();
        }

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
    [EnableRateLimiting("auth")]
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
        var user = await _identityService.FindUserSilentlyAsync(userId);
        if (user == null)
        {
            return BadRequest(new Dictionary<string, string>
            {
                ["ModelOnly"] = "Invalid or expired confirmation link."
            });
        }

        await _errorContainer.ExecuteAsync(() => _identityService.ConfirmEmailAsync(user, decodedToken));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    [EnableRateLimiting("mail")]
    public async Task<IActionResult> ForgotPasswordRequest(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return BadRequest(new Dictionary<string, string> { ["email"] = "Please enter your email address." });

        // Always return 200 OK regardless of whether the email exists to prevent account enumeration.
        var user = await _identityService.FindUserSilentlyAsync(email);
        if (user != null)
        {
            try
            {
                var token = await _identityService.CreatePasswordResetTokenAsync(user);
                await _mailService.SendPasswordResetMailAsync(user, token);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Password reset email failed to send for {Email}.", email);
            }
        }

        return Ok();
    }

    [HttpPost]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> ForgotPasswordConfirm(ForgotPasswordConfirmDTO model)
    {
        _errorContainer.BindValidation(await _forgotPasswordValidator.ValidateAsync(model));
        var decodedToken = DecodeIdentityToken(model.Token);
        var user = await _identityService.FindUserSilentlyAsync(model.UserId);
        if (user == null)
        {
            return BadRequest(new Dictionary<string, string>
            {
                ["ModelOnly"] = "Invalid or expired password reset link."
            });
        }

        await _errorContainer.ExecuteAsync(() => _identityService.ResetPasswordAsync(user, decodedToken, model.NewPassword));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [Authorize]
    [HttpPost]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> PasswordChange(ChangePasswordDTO model)
    {
        _errorContainer.BindValidation(await _changePasswordValidator.ValidateAsync(model));
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        await _errorContainer.ExecuteAsync(() => _identityService.ChangePasswordAsync(user!, model));
        if (_errorContainer.IsSuccess)
        {
            HttpContext.User = new ClaimsPrincipal(new ClaimsIdentity());
            IssueXsrfCookie();
        }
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
        HttpContext.User = new ClaimsPrincipal(new ClaimsIdentity());
        IssueXsrfCookie();
        return Ok();
    }

    private void IssueXsrfCookie()
    {
        var tokens = _antiforgery.GetAndStoreTokens(HttpContext);
        if (!string.IsNullOrEmpty(tokens.RequestToken))
        {
            Response.Cookies.Append("XSRF-TOKEN", tokens.RequestToken, new CookieOptions
            {
                HttpOnly = false,
                IsEssential = true,
                SameSite = SameSiteMode.Lax,
                Secure = Request.IsHttps,
                Path = "/"
            });
        }
    }

    private static string DecodeIdentityToken(string rawToken)
    {
        if (string.IsNullOrWhiteSpace(rawToken))
            return string.Empty;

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
