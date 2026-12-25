namespace CotacaoForja.Core.Models;

public sealed record GitHubReleaseInfo(
    Version Version,
    string TagName,
    string DisplayVersion,
    string ReleaseUrl,
    string Notes);

public sealed record AppUpdateCheckResult(
    bool UpdateAvailable,
    Version CurrentVersion,
    GitHubReleaseInfo? Release)
{
    public static AppUpdateCheckResult None(Version currentVersion) =>
        new(false, currentVersion, null);
}
