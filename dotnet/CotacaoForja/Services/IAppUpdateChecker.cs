using CotacaoForja.Core.Models;

namespace CotacaoForja.Services;

public interface IAppUpdateChecker
{
    Version CurrentVersion { get; }

    string CurrentVersionText { get; }

    Task<AppUpdateCheckResult> CheckAsync(CancellationToken cancellationToken);
}
