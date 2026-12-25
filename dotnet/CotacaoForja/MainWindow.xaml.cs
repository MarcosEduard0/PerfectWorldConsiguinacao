using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using CotacaoForja.ViewModels;

namespace CotacaoForja;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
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
