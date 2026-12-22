using Ecommerce.Application.Common.Models;

namespace Ecommerce.Application.Abstractions.Services;

public interface IFileStorageService
{
    Task<string> SaveFileAsync(FileUploadItem file, string relativeFolder);
}
