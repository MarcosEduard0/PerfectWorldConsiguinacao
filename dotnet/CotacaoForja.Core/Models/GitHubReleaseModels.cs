namespace CotacaoForja.Core.Models;

public sealed record GitHubReleaseInfo(
    Version Version,
    string TagName,
    string DisplayVersion,
    string ReleaseUrl,
    string Notes,
    string? DownloadUrl = null,
    long Size = 0,
    string? ExpectedSha256 = null,
    string? ChecksumUrl = null)
{
    public bool HasInstallableAsset =>
        !string.IsNullOrWhiteSpace(DownloadUrl)
        && (!string.IsNullOrWhiteSpace(ExpectedSha256) || !string.IsNullOrWhiteSpace(ChecksumUrl));
}

public sealed record AppUpdateCheckResult(
    bool UpdateAvailable,
    Version CurrentVersion,
    GitHubReleaseInfo? Release)
{
    public static AppUpdateCheckResult None(Version currentVersion) =>
        new(false, currentVersion, null);
}
