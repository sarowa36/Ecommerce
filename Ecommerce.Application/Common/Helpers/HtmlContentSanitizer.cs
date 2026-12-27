using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace Ecommerce.Application.Common.Helpers;

public static partial class HtmlContentSanitizer
{
    private static readonly HashSet<string> AllowedTags = new(StringComparer.OrdinalIgnoreCase)
    {
        "p", "br", "hr",
        "strong", "b", "em", "i", "u", "s", "sub", "sup",
        "blockquote", "code", "pre",
        "ul", "ol", "li",
        "h2", "h3", "h4", "h5", "h6",
        "table", "thead", "tbody", "tr", "th", "td",
        "figure", "a"
    };

    private static readonly HashSet<string> VoidTags = new(StringComparer.OrdinalIgnoreCase)
    {
        "br", "hr"
    };

    // Strip entire blocks whose inner text must never be rendered as prose.
    [GeneratedRegex(@"<(script|style|iframe|object|embed|svg|math|noscript|template)\b[^>]*>[\s\S]*?</\1\s*>", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex DangerousBlockRegex();

    [GeneratedRegex(@"<!--[\s\S]*?-->", RegexOptions.CultureInvariant)]
    private static partial Regex HtmlCommentRegex();

    [GeneratedRegex(@"\bhref\s*=\s*(?:""([^""]*)""|'([^']*)'|([^\s>""']+))", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex HrefAttributeRegex();

    [GeneratedRegex(@"\b(colspan|rowspan)\s*=\s*(?:""(\d{1,2})""|'(\d{1,2})'|(\d{1,2}))", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex SpanAttributeRegex();

    public static string Sanitize(string? rawHtml)
    {
        if (string.IsNullOrWhiteSpace(rawHtml))
            return string.Empty;

        var cleaned = HtmlCommentRegex().Replace(rawHtml, string.Empty);
        cleaned = DangerousBlockRegex().Replace(cleaned, string.Empty);

        var sb = new StringBuilder(cleaned.Length);
        var idx = 0;

        while (idx < cleaned.Length)
        {
            var tagStart = cleaned.IndexOf('<', idx);
            if (tagStart < 0)
            {
                AppendSafeText(sb, cleaned.AsSpan(idx));
                break;
            }

            if (tagStart > idx)
                AppendSafeText(sb, cleaned.AsSpan(idx, tagStart - idx));

            var tagEnd = cleaned.IndexOf('>', tagStart + 1);
            if (tagEnd < 0)
            {
                AppendSafeText(sb, cleaned.AsSpan(tagStart));
                break;
            }

            var tagContent = cleaned.Substring(tagStart + 1, tagEnd - tagStart - 1).Trim();
            EmitAllowedTagIfSafe(sb, tagContent);
            idx = tagEnd + 1;
        }

        return sb.ToString();
    }

    private static void AppendSafeText(StringBuilder sb, ReadOnlySpan<char> rawSegment)
    {
        if (rawSegment.IsEmpty)
            return;

        var decoded = WebUtility.HtmlDecode(rawSegment.ToString());
        sb.Append(WebUtility.HtmlEncode(decoded));
    }

    private static void EmitAllowedTagIfSafe(StringBuilder sb, string tagContent)
    {
        if (string.IsNullOrWhiteSpace(tagContent) || tagContent[0] is '!' or '?')
            return;

        var isClosing = tagContent[0] == '/';
        var body = isClosing ? tagContent[1..].Trim() : tagContent.TrimEnd('/').Trim();
        if (string.IsNullOrEmpty(body))
            return;

        var spaceIdx = body.IndexOfAny(new[] { ' ', '\t', '\r', '\n' });
        var rawName = spaceIdx >= 0 ? body[..spaceIdx] : body;
        var attrPart = spaceIdx >= 0 ? body[spaceIdx..] : string.Empty;

        // Normalize h1 down to h2 for product descriptions and validate against strict allowlist.
        var normalizedName = string.Equals(rawName, "h1", StringComparison.OrdinalIgnoreCase)
            ? "h2"
            : rawName.ToLowerInvariant();

        if (!AllowedTags.Contains(normalizedName))
            return;

        if (isClosing)
        {
            if (!VoidTags.Contains(normalizedName))
                sb.Append("</").Append(normalizedName).Append('>');
            return;
        }

        if (VoidTags.Contains(normalizedName))
        {
            sb.Append('<').Append(normalizedName).Append(" />");
            return;
        }

        if (normalizedName == "a")
        {
            var safeHref = ExtractSafeHttpHref(attrPart);
            if (safeHref != null)
            {
                sb.Append("<a href=\"")
                    .Append(WebUtility.HtmlEncode(safeHref))
                    .Append("\" target=\"_blank\" rel=\"noopener noreferrer\">");
            }
            else
            {
                sb.Append("<a>");
            }
            return;
        }

        if (normalizedName is "td" or "th" && !string.IsNullOrWhiteSpace(attrPart))
        {
            sb.Append('<').Append(normalizedName);
            foreach (Match m in SpanAttributeRegex().Matches(attrPart))
            {
                var attrName = m.Groups[1].Value.ToLowerInvariant();
                var numRaw = !string.IsNullOrEmpty(m.Groups[2].Value)
                    ? m.Groups[2].Value
                    : !string.IsNullOrEmpty(m.Groups[3].Value)
                        ? m.Groups[3].Value
                        : m.Groups[4].Value;
                if (int.TryParse(numRaw, out var spanVal) && spanVal is >= 1 and <= 20)
                    sb.Append(' ').Append(attrName).Append("=\"").Append(spanVal).Append('"');
            }
            sb.Append('>');
            return;
        }

        sb.Append('<').Append(normalizedName).Append('>');
    }

    private static string? ExtractSafeHttpHref(string attrPart)
    {
        if (string.IsNullOrWhiteSpace(attrPart))
            return null;

        var match = HrefAttributeRegex().Match(attrPart);
        if (!match.Success)
            return null;

        var rawUrl = !string.IsNullOrEmpty(match.Groups[1].Value)
            ? match.Groups[1].Value
            : !string.IsNullOrEmpty(match.Groups[2].Value)
                ? match.Groups[2].Value
                : match.Groups[3].Value;

        var decodedUrl = WebUtility.HtmlDecode(rawUrl).Trim();
        if (Uri.TryCreate(decodedUrl, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp))
        {
            return uri.AbsoluteUri;
        }

        return null;
    }
}
