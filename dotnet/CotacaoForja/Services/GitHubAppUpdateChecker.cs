using System.Net;
using System.Net.Http;
using System.Reflection;
using CotacaoForja.Core.Models;
using CotacaoForja.Core.Services;

namespace CotacaoForja.Services;

public sealed class GitHubAppUpdateChecker : IAppUpdateChecker
{
    private static readonly HttpClient ApiClient = CreateClient();

    public Version CurrentVersion { get; } = AppVersion.FromAssembly(typeof(GitHubAppUpdateChecker).Assembly);

    public string CurrentVersionText => AppVersion.FormatDisplay(CurrentVersion);

    public async Task<AppUpdateCheckResult> CheckAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var response = await ApiClient
                .GetAsync(GitHubReleaseParser.LatestReleaseApiUrl, cancellationToken)
                .ConfigureAwait(false);

            if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Forbidden
                or HttpStatusCode.TooManyRequests or HttpStatusCode.Unauthorized)
            {
                return AppUpdateCheckResult.None(CurrentVersion);
            }

            if (!response.IsSuccessStatusCode)
                return AppUpdateCheckResult.None(CurrentVersion);

            var json = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            return GitHubReleaseParser.ParseLatestRelease(json, CurrentVersion);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return AppUpdateCheckResult.None(CurrentVersion);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            return AppUpdateCheckResult.None(CurrentVersion);
        }
    }

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(12) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("CotacaoForja-Updater/1.0");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        client.DefaultRequestHeaders.TryAddWithoutValidation("X-GitHub-Api-Version", "2022-11-28");
        return client;
    }
}
