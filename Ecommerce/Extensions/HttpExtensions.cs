using Newtonsoft.Json;
using System.Text;

namespace Ecommerce.Extensions;

public static class HttpExtensions
{
    private const int MaxWebhookBodyBytes = 16 * 1024;

    private static readonly HashSet<string> SensitiveHeaders = new(StringComparer.OrdinalIgnoreCase)
    {
        "Cookie",
        "Set-Cookie",
        "Authorization",
        "Proxy-Authorization",
        "X-XSRF-TOKEN"
    };

    public static string GetOriginUrl(this HttpContext context)
    {
        var config = context.RequestServices?.GetService<IConfiguration>();
        var configuredUrl = config?["App:PublicBaseUrl"]?.Trim();
        if (!string.IsNullOrEmpty(configuredUrl)
            && Uri.TryCreate(configuredUrl, UriKind.Absolute, out var publicUri)
            && (publicUri.Scheme == Uri.UriSchemeHttps || publicUri.Scheme == Uri.UriSchemeHttp))
        {
            return configuredUrl.TrimEnd('/');
        }

        // Safe fallback only for loopback development requests if App:PublicBaseUrl was omitted.
        var req = context.Request;
        var hostName = req.Host.Host;
        if (string.Equals(hostName, "localhost", StringComparison.OrdinalIgnoreCase)
            || string.Equals(hostName, "127.0.0.1", StringComparison.Ordinal)
            || string.Equals(hostName, "::1", StringComparison.Ordinal))
        {
            var scheme = req.Scheme is "https" or "http" ? req.Scheme : "https";
            return req.Host.Port.HasValue
                ? $"{scheme}://{hostName}:{req.Host.Port.Value}"
                : $"{scheme}://{hostName}";
        }

        return "https://localhost:7121";
    }

    public static async Task<Dictionary<string, object?>> GetAsSerializableObjectAsync(this HttpRequest request, object? model)
    {
        var safeHeaders = request.Headers
            .Where(h => !SensitiveHeaders.Contains(h.Key))
            .ToDictionary(h => h.Key, h => h.Value.ToString());

        var result = new Dictionary<string, object?>
        {
            ["headers"] = safeHeaders,
            ["route"] = request.RouteValues,
            ["method"] = request.Method,
            ["model"] = model
        };

        if (request.HasFormContentType)
        {
            result["form"] = request.Form.ToDictionary(f => f.Key, f => f.Value.ToString());
        }
        else if (request.Body.CanSeek)
        {
            request.Body.Position = 0;
            var buffer = new byte[Math.Min(MaxWebhookBodyBytes, (int)Math.Min(MaxWebhookBodyBytes, request.Body.Length))];
            var read = await request.Body.ReadAsync(buffer.AsMemory(0, buffer.Length));
            var bodyString = Encoding.UTF8.GetString(buffer, 0, read);
            try
            {
                result["body"] = string.IsNullOrWhiteSpace(bodyString) ? null : JsonConvert.DeserializeObject(bodyString);
            }
            catch
            {
                result["body"] = bodyString;
            }
        }

        return result;
    }
}
