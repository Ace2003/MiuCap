using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using MiaoCap.Core;
using MiaoCap.Utilities;
using Int32Rect = System.Windows.Int32Rect;
using WpfImaging = System.Windows.Interop.Imaging;

namespace MiaoCap.Services;

public sealed class ScreenCaptureService
{
    public BitmapSource Capture(CaptureRegion region)
    {
        using var bitmap = CaptureBitmap(region, includeLayeredWindows: true);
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

    public Bitmap CaptureBitmap(CaptureRegion region, bool includeLayeredWindows)
    {
        if (!region.IsValid)
        {
            throw new ArgumentException("Capture region is empty.", nameof(region));
        }

        var screenDc = NativeMethods.GetDC(IntPtr.Zero);
        if (screenDc == IntPtr.Zero)
        {
            throw new InvalidOperationException("Could not access the screen device context.");
        }

        var memoryDc = NativeMethods.CreateCompatibleDC(screenDc);
        if (memoryDc == IntPtr.Zero)
        {
            NativeMethods.ReleaseDC(IntPtr.Zero, screenDc);
            throw new InvalidOperationException("Could not create a capture device context.");
        }

        var bitmapHandle = NativeMethods.CreateCompatibleBitmap(screenDc, region.Width, region.Height);
        if (bitmapHandle == IntPtr.Zero)
        {
            NativeMethods.DeleteDC(memoryDc);
            NativeMethods.ReleaseDC(IntPtr.Zero, screenDc);
            throw new InvalidOperationException("Could not allocate the capture bitmap.");
        }

        var previousObject = NativeMethods.SelectObject(memoryDc, bitmapHandle);
        try
        {
            const int sourceCopy = 0x00CC0020;
            const int captureLayeredWindows = 0x40000000;
            var operation = includeLayeredWindows ? sourceCopy | captureLayeredWindows : sourceCopy;
            if (!NativeMethods.BitBlt(
                    memoryDc,
                    0, 0,
                    region.Width, region.Height,
                    screenDc,
                    region.X, region.Y,
                    operation))
            {
                throw new InvalidOperationException("Screen capture failed.");
            }

            return Image.FromHbitmap(bitmapHandle);
        }
        finally
        {
            NativeMethods.SelectObject(memoryDc, previousObject);
            NativeMethods.DeleteObject(bitmapHandle);
            NativeMethods.DeleteDC(memoryDc);
            NativeMethods.ReleaseDC(IntPtr.Zero, screenDc);
        }
    }

    public string SavePng(BitmapSource image, string directory)
    {
        if (string.IsNullOrWhiteSpace(directory))
        {
            throw new ArgumentException("Save directory is required.", nameof(directory));
        }

        Directory.CreateDirectory(directory);
        var timestamp = DateTime.Now.ToString("yyyyMMdd-HHmmss-fff");
        var path = Path.Combine(directory, $"miao-cap-{timestamp}.png");
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(image));
        using var stream = File.Create(path);
        encoder.Save(stream);
        return path;
    }
}
