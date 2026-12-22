using FluentValidation.Results;

namespace Ecommerce.Application.Common.Results;

public class ServiceErrorContainer : IServiceErrorContainer
{
    public Dictionary<string, string> Errors { get; } = new();
    public bool IsSuccess => Errors.Count == 0;

    public async Task<T?> ExecuteAsync<T>(Func<Task<T>> func)
    {
        if (!IsSuccess)
            return default;

        return await func();
    }

    public async Task ExecuteAsync(Func<Task> func)
    {
        if (!IsSuccess)
            return;

        await func();
    }

    public T? Execute<T>(Func<T> func)
    {
        if (!IsSuccess)
            return default;

        return func();
    }

    public void AddError(string key, string message)
    {
        if (!Errors.TryAdd(key, message))
            Errors[key] = $"{Errors[key]}\n{message}";
    }

    public void AddModelOnlyError(string message)
    {
        AddError("ModelOnly", message);
    }

    public void BindError(Dictionary<string, string> errors)
    {
        foreach (var item in errors)
            AddError(item.Key, item.Value);
    }

    public void BindValidation(ValidationResult validation)
    {
        BindError(validation.ToErrorModel());
    }
}
