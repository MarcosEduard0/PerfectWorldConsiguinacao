using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using CotacaoForja.Controls;
using CotacaoForja.Core.Catalog;
using CotacaoForja.Core.Models;
using CotacaoForja.Core.Services;
using CotacaoForja.Core.State;
using CotacaoForja.Services;
using CotacaoForja.ViewModels;

internal static class Program
{
    private sealed class FakeMarket : IMarketClient
    {
        public List<string> Queries = new();
        public int? SelectedProcessId;
        public int FocusCount;
        public List<string> BuyQueries = new();
        public Task FocusSelectedClientAsync(CancellationToken ct)
        { ct.ThrowIfCancellationRequested(); FocusCount++; return Task.CompletedTask; }
        public Task<SearchWindowStatus> EnsureConsignmentOpenAsync(CancellationToken ct) => CheckSearchWindowStatusAsync(ct);
        public Task<MarketSnapshot> QueryBuyOffersAsync(MaterialDefinition material, CancellationToken ct)
        {
            BuyQueries.Add(material.Id);
            return Task.FromResult(new MarketSnapshot(material.SearchQuery, material.ExpectedOfferName, "comprando",
                DateTimeOffset.UtcNow, new[] { new MarketOffer(1, material.ExpectedOfferName, 1, "1", "99999", 99999),
                    new MarketOffer(2, material.ExpectedOfferName, 2000, "2000", "", null),
                    new MarketOffer(3, material.ExpectedOfferName, 2000, "2000", "1", 1),
                    new MarketOffer(4, material.ExpectedOfferName, 2100, "2100", "5", 5),
                    new MarketOffer(5, material.ExpectedOfferName, 2200, "2200", "2", 2) }, "Fixture offline"));
        }
        public List<ClientProcessOption> AvailableClients = new()
        {
            new(1234, 100, "Coitadinho", 10880, true, true),
            new(5678, 200, null, 0, true, false)
        };
        public Task<IReadOnlyList<ClientProcessOption>> ListClientsAsync(CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<ClientProcessOption>>(AvailableClients.ToArray());
        public void SelectClient(int? processId, ulong? creationFileTime = null) => SelectedProcessId = processId;
        public Task<SearchWindowStatus> CheckSearchWindowStatusAsync(CancellationToken ct) =>
            Task.FromResult(new SearchWindowStatus(true, true, true, SelectedProcessId ?? 1234, "Fixture", "Teste offline"));
        public Task<MarketSnapshot> QuerySellOffersAsync(MaterialDefinition material, CancellationToken ct)
        {
            Queries.Add(material.Id);
            return Task.FromResult(new MarketSnapshot(material.SearchQuery, material.ExpectedOfferName, "vendendo",
                DateTimeOffset.UtcNow, new[] { new MarketOffer(1, material.ExpectedOfferName, 100, "100", "99999", 99999) }, "Fixture offline"));
        }
    }
    private sealed class FakeUpdates : IAppUpdateChecker
    {
        public Version CurrentVersion { get; } = new(1, 0, 4, 0);
        public string CurrentVersionText => "v1.0.4";
        public AppUpdateCheckResult Next { get; set; } = AppUpdateCheckResult.None(new Version(1, 0, 4, 0));
        public Task<AppUpdateCheckResult> CheckAsync(CancellationToken cancellationToken) => Task.FromResult(Next);
    }
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
        Console.WriteLine("PASS " + message);
    }
    private static IEnumerable<T> Descendants<T>(DependencyObject parent) where T : DependencyObject
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T match) yield return match;
            foreach (var item in Descendants<T>(child)) yield return item;
        }
    }
    [STAThread]
    public static int Main(string[] args)
    {
        var app = new CotacaoForja.App { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        app.InitializeComponent();
        var catalog = JsonRecipeCatalog.LoadFromFile(args[0]);
        var embedded = CotacaoForja.Services.RecipeCatalogLoader.LoadEmbedded();
        Check(embedded.GetCategory("milenar").IsDataConfirmed && embedded.GetCategory("milenar").MaterialIds.Count == 10,
            "receita embutida carrega Milenar confirmada");
        var startup = CotacaoForja.Services.RecipeCatalogLoader.LoadForStartup();
        Check(startup.Equipments.Count == catalog.Equipments.Count && startup.Categories.Count == catalog.Categories.Count,
            "inicialização carrega o catálogo pelo arquivo ao lado do executável ou pela receita embutida");
        var fake = new FakeMarket();
        var updates = new FakeUpdates();
        using var vm = new MainViewModel(catalog, fake, updates);
        var window = new CotacaoForja.MainWindow { DataContext = vm, ShowInTaskbar = false, ShowActivated = false, Left = -10000, Top = -10000 };
        window.Show(); window.UpdateLayout();
        Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle);
        window.UpdateLayout();

        Check(vm.ActiveViewTitle == "Materiais: Bota", "título inicial é Materiais: Bota");
        Check(vm.Clients.Count == 2 && vm.Clients[0].DisplayText == "Coitadinho" && vm.Clients[1].DisplayText == "PID 5678",
            "dropdown lista nick quando disponível e PID como fallback");
        Check(fake.SelectedProcessId == 1234 && vm.SelectedClient?.ProcessId == 1234,
            "cliente com janela aberta é vinculado inicialmente");
        Check(vm.Equipments.Single(e => e.Id == "bota").IsActive, "Bota inicia como aba ativa");
        Check(vm.VisibleMaterialRows.Cast<object>().Count() == 4, "Bota mostra só 4 materiais usados");
        Check(vm.MaterialRows.Single(r => r.MaterialId == "anel_crepusculo").Needed == 400, "necessidade inicial correta");
        Check(vm.MaterialRows.All(r => r.UnitPriceText == "—"), "nenhum preço fictício na interface inicial");
        Check(vm.AppVersionText == "v1.0.4", "tag de versão atual aparece na barra de título");
        Check(!vm.IsUpdateAvailable && string.IsNullOrEmpty(vm.UpdateBadgeText), "pill de nova versão permanece oculta sem atualização");
        Check(vm.SelectedQuoteMode.Mode == QuoteMode.LowestPrice, "Cotação mais baixa inicia selecionada por padrão");

        var bitmap = new RenderTargetBitmap((int)window.ActualWidth, (int)window.ActualHeight, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(window);
        var output = Path.GetFullPath(args[1]); Directory.CreateDirectory(Path.GetDirectoryName(output)!);
        if (File.Exists(output)) throw new IOException("Captura já existe");
        using (var stream = File.Create(output)) { var png = new PngBitmapEncoder(); png.Frames.Add(BitmapFrame.Create(bitmap)); png.Save(stream); }
        // Verifica também a modalidade alternativa antes de testar novamente a padrão.
        vm.SelectedQuoteMode = vm.QuoteModes[1];

        var anel = vm.MaterialRows.Single(r => r.MaterialId == "anel_crepusculo");
        var spinner = Descendants<NumericSpinner>(window).Single(s => ReferenceEquals(s.DataContext, anel));
        ((TextBox)spinner.FindName("InputBox")).Text = "119";
        Descendants<RepeatButton>(spinner).First().RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        Check(anel.Owned == 120 && BindingOperations.IsDataBound(spinner, NumericSpinner.ValueProperty),
            "digitação e seta atualizam estoque e preservam binding");
        Check(spinner.ActualWidth >= 85, "campo numérico respeita largura para seis dígitos");
        var mascara = vm.MaterialRows.Single(r => r.MaterialId == "mascara_tsu"); mascara.Owned = 20;
        Check(anel.Missing == 280 && mascara.MissingText == "0 (Concluído)", "estoque edita falta e conclusão imediatamente");

        // Marcar checkbox da Luva NÃO muda a aba ativa nem empilha materiais na tela da Bota.
        vm.Equipments.Single(e => e.Id == "luva").IsSelected = true;
        Check(vm.ActiveViewTitle == "Materiais: Bota" && vm.Equipments.Single(e => e.Id == "bota").IsActive,
            "marcar checkbox da Luva mantém Bota como aba ativa");
        Check(anel.Needed == 400 && vm.VisibleMaterialRows.Cast<object>().Count() == 4,
            "marcar checkbox não mistura materiais na tabela individual");

        // Cada peça preserva o seu estoque, independentemente da seleção do set.
        vm.ActivateEquipmentCommand.Execute(vm.Equipments.Single(e => e.Id == "luva"));
        Check(vm.ActiveViewTitle == "Materiais: Luva" && vm.Equipments.Single(e => e.Id == "luva").IsActive && !vm.Equipments.Single(e => e.Id == "bota").IsActive,
            "clicar no card da Luva troca aba ativa");
        Check(anel.Needed == 400 && anel.Owned == 0 && anel.Missing == 400,
            "Luva inicia zerada, sem herdar estoque da Bota");
        anel.Owned = 50;
        vm.ActivateEquipmentCommand.Execute("bota");
        Check(anel.Owned == 120, "retorno à Bota preserva estoque próprio");
        vm.ActivateEquipmentCommand.Execute("peitoral");
        Check(anel.Owned == 0, "Peitoral inicia sem anéis atribuídos à Bota");
        vm.ActivateEquipmentCommand.Execute("luva");
        Check(anel.Owned == 50, "retorno à Luva preserva estoque próprio");
        anel.Owned = 0;
        Check(vm.MaterialRows.Single(r => r.MaterialId == "malicia_conselheiro").Needed == 200 &&
              vm.MaterialRows.Single(r => r.MaterialId == "mascara_tsu").Needed == 0,
            "Luva mostra somente materiais da Luva");

        // Navegar para Resumo do Set mostra a soma das peças marcadas sem duplicar estoque.
        vm.ActivateSummaryCommand.Execute(null);
        Check(vm.IsSummaryActive && vm.ActiveViewTitle == "Resumo do Set", "Resumo do Set ativa visão consolidada");
        Check(anel.Needed == 800 && anel.Owned == 120 && anel.Missing == 680,
            "Resumo do Set soma peças marcadas sem duplicar estoque");
        anel.Owned = 999;
        Check(!anel.IsOwnedEditable && anel.Owned == 120, "Resumo é somente leitura e não redistribui estoque");
        Check(fake.Queries.Count == 0, "navegar, editar estoque e seleção não dispara pesquisa");

        vm.CalculateCommand.Execute(null);
        var deadline = DateTime.UtcNow.AddSeconds(5);
        while (vm.IsBusy && DateTime.UtcNow < deadline) Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.Background);
        Check(!vm.IsBusy && vm.TotalText != "—", "cotação com fixture offline conclui");
        Check(fake.FocusCount == 1 && fake.BuyQueries.Count == 0, "Total vendendo foca uma vez e consulta somente venda");
        Check(anel.SubtotalText == "68.000" && anel.UnitPriceText == "100,00", "subtotal consolidado usa 680 unidades e média ponderada");
        Check(fake.Queries.Count == fake.Queries.Distinct().Count(), "pesquisas deduplicadas entre equipamentos");

        // Voltar para Bota mostra a parte dela da cotação e mantém o total do set marcado.
        vm.ActivateEquipmentCommand.Execute("bota");
        Check(vm.ActiveViewTitle == "Materiais: Bota" && anel.Needed == 400 && anel.SubtotalText == "28.000",
            "visão individual mostra alocação da Bota após cotação");

        anel.Owned = 121;
        Check(vm.TotalText == "—" && anel.UnitPriceText == "—", "editar estoque invalida cotação anterior");

        Check(vm.Categories.Select(c => c.Name).SequenceEqual(new[] { "UP 2", "UP 3" }), "abas renomeadas para UP 2 e UP 3");
        Check(vm.Equipments.All(e => e.IconImage is not null) && vm.Equipments.Single(e => e.Id == "bota").IconItemId == 59953,
            "quatro ícones originais UP 2 carregam como recursos");
        vm.SwitchCategory("sagrado");
        var up3Anel = vm.MaterialRows.Single(r => r.MaterialId == "anel_crepusculo");
        Check(up3Anel.Owned == 0 && up3Anel.Needed == 800, "UP 3 tem estoque independente de UP 2");
        up3Anel.Owned = 77;
        Check(vm.Equipments.All(e => e.IconImage is not null) && vm.Equipments.Single(e => e.Id == "bota").IconItemId == 59954,
            "ícones mudam automaticamente para UP 3");
        window.UpdateLayout(); Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle); window.UpdateLayout();
        var up3Shot = new RenderTargetBitmap((int)window.ActualWidth, (int)window.ActualHeight, 96, 96, PixelFormats.Pbgra32);
        up3Shot.Render(window);
        using (var stream = new FileStream(Path.ChangeExtension(output, ".up3.png"), FileMode.CreateNew))
        { var png = new PngBitmapEncoder(); png.Frames.Add(BitmapFrame.Create(up3Shot)); png.Save(stream); }
        vm.SwitchCategory("milenar");
        Check(vm.MaterialRows.Single(r => r.MaterialId == "anel_crepusculo").Owned == 121 && vm.Equipments.Count(e => e.IsSelected) == 2 &&
              vm.ActiveViewTitle == "Materiais: Bota",
            "troca de categoria preserva inventário, seleção e aba ativa");
        vm.SwitchCategory("sagrado");
        Check(vm.MaterialRows.Single(r => r.MaterialId == "anel_crepusculo").Owned == 77, "retorno ao UP 3 preserva 77 próprios");
        vm.SwitchCategory("milenar");
        anel = vm.MaterialRows.Single(r => r.MaterialId == "anel_crepusculo");
        anel.Owned = 120;
        vm.ActivateSummaryCommand.Execute(null);
        var modeBox = (ComboBox)window.FindName("QuoteModeComboBox");
        modeBox.SelectedItem = vm.QuoteModes[0];
        Check(vm.SelectedQuoteMode.Mode == QuoteMode.LowestPrice && vm.TotalText == "—", "dropdown altera modalidade e invalida preços antigos");
        var sellingBefore = fake.Queries.Count;
        vm.CalculateCommand.Execute(null);
        deadline = DateTime.UtcNow.AddSeconds(5);
        while (vm.IsBusy && DateTime.UtcNow < deadline) Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.Background);
        Check(anel.SubtotalText == "1.496.000" && anel.UnitPriceText == "2.200,00", "resumo iguala maior comprador válido após filtro MAD");
        Check(fake.Queries.Count == sellingBefore && fake.BuyQueries.Count > 0 && fake.FocusCount == 2, "menor compra foca uma vez sem consultar venda desnecessariamente");
        vm.ActivateEquipmentCommand.Execute("bota");
        Check(anel.SubtotalText == "616.000" && anel.QuoteTooltip!.Contains("MAD") && anel.QuoteTooltip.Contains("maior") && vm.QuoteModeHelp.Contains("maior"),
            "filtro de mediana/MAD se aplica à peça e aparece nos tooltips");
        modeBox.SelectedItem = vm.QuoteModes[1];
        Check(anel.SubtotalText == "—", "trocar modalidade limpa cotação individual anterior");
        anel.Owned = 900;
        vm.ActivateSummaryCommand.Execute(null);
        Check(anel.Needed == 800 && anel.Owned == 900 && anel.Missing == 400, "Resumo preserva falta da Luva mesmo com excesso na Bota");
        vm.ActivateEquipmentCommand.Execute("bota"); anel.Owned = 121;

        vm.HideUnused = false; Check(vm.VisibleMaterialRows.Cast<object>().Count() == 10, "filtro pode mostrar todos os materiais");
        vm.ActivateSummaryCommand.Execute(null);
        foreach (var equipment in vm.Equipments) equipment.IsSelected = false;
        vm.HideUnused = true; Check(vm.VisibleMaterialRows.IsEmpty && vm.SelectionSummary.Contains("Nenhum"), "Resumo do Set com seleção vazia limpa a tabela");

        foreach (var equipment in vm.Equipments) equipment.IsSelected = true;
        window.Width = window.MinWidth; window.Height = window.MinHeight;
        window.UpdateLayout(); Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle); window.UpdateLayout();
        Check(vm.VisibleMaterialRows.Cast<object>().Count() == 10 && vm.InventoryProgress >= 0 && vm.InventoryProgress <= 100,
            "Resumo do Set completo mostra dez materiais e progresso válido");

        var small = new RenderTargetBitmap((int)window.ActualWidth, (int)window.ActualHeight, 96, 96, PixelFormats.Pbgra32);
        small.Render(window);
        using (var stream = new FileStream(Path.ChangeExtension(output, ".resumo.png"), FileMode.CreateNew))
        { var png = new PngBitmapEncoder(); png.Frames.Add(BitmapFrame.Create(small)); png.Save(stream); }

        Check(!vm.IsDarkTheme, "tema claro é o padrão inicial");
        vm.ToggleThemeCommand.Execute(null);
        window.UpdateLayout(); Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle); window.UpdateLayout();
        Check(vm.IsDarkTheme, "botão de tema alterna para modo escuro");

        var dark = new RenderTargetBitmap((int)window.ActualWidth, (int)window.ActualHeight, 96, 96, PixelFormats.Pbgra32);
        dark.Render(window);
        using (var stream = new FileStream(Path.ChangeExtension(output, ".escuro.png"), FileMode.CreateNew))
        { var png = new PngBitmapEncoder(); png.Frames.Add(BitmapFrame.Create(dark)); png.Save(stream); }

        vm.ToggleThemeCommand.Execute(null);
        Check(!vm.IsDarkTheme, "botão de tema retorna para modo claro");

        updates.Next = new AppUpdateCheckResult(true, updates.CurrentVersion, new GitHubReleaseInfo(
            new Version(1, 2, 0, 0), "v1.2.0", "v1.2.0",
            "https://github.com/MarcosEduard0/PerfectWorldConsiguinacao/releases/tag/v1.2.0",
            "Notas de teste da release."));
        vm.CheckForUpdatesAsync().GetAwaiter().GetResult();
        window.UpdateLayout(); Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle); window.UpdateLayout();
        Check(vm.IsUpdateAvailable && vm.UpdateBadgeText == "Nova versão v1.2.0 disponível",
            "pill discreta anuncia a nova versão disponível");
        vm.OpenUpdateDialogCommand.Execute(null);
        window.UpdateLayout();
        Check(vm.IsUpdateDialogOpen && vm.UpdateNotesText.Contains("Notas de teste"),
            "modal da atualização mostra as notas da versão");
        Check(vm.UpdateActionText == "Abrir página da release",
            "harness sem exe publicado mantém o fallback da página da release");
        var updateShot = new RenderTargetBitmap((int)window.ActualWidth, (int)window.ActualHeight, 96, 96, PixelFormats.Pbgra32);
        updateShot.Render(window);
        using (var stream = new FileStream(Path.ChangeExtension(output, ".atualizacao.png"), FileMode.CreateNew))
        { var png = new PngBitmapEncoder(); png.Frames.Add(BitmapFrame.Create(updateShot)); png.Save(stream); }
        vm.CloseUpdateDialogCommand.Execute(null);
        Check(!vm.IsUpdateDialogOpen, "modal de atualização pode ser fechado");

        window.Close(); app.Shutdown();
        return 0;
    }
}
