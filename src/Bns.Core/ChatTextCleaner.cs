using System.Net;
using System.Text.RegularExpressions;

namespace Bns.Core;

public static partial class ChatTextCleaner
{
    [GeneratedRegex(@"<br\s*/?>", RegexOptions.IgnoreCase)]
    private static partial Regex BreakTagRegex();

    [GeneratedRegex(@"</?[a-zA-Z][a-zA-Z0-9:_-]*(?:\s+[^<>]*)?/?>")]
    private static partial Regex MarkupTagRegex();

    [GeneratedRegex(@"\s{2,}")]
    private static partial Regex MultiSpaceRegex();

    public static string Clean(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;
        if (!text.Contains('<') && !text.Contains('&')) return text.Trim();

        string s = BreakTagRegex().Replace(text, " ");
        s = MarkupTagRegex().Replace(s, "");
        if (s.Contains('&')) s = WebUtility.HtmlDecode(s);
        s = MultiSpaceRegex().Replace(s, " ");
        return s.Trim();
    }
}
