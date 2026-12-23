using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MiaoCap.Core.Annotation;
using MiaoCap.Utilities;
using DrawingColor = System.Drawing.Color;
using DrawingColorTranslator = System.Drawing.ColorTranslator;
using WinFormsColorDialog = System.Windows.Forms.ColorDialog;

namespace MiaoCap.Views;

public partial class AnnotationToolBar : UserControl
{
    public AnnotationToolBar()
    {
        InitializeComponent();
        DataContext = this;
        UpdateToolButtonStates();
    }

    public event EventHandler<AnnotationTool>? ToolSelected;
    public event EventHandler<string>? ColorChanged;
    public event EventHandler<double>? FontSizeChanged;
    public event EventHandler? UndoRequested;
    public event EventHandler? ClearRequested;
    public event EventHandler? DoneRequested;

    public AnnotationTool CurrentTool { get; private set; } = AnnotationTool.Arrow;
    public string CurrentColor { get; private set; } = "#E53935";
    public double TextFontSize { get; private set; } = 24;

    public string ColorText => Strings.Get("Color");
    public string FontSizeText => Strings.Get("FontSize");
    public string ArrowText => Strings.Get("Arrow");
    public string LineText => Strings.Get("Line");
    public string RectangleText => Strings.Get("Rectangle");
    public string TextText => Strings.Get("Text");
    public string PenText => Strings.Get("Pen");
    public string OcclusionText => Strings.Get("Occlusion");
    public string UndoText => Strings.Get("Undo");
    public string ClearText => Strings.Get("Clear");
    public string DoneText => Strings.Get("Done");

    private void Color_Click(object sender, RoutedEventArgs e)
    {
        using var dialog = new WinFormsColorDialog
        {
            FullOpen = true,
            Color = DrawingColorTranslator.FromHtml(CurrentColor)
        };
        if (dialog.ShowDialog() != System.Windows.Forms.DialogResult.OK)
        {
            return;
        }

        CurrentColor = $"#{dialog.Color.R:X2}{dialog.Color.G:X2}{dialog.Color.B:X2}";
        SelectColor(CurrentColor);
    }

    public void SelectColor(string color)
    {
        var parsed = (System.Windows.Media.Color?)System.Windows.Media.ColorConverter.ConvertFromString(color)
            ?? throw new ArgumentException("Invalid annotation color.", nameof(color));
        CurrentColor = $"#{parsed.R:X2}{parsed.G:X2}{parsed.B:X2}";
        ColorSwatch.Fill = new SolidColorBrush(parsed);
        ColorChanged?.Invoke(this, CurrentColor);
    }

    private void FontSizeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (FontSizeCombo.SelectedItem is ComboBoxItem { Tag: string raw } &&
            double.TryParse(raw, System.Globalization.CultureInfo.InvariantCulture, out var size))
        {
            TextFontSize = size;
            FontSizeChanged?.Invoke(this, size);
        }
    }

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
        SetToolButtonStyle(ArrowToolButton, AnnotationTool.Arrow);
        SetToolButtonStyle(RectangleToolButton, AnnotationTool.Rectangle);
        SetToolButtonStyle(TextToolButton, AnnotationTool.Text);
        SetToolButtonStyle(PenToolButton, AnnotationTool.Pen);
        SetToolButtonStyle(OcclusionToolButton, AnnotationTool.Occlusion);
    }

    private void SetToolButtonStyle(Button button, AnnotationTool tool)
    {
        var resourceKey = CurrentTool == tool ? "CompactSnapshotActiveToolButton" : "CompactSnapshotToolButton";
        button.Style = (Style)FindResource(resourceKey);
    }

    private void Undo_Click(object sender, RoutedEventArgs e) => UndoRequested?.Invoke(this, EventArgs.Empty);

    private void Clear_Click(object sender, RoutedEventArgs e) => ClearRequested?.Invoke(this, EventArgs.Empty);

    private void Done_Click(object sender, RoutedEventArgs e) => DoneRequested?.Invoke(this, EventArgs.Empty);
}
