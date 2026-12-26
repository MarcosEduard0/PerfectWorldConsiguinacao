using System.Windows;
using CotacaoForja.GameClient;
using CotacaoForja.Services;
using CotacaoForja.ViewModels;

namespace CotacaoForja;

public partial class App : Application
{
    private MainViewModel? _viewModel;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            var catalog = RecipeCatalogLoader.LoadForStartup();
            var marketClient = new PwMarketClient();
            _viewModel = new MainViewModel(catalog, marketClient, new GitHubAppUpdateChecker());

            var window = new MainWindow { DataContext = _viewModel };
            MainWindow = window;
            window.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Falha ao iniciar o programa:\n{ex.Message}",
                "Cotação de Forja",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(1);
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _viewModel?.Dispose();
        base.OnExit(e);
    }
}
