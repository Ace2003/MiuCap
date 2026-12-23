using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MiaoCap.Core.Annotation;
using MiaoCap.Utilities;
using WpfPoint = System.Windows.Point;

namespace MiaoCap.Views;

public partial class AnnotationTextEditor : UserControl
{
    private bool _pressPending;
    private bool _dragging;
    private bool _capturing;
    private WpfPoint _pressCanvasPoint;
    private double _pressLeft;
    private double _pressTop;

    public AnnotationTextEditor()
    {
        InitializeComponent();
        AutomationProperties.SetName(Editor, Strings.Get("TextInput"));
        Width = 120;
        Height = 44;
    }

    public event EventHandler<(AnnotationPoint Position, string Text)>? CommitRequested;
    public event EventHandler? CancelRequested;

    public WpfPoint TextOffset => new(
        Editor.Padding.Left + Editor.BorderThickness.Left,
        Editor.Padding.Top + Editor.BorderThickness.Top);

    public AnnotationPoint TextOrigin => new(
        (float)(Canvas.GetLeft(this) + TextOffset.X),
        (float)(Canvas.GetTop(this) + TextOffset.Y));

    public void Reset()
    {
        Editor.Text = string.Empty;
        Width = 120;
        Height = 44;
        Visibility = Visibility.Visible;
    }

    public void FocusEditor()
    {
        Editor.Focus();
        Editor.SelectAll();
    }

    internal void PrepareDrag(WpfPoint canvasPointer)
    {
        if (Parent is not Canvas)
        {
            return;
        }

        _pressCanvasPoint = canvasPointer;
        _pressLeft = Canvas.GetLeft(this);
        _pressTop = Canvas.GetTop(this);
        _pressPending = true;
    }

    internal bool DragTo(WpfPoint canvasPointer)
    {
        if (_capturing || Parent is not Canvas host)
        {
            return false;
        }

        if (_pressPending)
        {
            var deltaX = canvasPointer.X - _pressCanvasPoint.X;
            var deltaY = canvasPointer.Y - _pressCanvasPoint.Y;
            if (deltaX * deltaX + deltaY * deltaY < 9)
            {
                return false;
            }

            _pressPending = false;
            _dragging = true;
            _capturing = true;
            if (!CaptureMouse())
            {
                _dragging = false;
                _capturing = false;
                return false;
            }

            _capturing = false;
        }

        if (!_dragging)
        {
            return false;
        }

        var left = _pressLeft + canvasPointer.X - _pressCanvasPoint.X;
        var top = _pressTop + canvasPointer.Y - _pressCanvasPoint.Y;
        var maxLeft = Math.Max(0, host.ActualWidth - Width);
        var maxTop = Math.Max(0, host.ActualHeight - Height);
        Canvas.SetLeft(this, Math.Clamp(left, 0, maxLeft));
        Canvas.SetTop(this, Math.Clamp(top, 0, maxTop));
        return true;
    }

    internal void EndDrag()
    {
        _pressPending = false;
        _dragging = false;
        if (IsMouseCaptured)
        {
            ReleaseMouseCapture();
        }

        Editor.Focus();
    }

    private void Editor_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed)
        {
            return;
        }

        PrepareDrag(e.GetPosition(Parent is Canvas canvas ? canvas : this));
        Editor.Focus();
    }

    private void Editor_PreviewMouseMove(object sender, MouseEventArgs e)
    {
        if (DragTo(e.GetPosition(Parent is Canvas canvas ? canvas : this)))
        {
            e.Handled = true;
        }
    }

    private void Editor_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (_dragging)
        {
            EndDrag();
            e.Handled = true;
        }
        else
        {
            _pressPending = false;
        }
    }

    private void Editor_LostMouseCapture(object sender, MouseEventArgs e)
    {
        if (!ReferenceEquals(sender, this))
        {
            return;
        }

        _pressPending = false;
        _dragging = false;
    }

    private void Editor_TextChanged(object sender, TextChangedEventArgs e)
    {
        var text = string.IsNullOrEmpty(Editor.Text) ? "Miu" : Editor.Text;
        var formatted = new FormattedText(
            text,
            CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight,
            new Typeface("Segoe UI"),
            FontSize,
            System.Windows.Media.Brushes.Red,
            VisualTreeHelper.GetDpi(this).PixelsPerDip);
        Width = Math.Clamp(formatted.Width + 16, 120, 360);
        Height = Math.Clamp(formatted.Height + 12, 44, 72);
        ClampToHost();
    }

    private void ClampToHost()
    {
        if (Parent is not Canvas host)
        {
            return;
        }

        var left = double.IsNaN(Canvas.GetLeft(this)) ? 0 : Canvas.GetLeft(this);
        var top = double.IsNaN(Canvas.GetTop(this)) ? 0 : Canvas.GetTop(this);
        Canvas.SetLeft(this, Math.Clamp(left, 0, Math.Max(0, host.ActualWidth - Width)));
        Canvas.SetTop(this, Math.Clamp(top, 0, Math.Max(0, host.ActualHeight - Height)));
    }

    private void Editor_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            if (string.IsNullOrWhiteSpace(Editor.Text))
            {
                CancelEditor();
            }
            else
            {
                Commit();
            }

            e.Handled = true;
        }
        else if (e.Key == Key.Escape)
        {
            Cancel();
            e.Handled = true;
        }
    }

    private void Editor_LostFocus(object sender, RoutedEventArgs e)
    {
        Dispatcher.BeginInvoke(() =>
        {
            if (Visibility == Visibility.Visible && !IsKeyboardFocusWithin && !IsMouseOver)
            {
                Commit();
            }
        });
    }

    private void Commit()
    {
        var text = Editor.Text.Trim();
        if (!string.IsNullOrWhiteSpace(text))
        {
            CommitRequested?.Invoke(this, (TextOrigin, text));
        }
    }

    public void CancelEditor() => CancelRequested?.Invoke(this, EventArgs.Empty);

    private void Cancel() => CancelEditor();
}
