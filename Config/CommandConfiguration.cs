namespace Game_Manager_GoldKingZ;

public static partial class Extension
{
    public static bool HasValidPermissionData(this string? groups)
    {
        if (string.IsNullOrWhiteSpace(groups)) return false;

        var segments = groups.Split('|', StringSplitOptions.RemoveEmptyEntries);
        foreach (var seg in segments)
        {
            var trimmed = seg.Trim();
            if (string.IsNullOrEmpty(trimmed))
                continue;

            int colonIndex = trimmed.IndexOf(':');
            if (colonIndex == -1 || colonIndex == 0)
                continue;

            string values = trimmed.Substring(colonIndex + 1).Trim();
            if (!string.IsNullOrEmpty(values))
                return true;
        }

        return false;
    }

    public static string[]? ConvertCommands(this string input, bool EventPlayerChat = false)
    {
        var parts = input.Split('|', StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Split(':', 2))
            .ToDictionary(
                p => p[0].Trim(),
                p => p.Length > 1
                    ? p[1].Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(c => c.Trim())
                        .Where(c => !string.IsNullOrEmpty(c))
                    : Enumerable.Empty<string>()
            );

        if (!parts.Values.Any(v => v.Any())) return null;

        if (!EventPlayerChat)
        {
            return parts.FirstOrDefault().Value?.Select(c =>
            {
                if (c.StartsWith("!"))
                {
                    var cmd = c.TrimStart('!');
                    return cmd.StartsWith("css_") ? cmd : "css_" + cmd;
                }
                return c;
            }).Distinct().ToArray();
        }

        var first = parts.FirstOrDefault().Value?
            .Select(c =>
            {
                var cmd = c.TrimStart('!');
                if (cmd.StartsWith("css_"))
                    cmd = cmd.Substring(4);
                return "!" + cmd;
            }) ?? Enumerable.Empty<string>();

        var rest = parts.Skip(1).SelectMany(p => p.Value);
        var result = first.Concat(rest).Distinct().ToArray();

        return result.Length == 0 ? null : result;
    }
}

internal sealed class ChatCommandAliases
{
    internal ChatCommandAliases(Config.Config config)
    {
        Reload = Parse(config.Reload_GameManager.Reload_GameManager_CommandsInGame);
        AimPunch = ParseWhenEnabled(config.Disable_AimPunch.DisableAimPunch, config.Disable_AimPunch.DisableAimPunch_CommandsInGame);
        MuteSounds1 = ParseWhenEnabled(config.Custom_MuteSounds_1.Custom_MuteSounds1, config.Custom_MuteSounds_1.Custom_MuteSounds1_CommandsInGame);
        MuteSounds2 = ParseWhenEnabled(config.Custom_MuteSounds_2.Custom_MuteSounds2, config.Custom_MuteSounds_2.Custom_MuteSounds2_CommandsInGame);
        MuteSounds3 = ParseWhenEnabled(config.Custom_MuteSounds_3.Custom_MuteSounds3, config.Custom_MuteSounds_3.Custom_MuteSounds3_CommandsInGame);
        HasAntiFloodExceptions = config.AntiFlood_Ignore_Flags.HasValidPermissionData();
    }

    internal HashSet<string> Reload { get; }
    internal HashSet<string>? AimPunch { get; }
    internal HashSet<string>? MuteSounds1 { get; }
    internal HashSet<string>? MuteSounds2 { get; }
    internal HashSet<string>? MuteSounds3 { get; }
    internal bool HasAntiFloodExceptions { get; }

    private static HashSet<string>? ParseWhenEnabled(int mode, string commands) =>
        mode > 1 ? Parse(commands) : null;

    private static HashSet<string> Parse(string commands) =>
        new(commands.ConvertCommands(true) ?? Array.Empty<string>(), StringComparer.OrdinalIgnoreCase);
}
