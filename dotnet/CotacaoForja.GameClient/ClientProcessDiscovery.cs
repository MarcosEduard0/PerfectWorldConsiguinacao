using System.Diagnostics;

namespace CotacaoForja.GameClient;

internal static class ClientProcessDiscovery
{
    public static bool IsPwClientProcessName(string? processName) =>
        !string.IsNullOrWhiteSpace(processName) &&
        processName.Contains("elementclient", StringComparison.OrdinalIgnoreCase);

    public static Process[] GetCandidateProcesses()
    {
        var matches = new List<Process>();
        foreach (var process in Process.GetProcesses())
        {
            try
            {
                if (IsPwClientProcessName(process.ProcessName))
                    matches.Add(process);
                else
                    process.Dispose();
            }
            catch
            {
                process.Dispose();
            }
        }

        return matches.ToArray();
    }
}
