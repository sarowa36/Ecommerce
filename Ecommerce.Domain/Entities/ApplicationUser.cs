using Microsoft.AspNetCore.Identity;

namespace Ecommerce.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public List<UserAddress> Addresses { get; set; } = new();
}
