using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.Auth;
using Ecommerce.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace Ecommerce.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IServiceErrorContainer _errorContainer;

    public IdentityService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IHttpContextAccessor httpContextAccessor,
        IServiceErrorContainer errorContainer)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _httpContextAccessor = httpContextAccessor;
        _errorContainer = errorContainer;
    }

    public async Task CreateUserAsync(ApplicationUser user, string password)
    {
        var result = await _userManager.CreateAsync(user, password);
        _errorContainer.BindError(result.ToErrorModel());
    }

    public Task<string> CreateEmailConfirmationTokenAsync(ApplicationUser user)
    {
        return _userManager.GenerateEmailConfirmationTokenAsync(user);
    }

    public async Task ConfirmEmailAsync(ApplicationUser user, string token)
    {
        var result = await _userManager.ConfirmEmailAsync(user, token);
        _errorContainer.BindError(result.ToErrorModel());
    }

    public async Task LoginAsync(string usernameOrEmail, string password)
    {
        var user = await _userManager.FindByNameAsync(usernameOrEmail)
                   ?? await _userManager.FindByEmailAsync(usernameOrEmail);

        if (user == null)
        {
            _errorContainer.AddModelOnlyError("User Not Found");
            return;
        }

        await LoginAsync(user, password);
    }

    public async Task LoginAsync(ApplicationUser user, string password)
    {
        var result = await _signInManager.PasswordSignInAsync(user, password, isPersistent: true, lockoutOnFailure: false);
        _errorContainer.BindError(result.ToErrorModel());
    }

    public Task LoginAsync(ApplicationUser user)
    {
        return _signInManager.SignInAsync(user, isPersistent: true);
    }

    public Task<string> CreatePasswordResetTokenAsync(ApplicationUser user)
    {
        return _userManager.GeneratePasswordResetTokenAsync(user);
    }

    public async Task ResetPasswordAsync(ApplicationUser user, string resetToken, string newPassword)
    {
        var result = await _userManager.ResetPasswordAsync(user, resetToken, newPassword);
        if (result.Succeeded)
            await _userManager.UpdateSecurityStampAsync(user);
        else
            _errorContainer.BindError(result.ToErrorModel());
    }

    public async Task ChangePasswordAsync(ApplicationUser user, ChangePasswordDTO model)
    {
        var result = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
        _errorContainer.BindError(result.ToErrorModel());
        if (_errorContainer.IsSuccess)
        {
            await _userManager.UpdateSecurityStampAsync(user);
            await _signInManager.SignOutAsync();
        }
    }

    public async Task UpdateProfileAsync(ApplicationUser user, UpdateProfileDTO model)
    {
        user.Name = model.Name.Trim();
        user.Surname = model.Surname.Trim();
        user.PhoneNumber = model.PhoneNumber.Trim();

        var result = await _userManager.UpdateAsync(user);
        _errorContainer.BindError(result.ToErrorModel());
    }

    public async Task<ApplicationUser?> GetCurrentUserAsync()
    {
        var principal = _httpContextAccessor.HttpContext?.User;
        if (principal == null)
        {
            _errorContainer.AddModelOnlyError("User Not Found");
            return null;
        }

        var user = await _userManager.GetUserAsync(principal);
        if (user == null)
            _errorContainer.AddModelOnlyError("User Not Found");

        return user;
    }

    public async Task<ApplicationUser?> GetUserAsync(string usernameOrEmail)
    {
        if (string.IsNullOrWhiteSpace(usernameOrEmail))
        {
            _errorContainer.AddModelOnlyError("User Not Found");
            return null;
        }

        var key = usernameOrEmail.Trim();
        var user = await _userManager.FindByIdAsync(key)
                   ?? await _userManager.FindByNameAsync(key)
                   ?? await _userManager.FindByEmailAsync(key);

        if (user == null)
            _errorContainer.AddModelOnlyError("User Not Found");

        return user;
    }

    public Task LogoutAsync()
    {
        return _signInManager.SignOutAsync();
    }
}
