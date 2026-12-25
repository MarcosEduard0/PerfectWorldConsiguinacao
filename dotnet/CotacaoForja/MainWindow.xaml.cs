using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using CotacaoForja.ViewModels;

namespace CotacaoForja;

public partial class MainWindow : Window
{
    private static readonly Uri DarkThemeUri = new("pack://application:,,,/CotacaoForja;component/Themes/SlateDarkTheme.xaml", UriKind.Absolute);
    private ResourceDictionary? _activeDarkOverlay;
    private MainViewModel? _subscribedVm;

    public MainWindow()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (_subscribedVm is not null)
            _subscribedVm.PropertyChanged -= OnViewModelPropertyChanged;

        _subscribedVm = e.NewValue as MainViewModel;
        if (_subscribedVm is not null)
        {
            _subscribedVm.PropertyChanged += OnViewModelPropertyChanged;
            ApplyTheme(_subscribedVm.IsDarkTheme);
        }
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.IsDarkTheme) && sender is MainViewModel vm)
            ApplyTheme(vm.IsDarkTheme);
    }

    private void ApplyTheme(bool isDark)
    {
        var merged = Resources.MergedDictionaries;
        if (isDark)
        {
            if (_activeDarkOverlay is null)
            {
                _activeDarkOverlay = new ResourceDictionary { Source = DarkThemeUri };
                merged.Add(_activeDarkOverlay);
            }
        }
        else if (_activeDarkOverlay is not null)
        {
            merged.Remove(_activeDarkOverlay);
            _activeDarkOverlay = null;
        }
    }

    private void OnMinimizeClick(object sender, RoutedEventArgs e) =>
        WindowState = WindowState.Minimized;

    private void OnMaximizeRestoreClick(object sender, RoutedEventArgs e) =>
        WindowState = WindowState == WindowState.Maximized
            ? WindowState.Normal
            : WindowState.Maximized;

    private void OnCloseClick(object sender, RoutedEventArgs e) =>
        Close();

    private void OnClientDropDownOpened(object sender, EventArgs e)
    {
        if (DataContext is MainViewModel vm)
            _ = vm.RefreshClientsAsync();
    }

    private void OnEquipmentCardMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (IsDescendantOfCheckBox(e.OriginalSource as DependencyObject))
            return;

        if (sender is FrameworkElement element &&
            element.DataContext is EquipmentCardViewModel card &&
            DataContext is MainViewModel vm)
        {
            vm.ActivateEquipmentCommand.Execute(card);
            e.Handled = true;
        }
    }

    private void OnSummaryCardMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is MainViewModel vm)
        {
            vm.ActivateSummaryCommand.Execute(null);
            e.Handled = true;
        }
    }

    private void OnUpdateOverlayMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is MainViewModel vm)
        {
            vm.CloseUpdateDialogCommand.Execute(null);
            e.Handled = true;
        }
    }

    private static bool IsDescendantOfCheckBox(DependencyObject? source)
    {
        var current = source;
        while (current is not null)
        {
            if (current is CheckBox)
                return true;
            current = VisualTreeHelper.GetParent(current);
        }
        return false;
    }
}
