using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;
using MiaoCap.Core;
using MiaoCap.Utilities;
using BitmapSource = System.Windows.Media.Imaging.BitmapSource;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;

namespace MiaoCap.Views;

public partial class ScreenshotPreviewWindow : Window
{
    private BitmapSource _image;
    private readonly string _filePath;
    private readonly Action _closed;
    private readonly AppSettings _settings;
    private bool _handledClose;

    public ScreenshotPreviewWindow(BitmapSource image, string filePath, AppSettings settings, Action closed)
    {
        InitializeComponent();
        MaximizeButton.ToolTip = Strings.Get("MaximizeRestore");
        AutomationProperties.SetName(MaximizeButton, Strings.Get("MaximizeRestore"));
        _image = image;
        _filePath = filePath;
        _closed = closed;
        _settings = settings;
        PreviewImage.Source = image;
        PreviewMiu.AnimationsEnabled = settings.AnimationsEnabled;
        AnnotateButton.Content = Strings.Get("AnnotateTooltip");
        FilePathText.Text = filePath;
        DataContext = new PreviewTextViewModel();
        Loaded += OnLoaded;
        Closed += OnClosed;
        StateChanged += (_, _) => UpdateMaximizeIcon();
    }

    public string ScreenshotStatusText => Strings.Get("ScreenshotStatus");
    public string CopyText => Strings.Get("Copy");
    public string SaveAsText => Strings.Get("SaveAs");
    public string CloseText => Strings.Get("Close");
    public string AnnotateText => Strings.Get("AnnotateTooltip");
    public string AnnotateTooltip => Strings.Get("AnnotateTooltip");

    public event EventHandler? AnnotationRequested;

    public void BeginAnnotation()
    {
        var window = new ScreenshotAnnotationWindow(_image, _settings)
        {
            Owner = this
        };
        window.ShowDialog();
        if (window.ResultImage is not null)
        {
            _image = window.ResultImage;
            PreviewImage.Source = _image;
            FilePathText.Text = window.ResultPath ?? _filePath;
            StatusText.Text = Strings.Get("AnnotateStatus");
        }
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        PreviewMiu.PlayCapture();
        StatusText.Text = Strings.Get("SavedStatus");
    }

    private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton != MouseButton.Left || IsInsideButton(e.OriginalSource as DependencyObject))
        {
            return;
        }

        if (e.ClickCount == 2)
        {
            ToggleWindowState();
        }
        else
        {
            DragMove();
        }
    }

    private void Maximize_Click(object sender, RoutedEventArgs e) => ToggleWindowState();

    private void ToggleWindowState() =>
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

    private void UpdateMaximizeIcon() =>
        MaximizeIcon.Text = WindowState == WindowState.Maximized ? "❐" : "□";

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

    private void Miu_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        PreviewMiu.PlayBounce();
        AnnotationRequested?.Invoke(this, EventArgs.Empty);
    }

    private void Annotate_Click(object sender, RoutedEventArgs e)
    {
        PreviewMiu.PlayCapture();
        AnnotationRequested?.Invoke(this, EventArgs.Empty);
    }

    private void Copy_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            CopyToClipboard(_image);
            StatusText.Text = Strings.Get("SavedStatus");
        }
        catch (Exception exception)
        {
            StatusText.Text = exception.Message;
        }
    }

    private void SaveAs_Click(object sender, RoutedEventArgs e)
    {
        var suggestion = CreateSaveAsSuggestion(_filePath);
        var dialog = new SaveFileDialog
        {
            Title = Strings.Get("SaveAs"),
            Filter = "PNG image (*.png)|*.png",
            FileName = Path.GetFileName(suggestion),
            InitialDirectory = Path.GetDirectoryName(suggestion)
        };

        if (dialog.ShowDialog(this) == true)
        {
            try
            {
                var encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
                encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(_image));
                using var stream = System.IO.File.Create(dialog.FileName);
                encoder.Save(stream);
                StatusText.Text = dialog.FileName;
            }
            catch (Exception exception)
            {
                StatusText.Text = exception.Message;
            }
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            Close();
            e.Handled = true;
        }
    }

    internal static string CreateSaveAsSuggestion(string filePath)
    {
        var directory = string.IsNullOrWhiteSpace(Path.GetDirectoryName(filePath))
            ? Environment.CurrentDirectory
            : Path.GetDirectoryName(filePath)!;
        var stem = string.IsNullOrWhiteSpace(Path.GetFileNameWithoutExtension(filePath))
            ? "miao-cap"
            : Path.GetFileNameWithoutExtension(filePath);
        var extension = string.IsNullOrWhiteSpace(Path.GetExtension(filePath)) ? ".png" : Path.GetExtension(filePath);
        var candidate = Path.Combine(directory, $"{stem}-copy{extension}");
        var index = 2;
        while (File.Exists(candidate))
        {
            candidate = Path.Combine(directory, $"{stem}-copy-{index}{extension}");
            index++;
        }

        return candidate;
    }

    private static void CopyToClipboard(BitmapSource image)
    {
        Exception? lastError = null;
        for (var attempt = 0; attempt < 5; attempt++)
        {
            try
            {
                Clipboard.SetImage(image);
                return;
            }
            catch (COMException exception)
            {
                lastError = exception;
                System.Threading.Thread.Sleep(25);
            }
        }

        throw new InvalidOperationException("Clipboard is busy. Please try again.", lastError);
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        if (_handledClose)
        {
            return;
        }

        _handledClose = true;
        _closed();
    }

    private sealed class PreviewTextViewModel
    {
        public string ScreenshotStatusText => Strings.Get("ScreenshotStatus");
        public string CopyText => Strings.Get("Copy");
        public string SaveAsText => Strings.Get("SaveAs");
        public string CloseText => Strings.Get("Close");
        public string AnnotateText => Strings.Get("AnnotateTooltip");
        public string AnnotateTooltip => Strings.Get("AnnotateTooltip");
    }
}
