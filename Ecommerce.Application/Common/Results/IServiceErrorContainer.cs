using FluentValidation.Results;

namespace Ecommerce.Application.Common.Results;

public interface IServiceErrorContainer
{
    Dictionary<string, string> Errors { get; }
    bool IsSuccess { get; }
    Task<T?> ExecuteAsync<T>(Func<Task<T>> func);
    Task ExecuteAsync(Func<Task> func);
    T? Execute<T>(Func<T> func);
    void AddError(string key, string message);
    void AddModelOnlyError(string message);
    void BindError(Dictionary<string, string> errors);
    void BindValidation(ValidationResult validation);
}
