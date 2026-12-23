using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using MiaoCap.Utilities;
using BitmapSource = System.Windows.Media.Imaging.BitmapSource;
using Int32Rect = System.Windows.Int32Rect;
using WpfImaging = System.Windows.Interop.Imaging;

namespace MiaoCap.Services;

public static class WatermarkService
{
    private static readonly object SyncRoot = new();
    private static readonly Lazy<(Image Image, MemoryStream Stream)> Watermark = new(LoadWatermark);

    public static BitmapSource Apply(BitmapSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        using var bitmap = ToBitmap(source);
        Apply(bitmap);
        return ToBitmapSource(bitmap);
    }

    public static void Apply(Bitmap frame)
    {
        ArgumentNullException.ThrowIfNull(frame);
        var shortestSide = Math.Min(frame.Width, frame.Height);
        if (shortestSide < 32)
        {
            return;
        }

        var size = Math.Clamp(shortestSide / 6, 48, 112);
        size = Math.Min(size, shortestSide / 2);
        var margin = Math.Max(6, size / 5);
        var x = frame.Width - size - margin;
        var y = margin;

        lock (SyncRoot)
        {
            var watermark = Watermark.Value;
            using var attributes = new ImageAttributes();
            var matrix = new ColorMatrix();
            matrix.Matrix33 = 0.88f;
            attributes.SetColorMatrix(matrix);

            using var graphics = Graphics.FromImage(frame);
            graphics.CompositingMode = CompositingMode.SourceOver;
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            graphics.DrawImage(
                watermark.Image,
                new Rectangle(x, y, size, size),
                0,
                0,
                watermark.Image.Width,
                watermark.Image.Height,
                GraphicsUnit.Pixel,
                attributes);
        }
    }

    private static (Image Image, MemoryStream Stream) LoadWatermark()
    {
        var uri = new Uri("pack://application:,,,/MiuCap;component/Assets/Miao/MiuWatermark.png", UriKind.Absolute);
        var resource = Application.GetResourceStream(uri)
            ?? throw new InvalidOperationException("Miu watermark resource is missing.");
        var stream = new MemoryStream();
        resource.Stream.CopyTo(stream);
        stream.Position = 0;
        return (Image.FromStream(stream), stream);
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
                Int32Rect.Empty,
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
