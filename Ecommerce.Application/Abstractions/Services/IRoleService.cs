using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Abstractions.Services;

public interface IRoleService
{
    Task AssignUserRoleAsync(ApplicationUser user);
    Task AssignRolesToUserAsync(ApplicationUser user, string[] roles);
    Task<List<string>> GetUserRolesAsync(ApplicationUser user);
}
