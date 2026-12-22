namespace Ecommerce.Application.Common.Models;

public class FileUploadItem
{
    public Stream? Content { get; set; }
    public string? FileName { get; set; }
    public string? ContentType { get; set; }
    public long Length { get; set; }
    public string? Link { get; set; }
}
