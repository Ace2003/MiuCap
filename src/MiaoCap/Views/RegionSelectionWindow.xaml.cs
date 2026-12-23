using System.Drawing;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using MiaoCap.Core;
using MiaoCap.Utilities;
using MouseEventArgs = System.Windows.Input.MouseEventArgs;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;

namespace MiaoCap.Views;

public partial class RegionSelectionWindow : Window
{
    private readonly Rectangle _screenBounds;
    private readonly CaptureRegion _captureBounds;
    private NativeMethods.NativePoint _start;
    private bool _selecting;
    private bool _reported;

    public RegionSelectionWindow(Rectangle screenBounds)
    {
        AppLog.Write($"RegionSelectionWindow constructor {screenBounds}");
        InitializeComponent();
        _screenBounds = screenBounds;
        _captureBounds = new CaptureRegion(screenBounds.Left, screenBounds.Top, screenBounds.Width, screenBounds.Height);
        Width = screenBounds.Width;
        Height = screenBounds.Height;
        Left = screenBounds.Left;
        Top = screenBounds.Top;
        InstructionText.Text = Strings.Get("SelectingStatus");
        Loaded += OnLoaded;
        Closed += OnClosed;
    }

    public event EventHandler<CaptureRegion?>? SelectionCompleted;

    protected override void OnSourceInitialized(EventArgs e)
    {
        AppLog.Write("RegionSelectionWindow SourceInitialized enter");
        base.OnSourceInitialized(e);
        var hwnd = new WindowInteropHelper(this).Handle;
        NativeMethods.SetWindowPos(
            hwnd,
            NativeMethods.HwndTopmost,
            _screenBounds.Left,
            _screenBounds.Top,
            _screenBounds.Width,
            _screenBounds.Height,
            NativeMethods.SwpShowWindow);
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        AppLog.Write($"RegionSelectionWindow Loaded actual={ActualWidth}x{ActualHeight}");
        UpdateSelection(_captureBounds with { Width = 0, Height = 0 });
        Activate();
    }

    private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (!NativeMethods.GetCursorPos(out _start))
        {
            return;
        }

        _selecting = true;
        Mouse.Capture(this);
        UpdateSelection(_captureBounds with { Width = 0, Height = 0 });
        e.Handled = true;
    }

    private void Window_MouseMove(object sender, MouseEventArgs e)
    {
        if (!_selecting || !NativeMethods.GetCursorPos(out var current))
        {
            return;
        }

        UpdateSelection(CaptureRegion.FromPoints(_start.X, _start.Y, current.X, current.Y).Intersect(_captureBounds));
        e.Handled = true;
    }

    private void Window_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (!_selecting)
        {
            return;
        }

        _selecting = false;
        ReleaseMouseCapture();
        if (!NativeMethods.GetCursorPos(out var current))
        {
            Report(null);
            return;
        }

        var region = CaptureRegion.FromPoints(_start.X, _start.Y, current.X, current.Y).Intersect(_captureBounds);
        Report(region.IsValid && region.Width >= 4 && region.Height >= 4 ? region : null);
        e.Handled = true;
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            Report(null);
            e.Handled = true;
        }
    }

    private void UpdateSelection(CaptureRegion region)
    {
        var dpi = VisualTreeHelper.GetDpi(this);
        var scaleX = dpi.DpiScaleX;
        var scaleY = dpi.DpiScaleY;
        var localLeft = (region.X - _screenBounds.Left) / scaleX;
        var localTop = (region.Y - _screenBounds.Top) / scaleY;
        var localWidth = region.Width / scaleX;
        var localHeight = region.Height / scaleY;
        var viewWidth = _screenBounds.Width / scaleX;
        var viewHeight = _screenBounds.Height / scaleY;

        if (!region.IsValid)
        {
            TopDim.Height = viewHeight;
            TopDim.Margin = new Thickness(0);
            BottomDim.Height = 0;
            LeftDim.Width = 0;
            RightDim.Width = 0;
            SelectionBorder.Visibility = Visibility.Collapsed;
            return;
        }

        var bottomSpace = Math.Max(0, viewHeight - localTop - localHeight);
        TopDim.Height = Math.Max(0, localTop);
        TopDim.Margin = new Thickness(0);
        BottomDim.Height = bottomSpace;
        BottomDim.Margin = new Thickness(0);
        LeftDim.Width = Math.Max(0, localLeft);
        LeftDim.Margin = new Thickness(0, localTop, 0, bottomSpace);
        RightDim.Width = Math.Max(0, viewWidth - localLeft - localWidth);
        RightDim.Margin = new Thickness(0, localTop, 0, bottomSpace);
        SelectionBorder.Margin = new Thickness(localLeft, localTop, 0, 0);
        SelectionBorder.Width = localWidth;
        SelectionBorder.Height = localHeight;
        SelectionBorder.Visibility = Visibility.Visible;
    }

    private void Report(CaptureRegion? region)
    {
        AppLog.Write($"RegionSelectionWindow Report {region?.ToString() ?? "null"}");
        if (_reported)
        {
            return;
        }

        _reported = true;
        _selecting = false;
        ReleaseMouseCapture();
        SelectionCompleted?.Invoke(this, region);
        Close();
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        if (!_reported)
        {
            _reported = true;
            SelectionCompleted?.Invoke(this, null);
        }
    }
}
