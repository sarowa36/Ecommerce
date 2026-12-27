using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.Auth;
using Ecommerce.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace Ecommerce.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private static readonly PasswordHasher<ApplicationUser> DummyHasher = new();
    private static readonly ApplicationUser DummyUser = new() { UserName = "dummy@invalid.local" };
    private static readonly string DummyPasswordHash = DummyHasher.HashPassword(DummyUser, "DummyTimingGuard!2026");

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

    public async Task<ApplicationUser?> LoginWithCredentialsAsync(string emailOrUsername, string password)
    {
        var user = await FindUserSilentlyAsync(emailOrUsername);
        if (user == null)
        {
            // Mitigate timing-based account enumeration when user does not exist.
            DummyHasher.VerifyHashedPassword(DummyUser, DummyPasswordHash, password ?? string.Empty);
            _errorContainer.AddModelOnlyError("Email or password is invalid.");
            return null;
        }

        await LoginAsync(user, password);
        return _errorContainer.IsSuccess ? user : null;
    }

    public async Task LoginAsync(string usernameOrEmail, string password)
    {
        await LoginWithCredentialsAsync(usernameOrEmail, password);
    }

    public async Task LoginAsync(ApplicationUser user, string password)
    {
        if (await _userManager.IsLockedOutAsync(user))
        {
            _errorContainer.AddModelOnlyError("Your account is temporarily locked out. Please try again later.");
            return;
        }

        // Verify password BEFORE revealing email confirmation state to prevent unauthenticated account enumeration.
        var passwordValid = await _userManager.CheckPasswordAsync(user, password);
        if (!passwordValid)
        {
            if (_userManager.SupportsUserLockout && await _userManager.GetLockoutEnabledAsync(user))
            {
                await _userManager.AccessFailedAsync(user);
                if (await _userManager.IsLockedOutAsync(user))
                {
                    _errorContainer.AddModelOnlyError("Your account is temporarily locked out. Please try again later.");
                    return;
                }
            }

            _errorContainer.AddModelOnlyError("Email or password is invalid.");
            return;
        }

        if (_userManager.SupportsUserLockout)
            await _userManager.ResetAccessFailedCountAsync(user);

        if (_userManager.Options.SignIn.RequireConfirmedEmail && !await _userManager.IsEmailConfirmedAsync(user))
        {
            _errorContainer.AddModelOnlyError("Please confirm your email address before signing in.");
            return;
        }

        await _signInManager.SignInAsync(user, isPersistent: true);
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
        var user = await FindUserSilentlyAsync(usernameOrEmail);
        if (user == null)
            _errorContainer.AddModelOnlyError("User Not Found");

        return user;
    }

    public async Task<ApplicationUser?> FindUserSilentlyAsync(string usernameOrEmailOrId)
    {
        if (string.IsNullOrWhiteSpace(usernameOrEmailOrId))
            return null;

        var key = usernameOrEmailOrId.Trim();
        return await _userManager.FindByIdAsync(key)
               ?? await _userManager.FindByNameAsync(key)
               ?? await _userManager.FindByEmailAsync(key);
    }

    public Task LogoutAsync()
    {
        return _signInManager.SignOutAsync();
    }
}
