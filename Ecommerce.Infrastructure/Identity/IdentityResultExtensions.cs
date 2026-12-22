using Microsoft.AspNetCore.Identity;

namespace Ecommerce.Infrastructure.Identity;

public static class IdentityResultExtensions
{
    public static Dictionary<string, string> ToErrorModel(this IdentityResult result)
    {
        if (!result.Errors.Any())
            return new Dictionary<string, string>();

        var message = string.Concat(result.Errors.Select(e => $"{e.Description}\n"));
        return new Dictionary<string, string> { { "ModelOnly", message } };
    }

    public static Dictionary<string, string> ToErrorModel(this SignInResult result)
    {
        var message = string.Empty;
        if (!result.Succeeded)
            message += "Email or Password is invalid\n";
        if (result.IsLockedOut)
            message += "Your account is locked out\n";
        if (result.RequiresTwoFactor)
            message += "Your account is require two factor enterance\n";
        if (result.IsNotAllowed)
            message += "Your account is not allowed\n";

        return string.IsNullOrWhiteSpace(message)
            ? new Dictionary<string, string>()
            : new Dictionary<string, string> { { "ModelOnly", message } };
    }
}
