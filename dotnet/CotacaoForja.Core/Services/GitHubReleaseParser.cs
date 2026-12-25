using System.Text.Json;
using CotacaoForja.Core.Models;

namespace CotacaoForja.Core.Services;

public static class GitHubReleaseParser
{
    public const string Owner = "MarcosEduard0";
    public const string Repo = "PerfectWorldConsiguinacao";
    public const string LatestReleaseApiUrl = $"https://api.github.com/repos/{Owner}/{Repo}/releases/latest";
    public const string LatestReleasePageUrl = $"https://github.com/{Owner}/{Repo}/releases/latest";

    public static AppUpdateCheckResult ParseLatestRelease(string json, Version currentVersion)
    {
        var current = AppVersion.Normalize(currentVersion);
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;

        if (IsTrue(root, "draft") || IsTrue(root, "prerelease"))
            return AppUpdateCheckResult.None(current);

        var tag = root.TryGetProperty("tag_name", out var tagProperty)
            ? tagProperty.GetString() ?? string.Empty
            : string.Empty;
        var remote = AppVersion.Parse(tag);
        if (remote is null || !AppVersion.IsNewer(remote, current))
            return AppUpdateCheckResult.None(current);

        var releaseUrl = root.TryGetProperty("html_url", out var htmlProperty)
            ? htmlProperty.GetString()
            : null;
        if (!IsAllowedReleaseUrl(releaseUrl))
            releaseUrl = LatestReleasePageUrl;

        var notes = root.TryGetProperty("body", out var bodyProperty)
            ? bodyProperty.GetString()?.Trim() ?? string.Empty
            : string.Empty;

        var display = AppVersion.FormatDisplay(remote);
        return new AppUpdateCheckResult(
            true,
            current,
            new GitHubReleaseInfo(remote, tag, display, releaseUrl!, notes));
    }

    public static bool IsAllowedReleaseUrl(string? url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            return false;
        if (!uri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
            return false;

        return uri.Host.Equals("github.com", StringComparison.OrdinalIgnoreCase)
            || uri.Host.EndsWith(".githubusercontent.com", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsTrue(JsonElement root, string name) =>
        root.TryGetProperty(name, out var property) &&
        property.ValueKind == JsonValueKind.True;
}
