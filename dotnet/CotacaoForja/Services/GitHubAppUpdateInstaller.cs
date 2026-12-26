using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using CotacaoForja.Core.Models;
using CotacaoForja.Core.Services;

namespace CotacaoForja.Services;

public sealed class GitHubAppUpdateInstaller
{
    private static readonly HttpClient DownloadClient = CreateDownloadClient();

    public bool CanSelfUpdate(string? processPath = null) =>
        AppSelfUpdate.CanSelfUpdate(processPath ?? Environment.ProcessPath);

    public async Task DownloadAndVerifyAsync(
        GitHubReleaseInfo release,
        string stagedPath,
        IProgress<(long BytesRead, long? TotalBytes)>? progress,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(release.DownloadUrl) || !GitHubReleaseParser.IsAllowedReleaseUrl(release.DownloadUrl))
            throw new InvalidOperationException("URL de download não confiável.");

        var expectedHash = await ResolveExpectedSha256Async(release, cancellationToken).ConfigureAwait(false);
        var directory = Path.GetDirectoryName(stagedPath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        AppSelfUpdate.TryDelete(stagedPath);

        try
        {
            using var response = await DownloadClient
                .GetAsync(release.DownloadUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
                .ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException($"Falha ao baixar atualização (HTTP {(int)response.StatusCode}).");

            long? total = response.Content.Headers.ContentLength ?? (release.Size > 0 ? release.Size : null);
            await using var input = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
            await using var output = new FileStream(stagedPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, true);
            using var hasher = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            var buffer = new byte[81920];
            long readTotal = 0;
            int read;
            while ((read = await input.ReadAsync(buffer, cancellationToken).ConfigureAwait(false)) > 0)
            {
                await output.WriteAsync(buffer.AsMemory(0, read), cancellationToken).ConfigureAwait(false);
                hasher.AppendData(buffer, 0, read);
                readTotal += read;
                progress?.Report((readTotal, total));
            }

            await output.FlushAsync(cancellationToken).ConfigureAwait(false);
            var actualHash = Convert.ToHexString(hasher.GetHashAndReset()).ToLowerInvariant();
            if (!actualHash.Equals(expectedHash, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Falha na verificação de integridade (SHA-256 divergente). A atualização foi descartada.");
        }
        catch
        {
            AppSelfUpdate.TryDelete(stagedPath);
            throw;
        }
    }

    public void ApplyAndRestart(string currentExePath, string stagedExePath)
    {
        if (!AppSelfUpdate.CanSelfUpdate(currentExePath))
            throw new InvalidOperationException("Atualização automática disponível apenas no executável único (Release).");
        if (!File.Exists(stagedExePath))
            throw new InvalidOperationException("Arquivo de atualização não encontrado.");

        var scriptPath = Path.Combine(Path.GetTempPath(), $"cotacao-forja-update-{Guid.NewGuid():N}.ps1");
        File.WriteAllText(
            scriptPath,
            AppSelfUpdate.BuildApplyScript(Environment.ProcessId, currentExePath, stagedExePath),
            AppSelfUpdate.ScriptEncoding);

        var startInfo = new ProcessStartInfo
        {
            FileName = "powershell.exe",
            Arguments = $"-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File \"{scriptPath}\"",
            UseShellExecute = false,
            CreateNoWindow = true,
            WorkingDirectory = Path.GetTempPath()
        };
        if (Process.Start(startInfo) is null)
        {
            AppSelfUpdate.TryDelete(scriptPath);
            throw new InvalidOperationException("Não foi possível iniciar o atualizador.");
        }
    }

    private static async Task<string> ResolveExpectedSha256Async(GitHubReleaseInfo release, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrEmpty(release.ExpectedSha256))
            return release.ExpectedSha256;
        if (string.IsNullOrEmpty(release.ChecksumUrl) || !GitHubReleaseParser.IsAllowedReleaseUrl(release.ChecksumUrl))
            throw new InvalidOperationException("A release não possui checksum SHA-256 para validação.");

        using var response = await DownloadClient.GetAsync(release.ChecksumUrl, cancellationToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"Falha ao baixar checksum SHA-256 (HTTP {(int)response.StatusCode}).");

        var text = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        return AppSelfUpdate.ParseSha256Asset(text)
            ?? throw new InvalidOperationException("Arquivo de checksum SHA-256 inválido.");
    }

    private static HttpClient CreateDownloadClient()
    {
        var client = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("CotacaoForja-Updater/1.0");
        return client;
    }
}
