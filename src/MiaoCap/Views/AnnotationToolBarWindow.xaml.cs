using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using MiaoCap.Core;
using MiaoCap.Core.Annotation;
using MiaoCap.Utilities;

namespace MiaoCap.Views;

public partial class AnnotationToolBarWindow : Window
{
    private readonly CaptureRegion _region;
    private readonly DispatcherTimer _autoHideTimer;
    private readonly DispatcherTimer _revealTimer;
    private bool _toolbarVisible;
    private bool _revealArmed;
    private double _toolbarLeft = double.NaN;
    private double _toolbarDragStartX;
    private double _toolbarDragStartLeft;
    private bool _isDraggingToolbar;

    public AnnotationToolBarWindow(CaptureRegion region, AppSettings settings)
    {
        InitializeComponent();
        _region = region;
        ToolBar.ToolSelected += (_, tool) =>
        {
            NoteActivity();
            ToolSelected?.Invoke(this, tool);
        };
        ToolBar.ColorChanged += (_, color) =>
        {
            NoteActivity();
            ColorChanged?.Invoke(this, color);
        };
        ToolBar.FontSizeChanged += (_, size) =>
        {
            NoteActivity();
            FontSizeChanged?.Invoke(this, size);
        };
        ToolBar.UndoRequested += (_, _) =>
        {
            NoteActivity();
            UndoRequested?.Invoke(this, EventArgs.Empty);
        };
        ToolBar.ClearRequested += (_, _) =>
        {
            NoteActivity();
            ClearRequested?.Invoke(this, EventArgs.Empty);
        };
        ToolBar.DoneRequested += (_, _) =>
        {
            NoteActivity();
            DoneRequested?.Invoke(this, EventArgs.Empty);
        };
        _autoHideTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(2500)
        };
        _autoHideTimer.Tick += (_, _) => HideToolbar();
        _revealTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(80)
        };
        _revealTimer.Tick += (_, _) => RevealToolbarIfCursorAtTopCenter();
        Loaded += OnLoaded;
        Closed += OnClosed;
    }

    public event EventHandler<AnnotationTool>? ToolSelected;
    public event EventHandler<string>? ColorChanged;
    public event EventHandler<double>? FontSizeChanged;
    public event EventHandler? UndoRequested;
    public event EventHandler? ClearRequested;
    public event EventHandler? DoneRequested;

    public AnnotationTool CurrentTool => ToolBar.CurrentTool;
    public string CurrentColor => ToolBar.CurrentColor;
    public double TextFontSize => ToolBar.TextFontSize;

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        PositionTopCenter();
        ShowToolbar();
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var hwnd = new WindowInteropHelper(this).Handle;
        NativeMethods.SetWindowDisplayAffinity(hwnd, 0x11);
        var style = NativeMethods.GetWindowLong(hwnd, -20);
        style |= NativeMethods.WsExToolWindow;
        NativeMethods.SetWindowLong(hwnd, -20, style);
    }

    public void PositionOutsideRegion(CaptureRegion region) => PositionTopCenter();

    public void PositionTopCenter()
    {
        if (!IsLoaded)
        {
            return;
        }

        var dpi = VisualTreeHelper.GetDpi(this);
        var width = ActualWidth * dpi.DpiScaleX;
        var virtualLeft = SystemParameters.VirtualScreenLeft;
        var virtualTop = SystemParameters.VirtualScreenTop;
        var x = virtualLeft + (SystemParameters.VirtualScreenWidth - width) / 2;
        var y = virtualTop + 8;
        _toolbarLeft = x / dpi.DpiScaleX;
        NativeMethods.SetWindowPos(
            new WindowInteropHelper(this).Handle,
            NativeMethods.HwndTopmost,
            (int)x,
            (int)y,
            0, 0,
            NativeMethods.SwpNoSize | NativeMethods.SwpNoActivate | NativeMethods.SwpShowWindow);
    }

    private void PositionAtLeft(double left)
    {
        if (!IsLoaded)
        {
            return;
        }

        var dpi = VisualTreeHelper.GetDpi(this);
        var width = ActualWidth * dpi.DpiScaleX;
        var minLeft = SystemParameters.VirtualScreenLeft / dpi.DpiScaleX;
        var maxLeft = (SystemParameters.VirtualScreenLeft + SystemParameters.VirtualScreenWidth - width) / dpi.DpiScaleX;
        _toolbarLeft = Math.Clamp(left, minLeft, Math.Max(minLeft, maxLeft));
        var y = SystemParameters.VirtualScreenTop + 8;
        NativeMethods.SetWindowPos(
            new WindowInteropHelper(this).Handle,
            NativeMethods.HwndTopmost,
            (int)(_toolbarLeft * dpi.DpiScaleX),
            (int)y,
            0, 0,
            NativeMethods.SwpNoSize | NativeMethods.SwpNoActivate | NativeMethods.SwpShowWindow);
    }

    public void ShowToolbar()
    {
        if (!IsVisible)
        {
            Show();
        }

        _toolbarVisible = true;
        _revealArmed = false;
        IsHitTestVisible = true;
        if (double.IsNaN(_toolbarLeft))
        {
            PositionTopCenter();
        }
        else
        {
            PositionAtLeft(_toolbarLeft);
        }

        _revealTimer.Stop();
        NoteActivity();
    }

    public void HideToolbar()
    {
        if (!_toolbarVisible)
        {
            return;
        }

        _toolbarVisible = false;
        _revealArmed = false;
        IsHitTestVisible = false;
        Hide();
        _autoHideTimer.Stop();
        _revealTimer.Start();
    }

    public void Suspend()
    {
        _autoHideTimer.Stop();
        _revealTimer.Stop();
        _toolbarVisible = false;
        _revealArmed = false;
        Hide();
    }

    private void ToolbarWindow_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton != MouseButton.Left || IsInsideInteractiveElement(e.OriginalSource as DependencyObject))
        {
            return;
        }

        if (NativeMethods.GetCursorPos(out var cursor))
        {
            BeginToolbarDrag(cursor.X / VisualTreeHelper.GetDpi(this).DpiScaleX);
            CaptureMouse();
            e.Handled = true;
        }
    }

    private void ToolbarWindow_PreviewMouseMove(object sender, MouseEventArgs e)
    {
        NoteActivity();
        if (!_isDraggingToolbar || !NativeMethods.GetCursorPos(out var cursor))
        {
            return;
        }

        DragToolbarTo(cursor.X / VisualTreeHelper.GetDpi(this).DpiScaleX);
        e.Handled = true;
    }

    private void ToolbarWindow_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (!_isDraggingToolbar)
        {
            return;
        }

        EndToolbarDrag();
        e.Handled = true;
    }

    private void ToolbarWindow_LostMouseCapture(object sender, MouseEventArgs e)
    {
        if (ReferenceEquals(sender, this))
        {
            EndToolbarDrag();
        }
    }

    internal void BeginToolbarDrag(double x)
    {
        _toolbarDragStartX = x;
        _toolbarDragStartLeft = _toolbarLeft;
        _isDraggingToolbar = true;
    }

    internal void DragToolbarTo(double x)
    {
        if (!_isDraggingToolbar)
        {
            return;
        }

        PositionAtLeft(_toolbarDragStartLeft + x - _toolbarDragStartX);
    }

    internal void EndToolbarDrag()
    {
        _isDraggingToolbar = false;
        if (IsMouseCaptured)
        {
            ReleaseMouseCapture();
        }
    }

    private void ToolbarWindow_Deactivated(object? sender, EventArgs e) => HideToolbar();

    private static bool IsInsideInteractiveElement(DependencyObject? source)
    {
        var current = source;
        while (current is not null)
        {
            if (current is System.Windows.Controls.Button or System.Windows.Controls.ComboBox or System.Windows.Controls.ComboBoxItem)
            {
                return true;
            }

            current = current is Visual or System.Windows.Media.Media3D.Visual3D
                ? VisualTreeHelper.GetParent(current)
                : null;
        }

        return false;
    }

    private void NoteActivity()
    {
        _autoHideTimer.Stop();
        if (_toolbarVisible)
        {
            _autoHideTimer.Start();
        }
    }

    private void RevealToolbarIfCursorAtTopCenter()
    {
        if (!NativeMethods.GetCursorPos(out var cursor))
        {
            return;
        }

        var dpi = VisualTreeHelper.GetDpi(this);
        var toolbarCenterX = (_toolbarLeft + ActualWidth / 2) * dpi.DpiScaleX;
        var revealHalfWidth = Math.Max(140, ActualWidth * dpi.DpiScaleX / 2);
        var cursorAtToolbarEdge = cursor.Y <= SystemParameters.VirtualScreenTop + 12 && Math.Abs(cursor.X - toolbarCenterX) <= revealHalfWidth;
        if (!cursorAtToolbarEdge)
        {
            _revealArmed = true;
            return;
        }

        if (_revealArmed)
        {
            ShowToolbar();
        }
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        _autoHideTimer.Stop();
        _revealTimer.Stop();
    }
}
