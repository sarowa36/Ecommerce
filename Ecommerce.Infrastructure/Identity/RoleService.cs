using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Ecommerce.Infrastructure.Identity;

public class RoleService : IRoleService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IServiceErrorContainer _errorContainer;

    public RoleService(UserManager<ApplicationUser> userManager, IServiceErrorContainer errorContainer)
    {
        _userManager = userManager;
        _errorContainer = errorContainer;
    }

    public async Task AssignUserRoleAsync(ApplicationUser user)
    {
        var result = await _userManager.AddToRoleAsync(user, "User");
        _errorContainer.BindError(result.ToErrorModel());
    }

    public async Task AssignRolesToUserAsync(ApplicationUser user, string[] roles)
    {
        var userRoles = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, userRoles);
        await _userManager.AddToRolesAsync(user, roles);
    }

    public async Task<List<string>> GetUserRolesAsync(ApplicationUser user)
    {
        return (await _userManager.GetRolesAsync(user)).ToList();
    }
}
