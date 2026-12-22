using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Game_Manager_GoldKingZ;

internal static class DomainFilter
{
    private const string Label = @"[\p{L}\p{M}\p{Nd}-]+";
    private static readonly Regex Url = new(
        $@"(?<![\p{{L}}\p{{M}}\p{{Nd}}.-])(?:https?://)?(?<host>(?>{Label}(?:\.{Label})+))(?<path>/[^\s<>""]*)?",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
    private static readonly IdnMapping Idn = new() { UseStd3AsciiRules = true };
    private static readonly Lazy<HashSet<string>> RootZones = new(LoadRootZones);

    internal static bool ContainsBlockedUrl(string text, int mode, IReadOnlyList<string> whitelist) =>
        FindBlockedUrls(text, mode, whitelist).Any();

    internal static string RemoveBlockedUrls(string text, int mode, IReadOnlyList<string> whitelist)
    {
        StringBuilder? result = null;
        int offset = 0;
        foreach (Match match in FindBlockedUrls(text, mode, whitelist))
        {
            result ??= new StringBuilder(text.Length);
            result.Append(text, offset, match.Index - offset);
            offset = match.Index + match.Length;
        }

        return result?.Append(text, offset, text.Length - offset).ToString() ?? text;
    }

    private static IEnumerable<Match> FindBlockedUrls(string text, int mode, IReadOnlyList<string> whitelist)
    {
        if (mode is not (2 or 3)) yield break;

        foreach (Match match in Url.Matches(text))
        {
            string? host = ToAsciiHost(match.Groups["host"].Value);
            if (host is null || !RootZones.Value.Contains(host[(host.LastIndexOf('.') + 1)..]))
                continue;

            if (!IsWhitelisted(host, match.Groups["path"].Value, whitelist))
                yield return match;
        }
    }

    private static bool IsWhitelisted(string host, string path, IReadOnlyList<string> whitelist)
    {
        host = StripWww(host);
        path = path.TrimEnd('/');
        foreach (string entry in whitelist)
        {
            string url = entry.Replace(" ", "").Trim();
            if (url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) url = url[8..];
            else if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)) url = url[7..];

            int slash = url.IndexOf('/');
            string allowedHost = slash < 0 ? url : url[..slash];
            string? asciiHost = ToAsciiHost(allowedHost);
            if (asciiHost is null || !host.Equals(StripWww(asciiHost), StringComparison.OrdinalIgnoreCase))
                continue;

            if (slash < 0 || slash == url.Length - 1 ||
                path.Equals(url[slash..].TrimEnd('/'), StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    private static string StripWww(string host) =>
        host.StartsWith("www.", StringComparison.OrdinalIgnoreCase) ? host[4..] : host;

    private static string? ToAsciiHost(string host)
    {
        try { return Idn.GetAscii(host); }
        catch (ArgumentException) { return null; }
    }

    private static HashSet<string> LoadRootZones()
    {
        // IANA snapshot. Replace the file with the latest list from
        // https://data.iana.org/TLD/tlds-alpha-by-domain.txt and rerun the tests.
        using var stream = typeof(DomainFilter).Assembly.GetManifestResourceStream("IanaRootZones.txt")
            ?? throw new InvalidOperationException("The embedded IANA root zone list is missing.");
        using var reader = new StreamReader(stream);
        var zones = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        while (reader.ReadLine() is { } line)
        {
            if (line.Length > 0 && line[0] != '#')
                zones.Add(line);
        }

        return zones;
    }
}
