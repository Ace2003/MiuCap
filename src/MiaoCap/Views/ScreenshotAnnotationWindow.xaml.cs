using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using MiaoCap.Core;
using MiaoCap.Core.Annotation;
using MiaoCap.Services;
using MiaoCap.Utilities;
using WpfImaging = System.Windows.Interop.Imaging;

namespace MiaoCap.Views;

public partial class ScreenshotAnnotationWindow : Window
{
    private readonly BitmapSource _source;
    private readonly AppSettings _settings;
    private readonly AnnotationDocument _document = new();

    public ScreenshotAnnotationWindow(BitmapSource source, AppSettings settings)
    {
        InitializeComponent();
        CloseSnapshotButton.ToolTip = Strings.Get("CloseSnapshot");
        AutomationProperties.SetName(CloseSnapshotButton, Strings.Get("CloseSnapshot"));
        _source = source;
        _settings = settings;
        SourceImage.Source = source;
        CanvasHost.Width = source.PixelWidth;
        CanvasHost.Height = source.PixelHeight;
        Canvas.Document = _document;
        Canvas.Tool = SnapshotToolBar.CurrentTool;
        Canvas.AnnotationEnabled = false;
        Canvas.Color = SnapshotToolBar.CurrentColor;
        Canvas.TextFontSize = SnapshotToolBar.TextFontSize;
        SnapshotToolBar.ToolSelected += (_, tool) =>
        {
            Canvas.Tool = tool;
            Canvas.AnnotationEnabled = tool != AnnotationTool.Move;
            if (tool == AnnotationTool.Text)
            {
                Canvas.ShowTextEditorAtCenter();
            }
        };
        SnapshotToolBar.UndoRequested += (_, _) =>
        {
            _document.Undo();
            Canvas.Redraw();
        };
        SnapshotToolBar.CopyRequested += (_, _) => CopyAnnotatedImage();
        SnapshotToolBar.SaveAsRequested += (_, _) => SaveAnnotatedImageAs();
        SetSnapshotBounds();
    }

    public BitmapSource? ResultImage { get; private set; }

    public string? ResultPath { get; private set; }

    private void SetSnapshotBounds()
    {
        const double horizontalPadding = 32;
        const double verticalPadding = 32;
        const double toolbarHeight = 64;
        var workArea = SystemParameters.WorkArea;
        var maxImageWidth = Math.Max(240, workArea.Width * 0.75 - horizontalPadding);
        var maxImageHeight = Math.Max(180, workArea.Height * 0.75 - verticalPadding - toolbarHeight);
        var scale = Math.Min(maxImageWidth / _source.PixelWidth, maxImageHeight / _source.PixelHeight);
        var imageWidth = Math.Max(240, _source.PixelWidth * scale);
        var imageHeight = Math.Max(180, _source.PixelHeight * scale);
        Width = imageWidth + horizontalPadding;
        Height = imageHeight + verticalPadding + toolbarHeight;
        Left = workArea.Left + (workArea.Width - Width) / 2;
        Top = workArea.Top + (workArea.Height - Height) / 2;
    }

    private void SnapshotArea_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (Canvas.AnnotationEnabled || e.ChangedButton != MouseButton.Left || IsInsideButton(e.OriginalSource as DependencyObject))
        {
            return;
        }

        DragMove();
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

    private void Close_Click(object sender, RoutedEventArgs e) => Close();

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            Close();
            e.Handled = true;
        }
        else if (Keyboard.Modifiers.HasFlag(ModifierKeys.Control) && e.Key == Key.C)
        {
            CopyAnnotatedImage();
            e.Handled = true;
        }
        else if (Keyboard.Modifiers.HasFlag(ModifierKeys.Control) && e.Key == Key.S)
        {
            SaveAnnotatedImageAs();
            e.Handled = true;
        }
    }

    private void CopyAnnotatedImage()
    {
        try
        {
            ResultImage = RenderAnnotatedImage();
            Clipboard.SetImage(ResultImage);
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, exception.Message, "Miu Cap", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void SaveAnnotatedImageAs()
    {
        try
        {
            ResultImage = RenderAnnotatedImage();
            var directory = _settings.SaveDirectory;
            Directory.CreateDirectory(directory);
            var suggestion = Path.Combine(directory, $"miao-cap-{DateTime.Now:yyyyMMdd-HHmmss-fff}.png");
            var dialog = new SaveFileDialog
            {
                Title = Strings.Get("SaveAs"),
                Filter = "PNG image (*.png)|*.png",
                FileName = Path.GetFileName(suggestion),
                InitialDirectory = directory
            };
            if (dialog.ShowDialog(this) != true)
            {
                return;
            }

            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(ResultImage));
            using var stream = File.Create(dialog.FileName);
            encoder.Save(stream);
            ResultPath = dialog.FileName;
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, exception.Message, "Miu Cap", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private BitmapSource RenderAnnotatedImage()
    {
        using var original = ToBitmap(_source);
        using var annotated = new System.Drawing.Bitmap(original.Width, original.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        using (var graphics = System.Drawing.Graphics.FromImage(annotated))
        {
            graphics.DrawImageUnscaled(original, 0, 0);
            AnnotationRenderer.Draw(graphics, _document.Snapshot());
        }

        return ToBitmapSource(annotated);
    }

    private static System.Drawing.Bitmap ToBitmap(BitmapSource source)
    {
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(source));
        using var stream = new MemoryStream();
        encoder.Save(stream);
        stream.Position = 0;
        using var temporary = new System.Drawing.Bitmap(stream);
        return new System.Drawing.Bitmap(temporary);
    }

    private static BitmapSource ToBitmapSource(System.Drawing.Bitmap bitmap)
    {
        var handle = bitmap.GetHbitmap();
        try
        {
            var source = WpfImaging.CreateBitmapSourceFromHBitmap(
                handle,
                IntPtr.Zero,
                System.Windows.Int32Rect.Empty,
                BitmapSizeOptions.FromEmptyOptions());
            source.Freeze();
            return source;
        }
        finally
        {
            NativeMethods.DeleteObject(handle);
        }
    }
}
