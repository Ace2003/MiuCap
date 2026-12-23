using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using MiaoCap.Core;
using MiaoCap.Utilities;

namespace MiaoCap.Views;

public partial class RecordingControlWindow : Window
{
    private readonly CaptureRegion _region;

    public RecordingControlWindow(CaptureRegion region, AppSettings settings)
    {
        InitializeComponent();
        _region = region;
        DataContext = this;
        AnnotateButton.Content = Strings.Get("AnnotateTooltip");
        Loaded += OnLoaded;
    }

    public event EventHandler? StopRequested;
    public event EventHandler? CancelRequested;
    public event EventHandler? AnnotateRequested;

    public string CancelText => Strings.Get("Cancel");
    public string StopText => Strings.Get("StopRecording");

    private void OnLoaded(object sender, RoutedEventArgs e) => PositionOverRegion();

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var hwnd = new WindowInteropHelper(this).Handle;
        NativeMethods.SetWindowDisplayAffinity(hwnd, 0x11);
        var style = NativeMethods.GetWindowLong(hwnd, -20);
        style |= NativeMethods.WsExNoActivate | NativeMethods.WsExToolWindow;
        NativeMethods.SetWindowLong(hwnd, -20, style);
        PositionOverRegion();
    }

    private void PositionOverRegion()
    {
        if (!IsLoaded)
        {
            return;
        }

        var dpi = VisualTreeHelper.GetDpi(this);
        var width = ActualWidth * dpi.DpiScaleX;
        var height = ActualHeight * dpi.DpiScaleY;
        var virtualLeft = SystemParameters.VirtualScreenLeft;
        var virtualTop = SystemParameters.VirtualScreenTop;
        var virtualRight = virtualLeft + SystemParameters.VirtualScreenWidth;
        var virtualBottom = virtualTop + SystemParameters.VirtualScreenHeight;
        var x = _region.X + (_region.Width - width) / 2;
        var y = _region.Y - height - 10;
        if (y < virtualTop)
        {
            y = _region.Y + _region.Height + 10;
        }

        if (y + height > virtualBottom)
        {
            x = _region.X + _region.Width + 10;
            y = _region.Y + (_region.Height - height) / 2;
        }

        if (x + width > virtualRight)
        {
            x = _region.X - width - 10;
        }

        x = Math.Clamp(x, virtualLeft, Math.Max(virtualLeft, virtualRight - width));
        y = Math.Clamp(y, virtualTop, Math.Max(virtualTop, virtualBottom - height));
        var hwnd = new WindowInteropHelper(this).Handle;
        NativeMethods.SetWindowPos(
            hwnd,
            NativeMethods.HwndTopmost,
            (int)x,
            (int)y,
            0, 0,
            NativeMethods.SwpNoSize | NativeMethods.SwpNoActivate | NativeMethods.SwpShowWindow);
    }

    private void RecordingSurface_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left && !IsInsideButton(e.OriginalSource as DependencyObject))
        {
            DragMove();
        }
    }

    private static bool IsInsideButton(DependencyObject? source)
    {
        var current = source;
        while (current is not null)
        {
            if (current is System.Windows.Controls.Button)
            {
                return true;
            }

            current = current is Visual or System.Windows.Media.Media3D.Visual3D
                ? VisualTreeHelper.GetParent(current)
                : null;
        }

        return false;
    }

    private void Annotate_Click(object sender, RoutedEventArgs e) => AnnotateRequested?.Invoke(this, EventArgs.Empty);

    private void Stop_Click(object sender, RoutedEventArgs e) => StopRequested?.Invoke(this, EventArgs.Empty);

    private void Cancel_Click(object sender, RoutedEventArgs e) => CancelRequested?.Invoke(this, EventArgs.Empty);

    public void ShowControl()
    {
        Show();
        Topmost = true;
    }

    public void HideControl() => Hide();
}
