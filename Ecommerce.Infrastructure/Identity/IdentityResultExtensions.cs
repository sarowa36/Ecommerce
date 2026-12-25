using Microsoft.AspNetCore.Identity;

namespace Ecommerce.Infrastructure.Identity;

public static class IdentityResultExtensions
{
    public static Dictionary<string, string> ToErrorModel(this IdentityResult result)
    {
        if (!result.Errors.Any())
            return new Dictionary<string, string>();

        var message = string.Concat(result.Errors.Select(e => $"{e.Description}\n")).TrimEnd();
        return new Dictionary<string, string> { { "ModelOnly", message } };
    }

    public static Dictionary<string, string> ToErrorModel(this SignInResult result)
    {
        if (result.Succeeded)
            return new Dictionary<string, string>();

        string message;
        if (result.IsLockedOut)
            message = "Your account is temporarily locked out. Please try again later.";
        else if (result.IsNotAllowed)
            message = "Please confirm your email address before signing in.";
        else if (result.RequiresTwoFactor)
            message = "Two-factor authentication is required.";
        else
            message = "Email or password is invalid.";

        return new Dictionary<string, string> { { "ModelOnly", message } };
    }
}
