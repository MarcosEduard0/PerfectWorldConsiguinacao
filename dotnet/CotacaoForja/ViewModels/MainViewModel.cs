using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using System.ComponentModel;
using System.Windows.Data;
using System.Diagnostics;
using CotacaoForja.Core.Catalog;
using CotacaoForja.Core.Models;
using CotacaoForja.Core.Services;
using CotacaoForja.Core.State;
using CotacaoForja.Services;

namespace CotacaoForja.ViewModels;

public sealed class EquipmentCardViewModel : ViewModelBase
{
    private bool _isSelected;
    private bool _isActive;
    private string _estimateText = "—";
    private bool _isIncomplete;
    private string? _tooltipText;
    private readonly Action<string, bool> _onSelectionChanged;

    public string Id { get; }
    public string Name { get; }
    private ImageSource? _iconImage;
    public ImageSource? IconImage { get => _iconImage; private set => SetProperty(ref _iconImage, value); }
    public int IconItemId { get; private set; }
    public void SetIcon(int itemId, ImageSource? image)
    {
        IconItemId = itemId; OnPropertyChanged(nameof(IconItemId)); IconImage = image;
    }

    /// <summary>Checkbox: inclui ou exclui o equipamento do cálculo final (Total Estimado).</summary>
    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (SetProperty(ref _isSelected, value))
                _onSelectionChanged(Id, value);
        }
    }

    /// <summary>Aba ativa: indica qual equipamento está sendo exibido na tabela principal.</summary>
    public bool IsActive
    {
        get => _isActive;
        set => SetProperty(ref _isActive, value);
    }

    public string EstimateText
    {
        get => _estimateText;
        private set => SetProperty(ref _estimateText, value);
    }

    public bool IsIncomplete
    {
        get => _isIncomplete;
        private set => SetProperty(ref _isIncomplete, value);
    }

    public string? TooltipText
    {
        get => _tooltipText;
        private set => SetProperty(ref _tooltipText, value);
    }

    public EquipmentCardViewModel(
        EquipmentDefinition definition,
        ImageSource? iconImage,
        Action<string, bool> onSelectionChanged)
    {
        Id = definition.Id;
        Name = definition.Name;
        _iconImage = iconImage;
        _onSelectionChanged = onSelectionChanged;
    }

    public void SetSelectionSilent(bool selected)
    {
        SetProperty(ref _isSelected, selected, nameof(IsSelected));
    }

    public void ApplyQuote(EquipmentQuote? quote, CultureInfo culture)
    {
        if (quote is null)
        {
            EstimateText = "—";
            IsIncomplete = false;
            TooltipText = null;
            return;
        }

        if (quote.Status == QuoteStatus.NoMissingMaterials)
        {
            EstimateText = "0";
            IsIncomplete = false;
            TooltipText = "Todos os materiais já estão disponíveis.";
            return;
        }

        var formatted = quote.TotalCostCoins.ToString("N0", culture);
        if (quote.Status == QuoteStatus.Incomplete)
        {
            EstimateText = $"{formatted} *";
            IsIncomplete = true;
            TooltipText = "Cotação incompleta:\n" + string.Join("\n", quote.Warnings);
        }
        else
        {
            EstimateText = formatted;
            IsIncomplete = false;
            TooltipText = quote.CraftingFeeCoins > 0
                ? $"Materiais: {quote.MaterialCostCoins.ToString("N0", culture)} | Taxa: {quote.CraftingFeeCoins.ToString("N0", culture)}"
                : $"Materiais: {quote.MaterialCostCoins.ToString("N0", culture)}";
        }
        var conversions = quote.Allocations
            .Where(a => a.Purchases?.Any(p => p.UnitsPerMaterial > 1) == true)
            .SelectMany(a => a.Purchases!.Select(p =>
                $"{a.MaterialName}: {p.SourceUnitsPurchased} × {p.ItemName} → {p.MaterialUnitsProduced} unid.; {p.CostCoins.ToString("N0", culture)} moedas"));
        var conversionText = string.Join("\n", conversions);
        if (conversionText.Length > 0) TooltipText += "\n" + conversionText;
    }
}

public sealed class CategoryTabViewModel : ViewModelBase
{
    private bool _isActive;

    public string Id { get; }
    public string Name { get; }

    public bool IsActive
    {
        get => _isActive;
        set => SetProperty(ref _isActive, value);
    }

    public CategoryTabViewModel(CategoryDefinition definition)
    {
        Id = definition.Id;
        Name = definition.Name;
    }
}

public sealed record QuoteModeOption(QuoteMode Mode, string Name);

public sealed class MainViewModel : ViewModelBase, IDisposable
{
    private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");

    private readonly IRecipeCatalog _catalog;
    private readonly IMarketClient _marketClient;
    private readonly IAppUpdateChecker _updateChecker;
    private readonly GitHubAppUpdateInstaller _updateInstaller;
    private readonly QuoteCoordinator _coordinator;
    private readonly WorkspaceState _state = new();
    private readonly DispatcherTimer _statusTimer;
    private CancellationTokenSource? _activeQueryCts;
    private CancellationTokenSource? _updateCheckCts;
    private CancellationTokenSource? _updateInstallCts;
    private GitHubReleaseInfo? _availableRelease;
    private bool _checkingStatus;
    private bool _refreshingClients;
    private bool _checkingUpdates;
    private bool _installingUpdate;
    private bool _autoUpdateAttempted;
    private bool _disposed;

    private ClientProcessOption? _selectedClient;
    private bool _isSearchWindowOpen;
    private string _statusText = "Pesquisa de itens fechada";
    private string _totalText = "—";
    private bool _isTotalIncomplete;
    private string? _totalTooltip;
    private bool _isBusy;
    private double _progressValue;
    private string _progressMessage = string.Empty;
    private bool _hasUnconfirmedData;
    private string _dataNoticeText = string.Empty;

    public ObservableCollection<ClientProcessOption> Clients { get; } = new();
    public ObservableCollection<EquipmentCardViewModel> Equipments { get; } = new();
    public ObservableCollection<CategoryTabViewModel> Categories { get; } = new();
    public ObservableCollection<ConsolidatedMaterialViewModel> MaterialRows { get; } = new();
    public IReadOnlyList<QuoteModeOption> QuoteModes { get; } = new[]
    {
        new QuoteModeOption(QuoteMode.LowestPrice, "Cotação mais baixa"),
        new QuoteModeOption(QuoteMode.TotalSelling, "Total vendendo")
    };
    private QuoteModeOption _selectedQuoteMode = new(QuoteMode.LowestPrice, "Cotação mais baixa");
    public QuoteModeOption SelectedQuoteMode
    {
        get => _selectedQuoteMode;
        set
        {
            if (value is null || IsBusy || !SetProperty(ref _selectedQuoteMode, value)) return;
            foreach (var category in _catalog.Categories) _state.GetCategoryState(category.Id).LastQuote = null;
            ApplyCategoryQuote(null);
        }
    }
    public string QuoteModeHelp => $"Cotação mais baixa: após filtrar todas as compras pela mediana/MAD dos logaritmos (corte {LowestPricePolicy.OutlierCutoff.ToString(PtBr)}), iguala o maior preço válido em Comprando por item de origem, para competir com quem paga mais. Sem compras válidas, usa o menor em Vendendo. Entre item pronto e conversões, escolhe o menor custo efetivo. " +
        "Multiplica toda a falta por esse preço, sem limitar pelo estoque anunciado.\n\n" +
        "MAD zero usa tolerância numérica na escala logarítmica. Não há piso monetário. Com apenas 1–2 anúncios ou maioria de preços artificiais, o filtro não distingue valores irreais com segurança.\n\n" +
        "Total vendendo: usa somente Vendendo, dos menores preços aos maiores, respeitando o estoque de cada anúncio. " +
        "Sem quantidade confirmada ou estoque suficiente, a cotação fica incompleta.\n\n" +
        "Ambos consideram as conversões cadastradas (10 fragmentos por Roda) e se aplicam às peças e ao Resumo do Set.";

    public ClientProcessOption? SelectedClient
    {
        get => _selectedClient;
        set
        {
            if (ReferenceEquals(_selectedClient, value) || _selectedClient == value)
                return;

            _selectedClient = value;
            OnPropertyChanged();
            _marketClient.SelectClient(value?.ProcessId, value?.CreationFileTime);
            _ = RefreshSearchWindowStatusAsync();
        }
    }
    public ICollectionView VisibleMaterialRows { get; }
    private bool _hideUnused = true;
    private bool _isSummaryActive;
    private string _activeViewTitle = string.Empty;
    public bool HideUnused
    {
        get => _hideUnused;
        set { if (SetProperty(ref _hideUnused, value)) VisibleMaterialRows.Refresh(); }
    }
    public bool IsSummaryActive
    {
        get => _isSummaryActive;
        private set => SetProperty(ref _isSummaryActive, value);
    }
    public string ActiveViewTitle
    {
        get => _activeViewTitle;
        private set => SetProperty(ref _activeViewTitle, value);
    }
    public string SelectionSummary
    {
        get
        {
            var selected = Equipments.Where(e => e.IsSelected).Select(e => e.Name).ToArray();
            return selected.Length == 0 ? "Nenhum equipamento incluído no cálculo" :
                $"No cálculo: {selected.Length} {(selected.Length == 1 ? "item" : "itens")} ({string.Join(", ", selected)})";
        }
    }
    public double InventoryProgress
    {
        get
        {
            if (string.IsNullOrEmpty(_state.ActiveCategoryId)) return 0;
            var category = _catalog.GetCategory(_state.ActiveCategoryId);
            var catState = _state.GetCategoryState(category.Id);
            long totalNeeded = 0;
            long totalCovered = 0;
            foreach (var materialId in category.MaterialIds)
            {
                var totals = EquipmentInventory.Summarize(_catalog, category, catState, catState.SelectedEquipmentIds, materialId);
                totalNeeded += totals.Needed;
                totalCovered += totals.Needed - totals.Missing;
            }
            return totalNeeded > 0 ? 100.0 * totalCovered / totalNeeded : 0;
        }
    }
    public string InventoryProgressText => $"Progresso do set marcado: {InventoryProgress:N0}% dos materiais em estoque";

    private bool _isDarkTheme;
    public bool IsDarkTheme
    {
        get => _isDarkTheme;
        set => SetProperty(ref _isDarkTheme, value);
    }

    public string AppVersionText { get; }

    private bool _isUpdateAvailable;
    public bool IsUpdateAvailable
    {
        get => _isUpdateAvailable;
        private set => SetProperty(ref _isUpdateAvailable, value);
    }

    private string _updateBadgeText = string.Empty;
    public string UpdateBadgeText
    {
        get => _updateBadgeText;
        private set => SetProperty(ref _updateBadgeText, value);
    }

    private bool _isUpdateDialogOpen;
    public bool IsUpdateDialogOpen
    {
        get => _isUpdateDialogOpen;
        private set => SetProperty(ref _isUpdateDialogOpen, value);
    }

    private string _updateDialogTitle = "Nova versão disponível";
    public string UpdateDialogTitle
    {
        get => _updateDialogTitle;
        private set => SetProperty(ref _updateDialogTitle, value);
    }

    private string _updateNotesText = string.Empty;
    public string UpdateNotesText
    {
        get => _updateNotesText;
        private set => SetProperty(ref _updateNotesText, value);
    }

    private string _updateActionText = "Atualizar agora";
    public string UpdateActionText
    {
        get => _updateActionText;
        private set => SetProperty(ref _updateActionText, value);
    }

    private string _updateProgressText = string.Empty;
    public string UpdateProgressText
    {
        get => _updateProgressText;
        private set => SetProperty(ref _updateProgressText, value);
    }

    private double _updateProgressValue;
    public double UpdateProgressValue
    {
        get => _updateProgressValue;
        private set => SetProperty(ref _updateProgressValue, value);
    }

    private bool _isUpdating;
    public bool IsUpdating
    {
        get => _isUpdating;
        private set => SetProperty(ref _isUpdating, value);
    }

    public RelayCommand ToggleEquipmentCommand { get; }
    public RelayCommand ActivateEquipmentCommand { get; }
    public RelayCommand ActivateSummaryCommand { get; }
    public RelayCommand ToggleThemeCommand { get; }
    public RelayCommand SelectCategoryCommand { get; }
    public RelayCommand CalculateCommand { get; }
    public RelayCommand OpenUpdateDialogCommand { get; }
    public RelayCommand CloseUpdateDialogCommand { get; }
    public RelayCommand ApplyUpdateCommand { get; }

    public bool IsSearchWindowOpen
    {
        get => _isSearchWindowOpen;
        private set => SetProperty(ref _isSearchWindowOpen, value);
    }

    public string StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    public string TotalText
    {
        get => _totalText;
        private set => SetProperty(ref _totalText, value);
    }

    public bool IsTotalIncomplete
    {
        get => _isTotalIncomplete;
        private set => SetProperty(ref _isTotalIncomplete, value);
    }

    public string? TotalTooltip
    {
        get => _totalTooltip;
        private set => SetProperty(ref _totalTooltip, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
                CalculateCommand.RaiseCanExecuteChanged();
        }
    }

    public double ProgressValue
    {
        get => _progressValue;
        private set => SetProperty(ref _progressValue, value);
    }

    public string ProgressMessage
    {
        get => _progressMessage;
        private set => SetProperty(ref _progressMessage, value);
    }

    public bool HasUnconfirmedData
    {
        get => _hasUnconfirmedData;
        private set => SetProperty(ref _hasUnconfirmedData, value);
    }

    public string DataNoticeText
    {
        get => _dataNoticeText;
        private set => SetProperty(ref _dataNoticeText, value);
    }

    public MainViewModel(
        IRecipeCatalog catalog,
        IMarketClient marketClient,
        IAppUpdateChecker? updateChecker = null,
        GitHubAppUpdateInstaller? updateInstaller = null)
    {
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        _marketClient = marketClient ?? throw new ArgumentNullException(nameof(marketClient));
        _updateChecker = updateChecker ?? new GitHubAppUpdateChecker();
        _updateInstaller = updateInstaller ?? new GitHubAppUpdateInstaller();
        AppVersionText = _updateChecker.CurrentVersionText;
        _coordinator = new QuoteCoordinator(_catalog, _marketClient, new QuoteCalculator());
        VisibleMaterialRows = CollectionViewSource.GetDefaultView(MaterialRows);
        VisibleMaterialRows.Filter = item => !HideUnused || item is ConsolidatedMaterialViewModel { Needed: > 0 };

        ToggleEquipmentCommand = new RelayCommand(param =>
        {
            if (param is EquipmentCardViewModel card)
                card.IsSelected = !card.IsSelected;
        });

        ActivateEquipmentCommand = new RelayCommand(param =>
        {
            if (param is EquipmentCardViewModel card)
                SwitchActiveView(card.Id);
            else if (param is string equipmentId)
                SwitchActiveView(equipmentId);
        });

        ActivateSummaryCommand = new RelayCommand(_ => SwitchActiveView(CategoryState.SummaryViewId));

        ToggleThemeCommand = new RelayCommand(_ => IsDarkTheme = !IsDarkTheme);

        SelectCategoryCommand = new RelayCommand(param =>
        {
            if (param is CategoryTabViewModel tab)
                SwitchCategory(tab.Id);
        });

        CalculateCommand = new RelayCommand(
            _ => _ = CalculateQuoteAsync(),
            _ => !IsBusy);

        OpenUpdateDialogCommand = new RelayCommand(
            _ => OpenUpdateDialog(),
            _ => IsUpdateAvailable && _availableRelease is not null);

        CloseUpdateDialogCommand = new RelayCommand(_ => CloseUpdateDialog());

        ApplyUpdateCommand = new RelayCommand(
            _ => _ = ApplyUpdateAsync(),
            _ => IsUpdateAvailable && _availableRelease is not null && !_installingUpdate);

        foreach (var eq in _catalog.Equipments)
        {
            var icon = Application.Current?.TryFindResource(eq.IconKey) as ImageSource;
            Equipments.Add(new EquipmentCardViewModel(eq, icon, OnEquipmentSelectionChanged));
        }

        foreach (var cat in _catalog.Categories)
            Categories.Add(new CategoryTabViewModel(cat));

        var firstCategory = _catalog.Categories[0];
        var firstState = _state.GetCategoryState(firstCategory.Id);
        // Pré-seleciona o primeiro equipamento (Bota) para inclusão no cálculo e visualização inicial.
        firstState.SelectedEquipmentIds.Add(_catalog.Equipments[0].Id);
        firstState.ActiveViewId = _catalog.Equipments[0].Id;
        SwitchCategory(firstCategory.Id);

        _statusTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2.5) };
        _statusTimer.Tick += async (_, _) => await RefreshSearchWindowStatusAsync();
        _statusTimer.Start();
        _ = RefreshClientsAsync();
        _ = CheckForUpdatesAsync();
    }

    public async Task CheckForUpdatesAsync()
    {
        if (_checkingUpdates || _disposed)
            return;

        _checkingUpdates = true;
        _updateCheckCts?.Cancel();
        _updateCheckCts?.Dispose();
        _updateCheckCts = new CancellationTokenSource(TimeSpan.FromSeconds(12));

        try
        {
            var result = await _updateChecker.CheckAsync(_updateCheckCts.Token).ConfigureAwait(true);
            if (_disposed)
                return;

            ApplyUpdateCheck(result);
            if (CanAutoInstall(result))
                await InstallUpdateAsync(automatic: true).ConfigureAwait(true);
        }
        catch
        {
            if (!_disposed)
                ApplyUpdateCheck(AppUpdateCheckResult.None(_updateChecker.CurrentVersion));
        }
        finally
        {
            _checkingUpdates = false;
        }
    }

    private void ApplyUpdateCheck(AppUpdateCheckResult result)
    {
        if (!result.UpdateAvailable || result.Release is null)
        {
            _availableRelease = null;
            IsUpdateAvailable = false;
            UpdateBadgeText = string.Empty;
            IsUpdateDialogOpen = false;
            UpdateProgressText = string.Empty;
            OpenUpdateDialogCommand.RaiseCanExecuteChanged();
            ApplyUpdateCommand.RaiseCanExecuteChanged();
            return;
        }

        _availableRelease = result.Release;
        IsUpdateAvailable = true;
        UpdateBadgeText = $"Nova versão {result.Release.DisplayVersion} disponível";
        UpdateDialogTitle = $"Nova versão {result.Release.DisplayVersion}";
        UpdateNotesText = string.IsNullOrWhiteSpace(result.Release.Notes)
            ? "Esta versão não inclui notas de alteração."
            : result.Release.Notes;
        UpdateActionText = CanInstallRelease(result.Release) ? "Atualizar agora" : "Abrir página da release";
        OpenUpdateDialogCommand.RaiseCanExecuteChanged();
        ApplyUpdateCommand.RaiseCanExecuteChanged();
    }

    private bool CanInstallRelease(GitHubReleaseInfo release) =>
        release.HasInstallableAsset && _updateInstaller.CanSelfUpdate();

    private bool CanAutoInstall(AppUpdateCheckResult result) =>
        !_autoUpdateAttempted
        && !_disposed
        && result.UpdateAvailable
        && result.Release is not null
        && CanInstallRelease(result.Release);

    private void OpenUpdateDialog()
    {
        if (_availableRelease is null)
            return;

        IsUpdateDialogOpen = true;
    }

    private void CloseUpdateDialog()
    {
        if (_installingUpdate)
        {
            _updateInstallCts?.Cancel();
            return;
        }

        IsUpdateDialogOpen = false;
        UpdateProgressText = string.Empty;
        UpdateProgressValue = 0;
    }

    private async Task ApplyUpdateAsync()
    {
        if (_availableRelease is null || _installingUpdate || _disposed)
            return;

        if (CanInstallRelease(_availableRelease))
        {
            await InstallUpdateAsync(automatic: false).ConfigureAwait(true);
            return;
        }

        OpenReleasePage();
    }

    private async Task InstallUpdateAsync(bool automatic)
    {
        if (_availableRelease is null || _installingUpdate || _disposed)
            return;

        var release = _availableRelease;
        var processPath = Environment.ProcessPath;
        if (!CanInstallRelease(release) || string.IsNullOrWhiteSpace(processPath))
        {
            if (!automatic)
                OpenReleasePage();
            return;
        }

        _autoUpdateAttempted = true;
        _installingUpdate = true;
        IsUpdating = true;
        IsUpdateDialogOpen = true;
        UpdateProgressValue = 0;
        UpdateProgressText = $"Baixando {release.DisplayVersion}...";
        ApplyUpdateCommand.RaiseCanExecuteChanged();
        _updateInstallCts?.Cancel();
        _updateInstallCts?.Dispose();
        _updateInstallCts = new CancellationTokenSource();

        var stagedPath = processPath + ".new";
        var progress = new Progress<(long BytesRead, long? TotalBytes)>(value =>
        {
            if (value.TotalBytes is > 0)
            {
                var percent = Math.Clamp(100d * value.BytesRead / value.TotalBytes.Value, 0, 100);
                UpdateProgressValue = percent;
                UpdateProgressText = $"Baixando {release.DisplayVersion}... {percent:0}%";
            }
            else
            {
                UpdateProgressText = $"Baixando {release.DisplayVersion}... {value.BytesRead / (1024d * 1024d):0.0} MB";
            }
        });

        try
        {
            await _updateInstaller
                .DownloadAndVerifyAsync(release, stagedPath, progress, _updateInstallCts.Token)
                .ConfigureAwait(true);
            if (_disposed)
                return;

            UpdateProgressText = "Aplicando a nova versão e reiniciando...";
            UpdateProgressValue = 100;
            _updateInstaller.ApplyAndRestart(processPath, stagedPath);
            Application.Current?.Shutdown();
        }
        catch (OperationCanceledException)
        {
            AppSelfUpdate.TryDelete(stagedPath);
            if (!_disposed)
            {
                UpdateProgressText = "Atualização cancelada.";
                IsUpdating = false;
            }
        }
        catch (Exception ex)
        {
            AppSelfUpdate.TryDelete(stagedPath);
            if (!_disposed)
            {
                UpdateProgressText = string.Empty;
                IsUpdating = false;
                if (!automatic)
                    ShowWarning("Não foi possível atualizar automaticamente:\n" + ex.Message);
                else
                    UpdateNotesText = string.IsNullOrWhiteSpace(release.Notes)
                        ? "A atualização automática falhou. Tente de novo pelo botão Atualizar agora."
                        : release.Notes + "\n\nA atualização automática falhou. Tente de novo pelo botão Atualizar agora.";
            }
        }
        finally
        {
            _installingUpdate = false;
            if (!_disposed)
            {
                IsUpdating = false;
                ApplyUpdateCommand.RaiseCanExecuteChanged();
            }
        }
    }

    private void OpenReleasePage()
    {
        var url = _availableRelease?.ReleaseUrl;
        if (!GitHubReleaseParser.IsAllowedReleaseUrl(url))
            return;

        try
        {
            Process.Start(new ProcessStartInfo(url!) { UseShellExecute = true });
        }
        catch
        {
            // Falha ao abrir o navegador permanece silenciosa.
        }
    }

    public void SwitchCategory(string categoryId)
    {
        var category = _catalog.GetCategory(categoryId);
        _state.ActiveCategoryId = category.Id;

        foreach (var tab in Categories)
            tab.IsActive = string.Equals(tab.Id, category.Id, StringComparison.OrdinalIgnoreCase);

        var catState = _state.GetCategoryState(category.Id);
        if (string.IsNullOrEmpty(catState.ActiveViewId))
            catState.ActiveViewId = _catalog.Equipments[0].Id;

        foreach (var card in Equipments)
        {
            card.SetSelectionSilent(catState.SelectedEquipmentIds.Contains(card.Id));
            var itemId = category.EquipmentItemIds?.GetValueOrDefault(card.Id) ?? 0;
            card.SetIcon(itemId, Application.Current?.TryFindResource($"ItemIcon{itemId}") as ImageSource);
        }

        MaterialRows.Clear();
        foreach (var materialId in category.MaterialIds)
        {
            var material = _catalog.GetMaterial(materialId);
            var icon = Application.Current?.TryFindResource(material.IconKey) as ImageSource;
            var row = new ConsolidatedMaterialViewModel(material, icon,
                0, OnOwnedChanged);
            MaterialRows.Add(row);
        }

        HasUnconfirmedData = !category.IsDataConfirmed;
        DataNoticeText = category.DataNote ?? string.Empty;

        UpdateActiveViewState(category, catState);
        ApplyCategoryQuote(catState.LastQuote);
        RefreshConsolidatedSummary();
    }

    public void SwitchActiveView(string viewId)
    {
        if (string.IsNullOrEmpty(_state.ActiveCategoryId))
            return;

        var category = _catalog.GetCategory(_state.ActiveCategoryId);
        var catState = _state.GetCategoryState(category.Id);
        catState.ActiveViewId = viewId;

        UpdateActiveViewState(category, catState);
        ApplyTableQuote(catState.LastQuote);
        VisibleMaterialRows.Refresh();
    }

    private void UpdateActiveViewState(CategoryDefinition category, CategoryState catState)
    {
        var activeId = catState.ActiveViewId ?? _catalog.Equipments[0].Id;
        var showSummary = string.Equals(activeId, CategoryState.SummaryViewId, StringComparison.OrdinalIgnoreCase);

        IsSummaryActive = showSummary;
        foreach (var card in Equipments)
            card.IsActive = !showSummary && string.Equals(card.Id, activeId, StringComparison.OrdinalIgnoreCase);

        if (showSummary)
        {
            ActiveViewTitle = "Resumo do Set";
        }
        else
        {
            var eq = _catalog.GetEquipment(activeId);
            ActiveViewTitle = $"Materiais: {eq.Name}";
        }
        foreach (var row in MaterialRows)
        {
            var ids = showSummary ? catState.SelectedEquipmentIds.AsEnumerable() : new[] { activeId };
            var totals = EquipmentInventory.Summarize(_catalog, category, catState, ids, row.MaterialId);
            row.SetInventory(totals.Needed, totals.Owned, totals.Missing, !showSummary);
        }
    }

    private void OnEquipmentSelectionChanged(string equipmentId, bool isSelected)
    {
        if (string.IsNullOrEmpty(_state.ActiveCategoryId))
            return;

        var catState = _state.GetCategoryState(_state.ActiveCategoryId);
        if (isSelected)
            catState.SelectedEquipmentIds.Add(equipmentId);
        else
            catState.SelectedEquipmentIds.Remove(equipmentId);

        // Marcar/desmarcar checkbox só recalcula a tabela se o usuário estiver na visão "Resumo do Set".
        if (IsSummaryActive)
        {
            var category = _catalog.GetCategory(_state.ActiveCategoryId);
            UpdateActiveViewState(category, catState);
        }

        catState.LastQuote = null;
        ApplyCategoryQuote(null);
        RefreshConsolidatedSummary();
    }

    private void OnOwnedChanged(string materialId, int owned)
    {
        var state = _state.GetCategoryState(_state.ActiveCategoryId);
        if (IsSummaryActive || state.ActiveViewId is null) return;
        state.SetOwned(state.ActiveViewId, materialId, owned);
        state.LastQuote = null;
        ApplyCategoryQuote(null);
        OnPropertyChanged(nameof(InventoryProgress)); OnPropertyChanged(nameof(InventoryProgressText));
    }

    private void RefreshConsolidatedSummary()
    {
        VisibleMaterialRows.Refresh();
        OnPropertyChanged(nameof(SelectionSummary)); OnPropertyChanged(nameof(InventoryProgress));
        OnPropertyChanged(nameof(InventoryProgressText));
    }

    private void ApplyTableQuote(CategoryQuoteResult? quote)
    {
        IEnumerable<MaterialAllocation>? allocations = null;
        if (quote is not null)
        {
            if (IsSummaryActive)
            {
                allocations = quote.EquipmentQuotes.Values.SelectMany(e => e.Allocations);
            }
            else if (!string.IsNullOrEmpty(_state.ActiveCategoryId))
            {
                var activeId = _state.GetCategoryState(_state.ActiveCategoryId).ActiveViewId;
                if (activeId is not null && quote.EquipmentQuotes.TryGetValue(activeId, out var eqQuote))
                    allocations = eqQuote.Allocations;
            }
        }

        foreach (var row in MaterialRows)
            row.ApplyQuote(allocations, quote?.Mode ?? SelectedQuoteMode.Mode);
    }

    private void ApplyCategoryQuote(CategoryQuoteResult? quote)
    {
        ApplyTableQuote(quote);
        if (quote is null)
        {
            var hasSelectedNeeded = false;
            var allSatisfied = true;
            if (!string.IsNullOrEmpty(_state.ActiveCategoryId))
            {
                var category = _catalog.GetCategory(_state.ActiveCategoryId);
                var catState = _state.GetCategoryState(category.Id);
                foreach (var materialId in category.MaterialIds)
                {
                    var totals = EquipmentInventory.Summarize(_catalog, category, catState, catState.SelectedEquipmentIds, materialId);
                    if (totals.Needed > 0)
                    {
                        hasSelectedNeeded = true;
                        if (totals.Missing > 0)
                            allSatisfied = false;
                    }
                }
            }

            TotalText = hasSelectedNeeded && allSatisfied ? "0" : "—";
            IsTotalIncomplete = false;
            TotalTooltip = null;
            foreach (var card in Equipments)
                card.ApplyQuote(null, PtBr);
            return;
        }

        foreach (var card in Equipments)
        {
            quote.EquipmentQuotes.TryGetValue(card.Id, out var eqQuote);
            card.ApplyQuote(eqQuote, PtBr);
        }

        var formatted = quote.TotalCostCoins.ToString("N0", PtBr);
        if (quote.Status == QuoteStatus.Incomplete)
        {
            TotalText = $"{formatted} (incompleta)";
            IsTotalIncomplete = true;
            TotalTooltip = string.Join("\n", quote.Warnings);
        }
        else if (quote.Status == QuoteStatus.NoMissingMaterials)
        {
            TotalText = "0";
            IsTotalIncomplete = false;
            TotalTooltip = "Nenhum material faltante.";
        }
        else
        {
            TotalText = formatted;
            IsTotalIncomplete = false;
            TotalTooltip = $"Atualizada às {quote.CalculatedUtc.ToLocalTime():HH:mm:ss}";
        }
    }

    public async Task RefreshClientsAsync()
    {
        if (_refreshingClients || _disposed || IsBusy)
            return;

        _refreshingClients = true;
        try
        {
            var previousPid = _selectedClient?.ProcessId;
            var previousCreated = _selectedClient?.CreationFileTime;

            var list = await _marketClient.ListClientsAsync(CancellationToken.None);
            if (_disposed)
                return;

            Clients.Clear();
            foreach (var item in list)
                Clients.Add(item);

            ClientProcessOption? next = null;
            if (previousPid.HasValue)
            {
                next = list.FirstOrDefault(c =>
                    c.ProcessId == previousPid.Value &&
                    (previousCreated is null or 0 || c.CreationFileTime == previousCreated.Value));
            }

            next ??= list.FirstOrDefault(c => c.IsSearchWindowOpen) ?? list.FirstOrDefault();

            _selectedClient = next;
            OnPropertyChanged(nameof(SelectedClient));
            _marketClient.SelectClient(next?.ProcessId, next?.CreationFileTime);
            await RefreshSearchWindowStatusAsync();
        }
        catch
        {
            if (!_disposed)
            {
                Clients.Clear();
                _selectedClient = null;
                OnPropertyChanged(nameof(SelectedClient));
                _marketClient.SelectClient(null);
            }
        }
        finally
        {
            _refreshingClients = false;
        }
    }

    public async Task RefreshSearchWindowStatusAsync()
    {
        if (_checkingStatus || _disposed || IsBusy)
            return;

        _checkingStatus = true;
        try
        {
            var status = await _marketClient.CheckSearchWindowStatusAsync(CancellationToken.None);
            if (_disposed)
                return;

            IsSearchWindowOpen = status.IsSearchWindowOpen;
            StatusText = status.IsSearchWindowOpen
                ? "Pesquisa de itens aberta"
                : "Pesquisa de itens fechada";
        }
        catch
        {
            if (!_disposed)
            {
                IsSearchWindowOpen = false;
                StatusText = "Pesquisa de itens fechada";
            }
        }
        finally
        {
            _checkingStatus = false;
        }
    }

    private async Task CalculateQuoteAsync()
    {
        if (IsBusy)
            return;

        var category = _catalog.GetCategory(_state.ActiveCategoryId);
        var catState = _state.GetCategoryState(category.Id);

        if (catState.SelectedEquipmentIds.Count == 0)
        {
            ShowError("Selecione ao menos um equipamento para calcular a cotação.");
            return;
        }

        IsBusy = true;
        ProgressValue = 0;
        ProgressMessage = "Iniciando...";
        _activeQueryCts = new CancellationTokenSource();

        try
        {
            var progress = new Progress<QuoteProgress>(p =>
            {
                ProgressValue = p.Fraction * 100.0;
                ProgressMessage = p.Message;
            });

            var selectedSnapshot = new HashSet<string>(catState.SelectedEquipmentIds, StringComparer.OrdinalIgnoreCase);
            var inventorySnapshot = new CategoryState();
            foreach (var (key, quantity) in catState.GetOwnedSnapshot())
                inventorySnapshot.SetOwned(key.EquipmentId, key.MaterialId, quantity);
            var result = await _coordinator.ExecuteAsync(
                category,
                selectedSnapshot,
                inventorySnapshot,
                progress,
                _activeQueryCts.Token,
                SelectedQuoteMode.Mode);

            catState.LastQuote = result;

            // Atualiza a interface apenas se o usuário ainda estiver visualizando a mesma categoria.
            if (string.Equals(_state.ActiveCategoryId, category.Id, StringComparison.OrdinalIgnoreCase))
                ApplyCategoryQuote(result);

            if (result.Status == QuoteStatus.Incomplete && result.Warnings.Count > 0)
            {
                ShowWarning("A cotação ficou incompleta porque não há ofertas confirmadas suficientes nas páginas pesquisadas:\n\n" +
                            string.Join("\n", result.Warnings));
            }
        }
        catch (OperationCanceledException)
        {
            // Cancelado ao fechar a janela.
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
        finally
        {
            _activeQueryCts?.Dispose();
            _activeQueryCts = null;
            IsBusy = false;
            ProgressValue = 0;
            ProgressMessage = string.Empty;
            _ = RefreshSearchWindowStatusAsync();
        }
    }

    private static void ShowError(string message) =>
        MessageBox.Show(message, "Cotação de Forja", MessageBoxButton.OK, MessageBoxImage.Error);

    private static void ShowWarning(string message) =>
        MessageBox.Show(message, "Cotação de Forja", MessageBoxButton.OK, MessageBoxImage.Warning);

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        _statusTimer.Stop();
        _activeQueryCts?.Cancel();
        _activeQueryCts?.Dispose();
        _updateCheckCts?.Cancel();
        _updateCheckCts?.Dispose();
        _updateInstallCts?.Cancel();
        _updateInstallCts?.Dispose();
    }
}
