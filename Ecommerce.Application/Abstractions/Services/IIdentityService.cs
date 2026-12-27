using Ecommerce.Application.DTOs.Auth;
using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Abstractions.Services;

public interface IIdentityService
{
    Task CreateUserAsync(ApplicationUser user, string password);
    Task<string> CreateEmailConfirmationTokenAsync(ApplicationUser user);
    Task ConfirmEmailAsync(ApplicationUser user, string token);
    Task<ApplicationUser?> LoginWithCredentialsAsync(string emailOrUsername, string password);
    Task LoginAsync(string usernameOrEmail, string password);
    Task LoginAsync(ApplicationUser user, string password);
    Task LoginAsync(ApplicationUser user);
    Task<string> CreatePasswordResetTokenAsync(ApplicationUser user);
    Task ResetPasswordAsync(ApplicationUser user, string resetToken, string newPassword);
    Task ChangePasswordAsync(ApplicationUser user, ChangePasswordDTO model);
    Task UpdateProfileAsync(ApplicationUser user, UpdateProfileDTO model);
    Task<ApplicationUser?> GetCurrentUserAsync();
    Task<ApplicationUser?> GetUserAsync(string usernameOrEmail);
    Task<ApplicationUser?> FindUserSilentlyAsync(string usernameOrEmailOrId);
    Task LogoutAsync();
}
