using System.Reflection;

namespace CotacaoForja.Core.Services;

public static class AppVersion
{
    public static Version Normalize(Version version) =>
        new(version.Major, version.Minor, Math.Max(0, version.Build), Math.Max(0, version.Revision));

    public static string Format(Version version)
    {
        var normalized = Normalize(version);
        return normalized.Revision > 0
            ? $"{normalized.Major}.{normalized.Minor}.{normalized.Build}.{normalized.Revision}"
            : $"{normalized.Major}.{normalized.Minor}.{normalized.Build}";
    }

    public static string FormatDisplay(Version version) => "v" + Format(version);

    public static Version? Parse(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return null;

        var text = raw.Trim();
        if (text.StartsWith('v') || text.StartsWith('V'))
            text = text[1..];

        var plus = text.IndexOf('+');
        if (plus >= 0)
            text = text[..plus];

        if (text.Contains('-'))
            return null;

        return Version.TryParse(text, out var parsed) && parsed.Major >= 0 && parsed.Minor >= 0
            ? Normalize(parsed)
            : null;
    }

    public static Version FromAssembly(Assembly assembly)
    {
        var informational = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        return Parse(informational)
            ?? Normalize(assembly.GetName().Version ?? new Version(1, 0, 0, 0));
    }

    public static bool IsNewer(Version remote, Version current) =>
        Normalize(remote) > Normalize(current);
}
