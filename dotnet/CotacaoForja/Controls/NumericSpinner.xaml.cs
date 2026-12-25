using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace CotacaoForja.Controls;

public partial class NumericSpinner : UserControl
{
    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(
            nameof(Value),
            typeof(int),
            typeof(NumericSpinner),
            new FrameworkPropertyMetadata(
                0,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnValueChanged,
                CoerceValue));

    private bool _updatingText;

    public int Value
    {
        get => (int)GetValue(ValueProperty);
        set => SetCurrentValue(ValueProperty, value);
    }

    public NumericSpinner()
    {
        InitializeComponent();
        SyncText();
    }

    private static object CoerceValue(DependencyObject d, object baseValue)
    {
        var value = (int)baseValue;
        return Math.Clamp(value, 0, 999999);
    }

    private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is NumericSpinner spinner)
            spinner.SyncText();
    }

    private void SyncText()
    {
        if (_updatingText)
            return;

        _updatingText = true;
        try
        {
            var text = Value.ToString();
            if (InputBox.Text != text)
                InputBox.Text = text;
        }
        finally
        {
            _updatingText = false;
        }
    }

    private void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        e.Handled = !e.Text.All(char.IsAsciiDigit);
    }

    private void OnPasting(object sender, DataObjectPastingEventArgs e)
    {
        if (e.DataObject.GetDataPresent(typeof(string)))
        {
            var text = (string)e.DataObject.GetData(typeof(string));
            if (string.IsNullOrEmpty(text) || !text.All(char.IsAsciiDigit))
                e.CancelCommand();
        }
        else
        {
            e.CancelCommand();
        }
    }

    private void OnTextChanged(object sender, TextChangedEventArgs e)
    {
        if (_updatingText)
            return;

        _updatingText = true;
        try
        {
            if (string.IsNullOrWhiteSpace(InputBox.Text))
            {
                Value = 0;
            }
            else if (int.TryParse(InputBox.Text, out var parsed))
            {
                Value = Math.Clamp(parsed, 0, 999999);
            }
        }
        finally
        {
            _updatingText = false;
        }
    }

    private void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Up)
        {
            Value = Math.Min(999999, Value + 1);
            e.Handled = true;
        }
        else if (e.Key == Key.Down)
        {
            Value = Math.Max(0, Value - 1);
            e.Handled = true;
        }
    }

    private void OnIncrementClick(object sender, RoutedEventArgs e)
    {
        Value = Math.Min(999999, Value + 1);
    }

    private void OnDecrementClick(object sender, RoutedEventArgs e)
    {
        Value = Math.Max(0, Value - 1);
    }

    private void OnGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        OuterBorder.BorderBrush = (Brush)FindResource("TealBorderBrush");
        InputBox.SelectAll();
    }

    private void OnLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        OuterBorder.BorderBrush = (Brush)FindResource("BorderInputBrush");
        SyncText();
    }
}
