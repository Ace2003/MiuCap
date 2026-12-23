using System.Drawing;
using System.Drawing.Imaging;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using MiaoCap.Core.Annotation;
using MiaoCap.Services;
using MiaoCap.Utilities;
using WpfImage = System.Windows.Controls.Image;
using DrawingPixelFormat = System.Drawing.Imaging.PixelFormat;

namespace MiaoCap.Views;

public sealed class AnnotationSurface : WpfImage
{
    private AnnotationShape? _currentShape;
    private AnnotationPoint _start;

    public static readonly DependencyProperty DocumentProperty = DependencyProperty.Register(
        nameof(Document),
        typeof(AnnotationDocument),
        typeof(AnnotationSurface),
        new PropertyMetadata(null, OnDocumentChanged));

    public static readonly DependencyProperty ToolProperty = DependencyProperty.Register(
        nameof(Tool),
        typeof(AnnotationTool),
        typeof(AnnotationSurface),
        new PropertyMetadata(AnnotationTool.Pen));

    public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
        nameof(Color),
        typeof(string),
        typeof(AnnotationSurface),
        new PropertyMetadata("#E53935", OnDocumentChanged));

    public static readonly DependencyProperty ThicknessProperty = DependencyProperty.Register(
        nameof(Thickness),
        typeof(double),
        typeof(AnnotationSurface),
        new PropertyMetadata(4d, OnDocumentChanged));

    public static readonly DependencyProperty FontSizeProperty = DependencyProperty.Register(
        nameof(FontSize),
        typeof(double),
        typeof(AnnotationSurface),
        new PropertyMetadata(24d, OnDocumentChanged));

    public AnnotationSurface()
    {
        Source = new WriteableBitmap(1, 1, 96, 96, PixelFormats.Pbgra32, null);
        Stretch = Stretch.Fill;
        IsHitTestVisible = true;
        Cursor = Cursors.Cross;
        MouseLeftButtonDown += OnMouseLeftButtonDown;
        MouseMove += OnMouseMove;
        MouseLeftButtonUp += OnMouseLeftButtonUp;
        LostMouseCapture += OnLostMouseCapture;
        SizeChanged += (_, _) => Redraw();
    }

    public event EventHandler<AnnotationPoint>? TextInputRequested;

    public AnnotationDocument? Document
    {
        get => (AnnotationDocument?)GetValue(DocumentProperty);
        set => SetValue(DocumentProperty, value);
    }

    public AnnotationTool Tool
    {
        get => (AnnotationTool)GetValue(ToolProperty);
        set => SetValue(ToolProperty, value);
    }

    public string Color
    {
        get => (string)GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    public double Thickness
    {
        get => (double)GetValue(ThicknessProperty);
        set => SetValue(ThicknessProperty, value);
    }

    public double FontSize
    {
        get => (double)GetValue(FontSizeProperty);
        set => SetValue(FontSizeProperty, value);
    }

    public void AddText(AnnotationPoint position, string text)
    {
        if (Document is null || string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        Document.Add(new TextShape(position, text, Color, Math.Max(12f, (float)FontSize)));
        Redraw();
    }

    public void Redraw()
    {
        var width = (int)Math.Ceiling(ActualWidth);
        var height = (int)Math.Ceiling(ActualHeight);
        if (width <= 0 || height <= 0)
        {
            return;
        }

        var shapes = Document?.Snapshot() ?? Array.Empty<AnnotationShape>();
        if (_currentShape is not null)
        {
            shapes = shapes.Append(_currentShape).ToArray();
        }

        using var bitmap = new System.Drawing.Bitmap(width, height, DrawingPixelFormat.Format32bppArgb);
        using (var graphics = System.Drawing.Graphics.FromImage(bitmap))
        {
            AnnotationRenderer.Draw(graphics, shapes);
        }

        var source = ToBitmapSource(bitmap);
        Source = source;
    }

    private static BitmapSource ToBitmapSource(System.Drawing.Bitmap bitmap)
    {
        var handle = bitmap.GetHbitmap();
        try
        {
            var source = System.Windows.Interop.Imaging.CreateBitmapSourceFromHBitmap(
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

    private static void OnDocumentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((AnnotationSurface)d).Redraw();

    private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (Document is null)
        {
            return;
        }

        var point = e.GetPosition(this);
        _start = new AnnotationPoint((float)point.X, (float)point.Y);
        if (Tool == AnnotationTool.Text)
        {
            TextInputRequested?.Invoke(this, _start);
            e.Handled = true;
            return;
        }

        _currentShape = Tool switch
        {
            AnnotationTool.Move => null,
            AnnotationTool.Arrow => new ArrowShape(_start, _start, Color, (float)Thickness),
            AnnotationTool.Line => new LineShape(_start, _start, Color, (float)Thickness),
            AnnotationTool.Rectangle => new RectangleShape(_start.X, _start.Y, 0, 0, Color, (float)Thickness),
            AnnotationTool.Pen => new PenShape(new[] { _start }, Color, (float)Thickness),
            AnnotationTool.Occlusion => new OcclusionShape(_start.X, _start.Y, 0, 0, Color),
            _ => null
        };
        Mouse.Capture(this);
        Redraw();
        e.Handled = true;
    }

    private void OnMouseMove(object sender, MouseEventArgs e)
    {
        if (_currentShape is null || !IsMouseCaptured)
        {
            return;
        }

        var position = e.GetPosition(this);
        var current = new AnnotationPoint((float)position.X, (float)position.Y);
        _currentShape = _currentShape switch
        {
            ArrowShape arrow => arrow with { End = current },
            LineShape line => line with { End = current },
            RectangleShape rectangle => NormalizeRectangle(rectangle, current),
            PenShape pen => new PenShape(pen.Points.Append(current), pen.Color, pen.Thickness),
            OcclusionShape occlusion => NormalizeOcclusion(occlusion, current),
            _ => _currentShape
        };
        Redraw();
        e.Handled = true;
    }

    private void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (_currentShape is null)
        {
            return;
        }

        var position = e.GetPosition(this);
        var current = new AnnotationPoint((float)position.X, (float)position.Y);
        _currentShape = _currentShape switch
        {
            ArrowShape arrow => arrow with { End = current },
            LineShape line => line with { End = current },
            RectangleShape rectangle => NormalizeRectangle(rectangle, current),
            PenShape pen when pen.Points.Count == 1 => new PenShape(pen.Points.Append(current), pen.Color, pen.Thickness),
            OcclusionShape occlusion => NormalizeOcclusion(occlusion, current),
            _ => _currentShape
        };
        Document?.Add(_currentShape);
        _currentShape = null;
        ReleaseMouseCapture();
        Redraw();
        e.Handled = true;
    }

    private void OnLostMouseCapture(object sender, MouseEventArgs e)
    {
        if (_currentShape is not null)
        {
            Document?.Add(_currentShape);
            _currentShape = null;
            Redraw();
        }
    }

    private static RectangleShape NormalizeRectangle(RectangleShape rectangle, AnnotationPoint current)
    {
        var left = Math.Min(rectangle.X, current.X);
        var top = Math.Min(rectangle.Y, current.Y);
        var width = Math.Abs(current.X - rectangle.X);
        var height = Math.Abs(current.Y - rectangle.Y);
        return rectangle with { X = left, Y = top, Width = width, Height = height };
    }

    private static OcclusionShape NormalizeOcclusion(OcclusionShape occlusion, AnnotationPoint current)
    {
        var left = Math.Min(occlusion.X, current.X);
        var top = Math.Min(occlusion.Y, current.Y);
        var width = Math.Abs(current.X - occlusion.X);
        var height = Math.Abs(current.Y - occlusion.Y);
        return occlusion with { X = left, Y = top, Width = width, Height = height };
    }

}
