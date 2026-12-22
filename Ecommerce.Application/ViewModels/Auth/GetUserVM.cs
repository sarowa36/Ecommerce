namespace Ecommerce.Application.ViewModels.Auth;

public class GetUserVM
{
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = new();
    public string? PhoneNumber { get; set; }
}
