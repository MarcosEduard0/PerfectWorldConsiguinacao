using System.Security.Cryptography;
using System.Text;

namespace CotacaoForja.Core.Services;

public static class AppSelfUpdate
{
    public const string AssetName = "CotacaoForja.exe";
    public const string ChecksumAssetName = "CotacaoForja.exe.sha256";

    public static bool CanSelfUpdate(string? processPath)
    {
        if (string.IsNullOrWhiteSpace(processPath) || !File.Exists(processPath))
            return false;
        if (!Path.GetFileName(processPath).Equals(AssetName, StringComparison.OrdinalIgnoreCase))
            return false;

        var directory = Path.GetDirectoryName(processPath);
        if (string.IsNullOrEmpty(directory))
            return false;

        // Debug/framework-dependent builds keep CotacaoForja.dll beside the apphost.
        return !File.Exists(Path.Combine(directory, "CotacaoForja.dll"));
    }

    public static string? ParseDigest(string? digest)
    {
        if (string.IsNullOrWhiteSpace(digest))
            return null;

        var text = digest.Trim();
        if (!text.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase))
            return null;

        var hex = text["sha256:".Length..].Trim();
        return IsHexSha256(hex) ? hex.ToLowerInvariant() : null;
    }

    public static string? ParseSha256Asset(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return null;

        foreach (var rawLine in content.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries))
        {
            var line = rawLine.Trim();
            if (line.Length == 0 || line.StartsWith('#'))
                continue;

            var parts = line.Split([' ', '\t'], StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0 || !IsHexSha256(parts[0]))
                continue;
            if (parts.Length == 1)
                return parts[0].ToLowerInvariant();

            var target = parts[^1].TrimStart('*');
            if (Path.GetFileName(target).Equals(AssetName, StringComparison.OrdinalIgnoreCase))
                return parts[0].ToLowerInvariant();
        }

        return null;
    }

    public static bool IsHexSha256(string value)
    {
        if (value.Length != 64)
            return false;

        foreach (var c in value)
        {
            var hex = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');
            if (!hex)
                return false;
        }

        return true;
    }

    public static bool VerifyFileSha256(string filePath, string expectedSha256)
    {
        using var stream = File.OpenRead(filePath);
        var actual = Convert.ToHexString(SHA256.HashData(stream));
        return actual.Equals(expectedSha256, StringComparison.OrdinalIgnoreCase);
    }

    public static string EscapePowerShellSingleQuoted(string value) => value.Replace("'", "''");

    public static string BuildApplyScript(int pid, string currentExePath, string stagedExePath)
    {
        var current = EscapePowerShellSingleQuoted(currentExePath);
        var staged = EscapePowerShellSingleQuoted(stagedExePath);
        var backup = EscapePowerShellSingleQuoted(currentExePath + ".bak");
        return $$"""
            $ErrorActionPreference = 'Stop'
            $targetPid = {{pid}}
            $current = '{{current}}'
            $staged = '{{staged}}'
            $backup = '{{backup}}'
            $workDir = Split-Path -Parent $current
            try {
                for ($i = 0; $i -lt 120; $i++) {
                    if (-not (Get-Process -Id $targetPid -ErrorAction SilentlyContinue)) { break }
                    Start-Sleep -Milliseconds 250
                }
                if (Get-Process -Id $targetPid -ErrorAction SilentlyContinue) {
                    throw 'O processo anterior não encerrou a tempo.'
                }
                if (-not (Test-Path -LiteralPath $staged)) {
                    throw 'Arquivo de atualização não encontrado.'
                }
                $replaced = $false
                for ($i = 0; $i -lt 20; $i++) {
                    try {
                        if (Test-Path -LiteralPath $backup) { Remove-Item -LiteralPath $backup -Force }
                        if (Test-Path -LiteralPath $current) { Move-Item -LiteralPath $current -Destination $backup -Force }
                        Move-Item -LiteralPath $staged -Destination $current -Force
                        $replaced = $true
                        break
                    } catch {
                        if ((Test-Path -LiteralPath $backup) -and -not (Test-Path -LiteralPath $current)) {
                            Move-Item -LiteralPath $backup -Destination $current -Force -ErrorAction SilentlyContinue
                        }
                        Start-Sleep -Milliseconds 300
                    }
                }
                if (-not $replaced) {
                    throw 'Não foi possível substituir o executável.'
                }
                Remove-Item -LiteralPath $backup -Force -ErrorAction SilentlyContinue
                Start-Process -FilePath $current -WorkingDirectory $workDir | Out-Null
            } finally {
                Remove-Item -LiteralPath $PSCommandPath -Force -ErrorAction SilentlyContinue
            }
            """;
    }

    public static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path))
                File.Delete(path);
        }
        catch
        {
            // Best effort cleanup for staged/temp files.
        }
    }

    public static Encoding ScriptEncoding { get; } = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
}
