using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MiaoCap.Core.Annotation;

namespace MiaoCap.Views;

public partial class AnnotationCanvas : UserControl
{
    private bool _annotationEnabled = true;

    public AnnotationCanvas()
    {
        InitializeComponent();
        Surface.TextInputRequested += OnTextInputRequested;
        SizeChanged += (_, _) => Dispatcher.BeginInvoke(SyncSurfaceSize);
        AnnotationEnabled = false;
    }

    public event EventHandler? AnnotationEnabledChanged;

    public bool AnnotationEnabled
    {
        get => _annotationEnabled;
        set
        {
            if (_annotationEnabled == value)
            {
                return;
            }

            _annotationEnabled = value;
            Surface.IsHitTestVisible = value;
            Surface.Cursor = value ? Cursors.Cross : Cursors.Arrow;
            AnnotationEnabledChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public void RefreshLayout()
    {
        SyncSurfaceSize();
        RootGrid.UpdateLayout();
        Surface.Redraw();
    }

    private void SyncSurfaceSize()
    {
        Surface.Width = ActualWidth;
        Surface.Height = ActualHeight;
        Surface.Redraw();
    }

    public AnnotationDocument? Document
    {
        get => Surface.Document;
        set => Surface.Document = value;
    }

    public AnnotationTool Tool
    {
        get => Surface.Tool;
        set
        {
            Surface.Tool = value;
            if (value == AnnotationTool.Move)
            {
                AnnotationEnabled = false;
            }
        }
    }

    public string Color
    {
        get => Surface.Color;
        set => Surface.Color = value;
    }

    public double Thickness
    {
        get => Surface.Thickness;
        set => Surface.Thickness = value;
    }

    public double TextFontSize
    {
        get => Surface.FontSize;
        set
        {
            Surface.FontSize = value;
            TextEditor.FontSize = value;
        }
    }

    public void Redraw() => Surface.Redraw();

    private void OnTextInputRequested(object? sender, AnnotationPoint position) => OpenTextEditor(position);

    internal void ShowTextEditorAtCenter() => OpenTextEditor(null);

    private void OpenTextEditor(AnnotationPoint? position)
    {
        TextEditor.Reset();
        TextEditor.UpdateLayout();
        if (position is AnnotationPoint requestedPosition)
        {
            MoveTextEditorTo(requestedPosition);
        }
        else
        {
            SetTextEditorTopLeft(
                (ActualWidth - TextEditor.Width) / 2,
                (ActualHeight - TextEditor.Height) / 2);
        }

        TextEditor.FocusEditor();
    }

    internal void MoveTextEditorTo(AnnotationPoint position)
    {
        var offset = TextEditor.TextOffset;
        SetTextEditorTopLeft(position.X - offset.X, position.Y - offset.Y);
    }

    private void SetTextEditorTopLeft(double left, double top)
    {
        var maxLeft = Math.Max(0, ActualWidth - TextEditor.Width);
        var maxTop = Math.Max(0, ActualHeight - TextEditor.Height);
        Canvas.SetLeft(TextEditor, Math.Clamp(left, 0, maxLeft));
        Canvas.SetTop(TextEditor, Math.Clamp(top, 0, maxTop));
    }

    private void Canvas_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (TextEditor.Visibility != Visibility.Visible)
        {
            return;
        }

        TextEditor.CancelEditor();
        e.Handled = true;
    }

    private void TextEditor_CommitRequested(object? sender, (AnnotationPoint Position, string Text) e)
    {
        Surface.AddText(e.Position, e.Text);
        TextEditor.Visibility = Visibility.Collapsed;
        Surface.Focus();
    }

    private void TextEditor_CancelRequested(object? sender, EventArgs e)
    {
        TextEditor.Visibility = Visibility.Collapsed;
        Surface.Focus();
    }
}
