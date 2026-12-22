using FluentValidation.Results;

namespace Ecommerce.Application.Common.Results;

public static class ValidationResultExtensions
{
    public static Dictionary<string, string> ToErrorModel(this ValidationResult result)
    {
        var data = new Dictionary<string, string>();
        foreach (var error in result.Errors)
        {
            if (!data.TryAdd(error.PropertyName, error.ErrorMessage))
                data[error.PropertyName] = $"{data[error.PropertyName]}\n{error.ErrorMessage}";
        }
        return data;
    }
}
