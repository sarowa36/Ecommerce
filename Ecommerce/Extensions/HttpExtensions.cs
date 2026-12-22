using Newtonsoft.Json;
using System.Text;

namespace Ecommerce.Extensions;

public static class HttpExtensions
{
    public static string GetOriginUrl(this HttpContext context)
    {
        var req = context.Request;
        return $"{req.Scheme}://{req.Host}";
    }

    public static async Task<Dictionary<string, object?>> GetAsSerializableObjectAsync(this HttpRequest request, object? model)
    {
        var result = new Dictionary<string, object?>
        {
            ["headers"] = request.Headers,
            ["route"] = request.RouteValues,
            ["method"] = request.Method,
            ["model"] = model
        };

        if (request.HasFormContentType)
        {
            result["form"] = request.Form;
        }
        else
        {
            using var memoryStream = new MemoryStream();
            await request.Body.CopyToAsync(memoryStream);
            var bodyString = Encoding.UTF8.GetString(memoryStream.ToArray());
            result["body"] = string.IsNullOrWhiteSpace(bodyString) ? null : JsonConvert.DeserializeObject(bodyString);
        }

        return result;
    }
}
