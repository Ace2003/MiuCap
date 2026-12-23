using System.Windows;
using System.Windows.Controls;
using MiaoCap.Core.Annotation;
using MiaoCap.Utilities;

namespace MiaoCap.Views;

public partial class ScreenshotToolBar : UserControl
{
    public ScreenshotToolBar()
    {
        InitializeComponent();
        DataContext = this;
        UpdateToolButtonStates();
    }

    public event EventHandler<AnnotationTool>? ToolSelected;
    public event EventHandler? UndoRequested;
    public event EventHandler? CopyRequested;
    public event EventHandler? SaveAsRequested;

    public AnnotationTool CurrentTool { get; private set; } = AnnotationTool.Move;
    public string CurrentColor { get; } = "#E53935";
    public double TextFontSize { get; } = 24;

    public string MoveText => Strings.Get("Move");
    public string ArrowText => Strings.Get("Arrow");
    public string PenText => Strings.Get("Pen");
    public string RectangleText => Strings.Get("Rectangle");
    public string TextText => Strings.Get("Text");
    public string OcclusionText => Strings.Get("Occlusion");
    public string UndoText => Strings.Get("Undo");
    public string CopyText => Strings.Get("Copy");
    public string SaveAsText => Strings.Get("SaveAs");

    private void Tool_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: AnnotationTool tool })
        {
            CurrentTool = tool;
            UpdateToolButtonStates();
            ToolSelected?.Invoke(this, tool);
        }
    }

    private void UpdateToolButtonStates()
    {
        SetToolButtonStyle(MoveToolButton, AnnotationTool.Move);
        SetToolButtonStyle(ArrowToolButton, AnnotationTool.Arrow);
        SetToolButtonStyle(PenToolButton, AnnotationTool.Pen);
        SetToolButtonStyle(RectangleToolButton, AnnotationTool.Rectangle);
        SetToolButtonStyle(TextToolButton, AnnotationTool.Text);
        SetToolButtonStyle(OcclusionToolButton, AnnotationTool.Occlusion);
    }

    private void SetToolButtonStyle(Button button, AnnotationTool tool)
    {
        button.Style = (Style)FindResource(CurrentTool == tool ? "SnapshotActiveToolButton" : "SnapshotToolButton");
    }

    private void Undo_Click(object sender, RoutedEventArgs e) => UndoRequested?.Invoke(this, EventArgs.Empty);

    private void Copy_Click(object sender, RoutedEventArgs e) => CopyRequested?.Invoke(this, EventArgs.Empty);

    private void SaveAs_Click(object sender, RoutedEventArgs e) => SaveAsRequested?.Invoke(this, EventArgs.Empty);
}
