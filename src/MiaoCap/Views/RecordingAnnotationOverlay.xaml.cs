using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using MiaoCap.Core;
using MiaoCap.Core.Annotation;
using MiaoCap.Utilities;

namespace MiaoCap.Views;

public partial class RecordingAnnotationOverlay : Window
{
    private readonly CaptureRegion _region;
    private readonly AppSettings _settings;
    private readonly AnnotationToolBarWindow _toolBarWindow;

    public RecordingAnnotationOverlay(CaptureRegion region, AnnotationDocument document, AppSettings settings)
    {
        InitializeComponent();
        _region = region;
        _settings = settings;
        Width = region.Width;
        Height = region.Height;
        Left = region.X;
        Top = region.Y;
        Canvas.Document = document;
        _toolBarWindow = new AnnotationToolBarWindow(region, settings);
        _toolBarWindow.ToolSelected += (_, tool) =>
        {
            Canvas.Tool = tool;
            Canvas.AnnotationEnabled = true;
            if (tool == AnnotationTool.Text)
            {
                Canvas.ShowTextEditorAtCenter();
            }
        };
        Canvas.Tool = _toolBarWindow.CurrentTool;
        Canvas.AnnotationEnabled = false;
        Canvas.AnnotationEnabledChanged += (_, _) => IsHitTestVisible = Canvas.AnnotationEnabled;
        Canvas.Color = _toolBarWindow.CurrentColor;
        Canvas.TextFontSize = _toolBarWindow.TextFontSize;
        _toolBarWindow.ColorChanged += (_, color) => Canvas.Color = color;
        _toolBarWindow.FontSizeChanged += (_, size) => Canvas.TextFontSize = size;
        _toolBarWindow.UndoRequested += (_, _) =>
        {
            document.Undo();
            Canvas.Redraw();
        };
        _toolBarWindow.ClearRequested += (_, _) =>
        {
            document.Clear();
            Canvas.Redraw();
        };
        _toolBarWindow.DoneRequested += (_, _) => DoneRequested?.Invoke(this, EventArgs.Empty);
        Loaded += OnLoaded;
    }

    public event EventHandler? DoneRequested;

    public void InitializeHidden()
    {
        Show();
        UpdateLayout();
        Hide();
    }

    public (float X, float Y) GetAnnotationScale()
    {
        if (Canvas.ActualWidth <= 0 || Canvas.ActualHeight <= 0)
        {
            return (1f, 1f);
        }

        return ((float)(_region.Width / Canvas.ActualWidth), (float)(_region.Height / Canvas.ActualHeight));
    }

    public void ShowAnnotation()
    {
        IsHitTestVisible = Canvas.AnnotationEnabled;
        if (!IsVisible)
        {
            Show();
        }

        PositionOverRegion();
        UpdateLayout();
        var dpi = VisualTreeHelper.GetDpi(this);
        Canvas.Width = _region.Width / dpi.DpiScaleX;
        Canvas.Height = _region.Height / dpi.DpiScaleY;
        Canvas.RefreshLayout();
        Topmost = true;
        Activate();
        if (!_toolBarWindow.IsVisible)
        {
            _toolBarWindow.Show();
        }

        _toolBarWindow.ShowToolbar();
    }

    public void HideAnnotation()
    {
        IsHitTestVisible = false;
        Hide();
        _toolBarWindow.Suspend();
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        PositionOverRegion();
        var dpi = VisualTreeHelper.GetDpi(this);
        Canvas.Width = _region.Width / dpi.DpiScaleX;
        Canvas.Height = _region.Height / dpi.DpiScaleY;
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var hwnd = new WindowInteropHelper(this).Handle;
        NativeMethods.SetWindowDisplayAffinity(hwnd, 0x11);
        PositionOverRegion();
    }

    private void PositionOverRegion()
    {
        if (!IsLoaded)
        {
            return;
        }

        NativeMethods.SetWindowPos(
            new WindowInteropHelper(this).Handle,
            NativeMethods.HwndTopmost,
            _region.X,
            _region.Y,
            _region.Width,
            _region.Height,
            NativeMethods.SwpShowWindow);
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            DoneRequested?.Invoke(this, EventArgs.Empty);
            e.Handled = true;
        }
    }
}
