using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using MiaoCap.Core;
using MiaoCap.Services;
using SharpGen.Runtime;
using Vortice.MediaFoundation;
using DrawingColor = System.Drawing.Color;
using DrawingPixelFormat = System.Drawing.Imaging.PixelFormat;

var tempDirectory = Path.Combine(Path.GetTempPath(), "MiaoCapEncodingSmoke", Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(tempDirectory);
var videoPath = Path.Combine(tempDirectory, "orientation.mp4");

try
{
    using var source = new Bitmap(64, 64, DrawingPixelFormat.Format32bppArgb);
    using (var graphics = Graphics.FromImage(source))
    {
        graphics.Clear(DrawingColor.Red);
        using var blue = new SolidBrush(DrawingColor.Blue);
        graphics.FillRectangle(blue, 0, 32, 64, 32);
    }

    using (var recorder = new MediaFoundationRecorder(videoPath, new VideoEncodingOptions(64, 64, 10, PreferHardware: false)))
    {
        for (var frame = 0; frame < 3; frame++)
        {
            recorder.WriteFrame(source);
        }
        recorder.Finish();
    }

    MediaFactory.MFStartup(false).CheckError();
    int topBlue;
    int topRed;
    int bottomBlue;
    int bottomRed;
    try
    {
        using var attributes = MediaFactory.MFCreateAttributes(1);
        attributes.Set(SourceReaderAttributeKeys.EnableVideoProcessing, 1u);
        using var reader = MediaFactory.MFCreateSourceReaderFromURL(videoPath, attributes);
        using var mediaType = reader.GetCurrentMediaType(SourceReaderIndex.FirstVideoStream);
        MediaFactory.MFGetAttributeSize(mediaType, MediaTypeAttributeKeys.FrameSize, out var width, out var height).CheckError();
        mediaType.Set(MediaTypeAttributeKeys.Subtype, VideoFormatGuids.YUY2);
        reader.SetCurrentMediaType(SourceReaderIndex.FirstVideoStream, mediaType);

        using var sample = reader.ReadSample(
            SourceReaderIndex.FirstVideoStream,
            SourceReaderControlFlag.None,
            out _,
            out _,
            out _) ?? throw new InvalidOperationException("No decoded frame returned.");
        using var buffer = sample.ConvertToContiguousBuffer();
        buffer.Lock(out var pointer, out _, out var length);
        var pixels = new byte[length];
        try
        {
            Marshal.Copy(pointer, pixels, 0, length);
        }
        finally
        {
            buffer.Unlock();
        }

        var bgra = ConvertYuy2ToBgra(pixels, (int)width, (int)height);
        (topRed, topBlue) = ReadRedBlue(bgra, (int)width, 32, 16);
        (bottomRed, bottomBlue) = ReadRedBlue(bgra, (int)width, 32, 48);
    }
    finally
    {
        MediaFactory.MFShutdown();
    }

    var topIsRed = topRed > 180 && topBlue < 80;
    var bottomIsBlue = bottomBlue > 180 && bottomRed < 80;
    Console.WriteLine($"{(topIsRed ? "PASS" : "FAIL")} encoded top row stays on top (R={topRed}, B={topBlue})");
    Console.WriteLine($"{(bottomIsBlue ? "PASS" : "FAIL")} encoded bottom row stays on bottom (R={bottomRed}, B={bottomBlue})");

    var cancelPath = Path.Combine(tempDirectory, "cancelled.mp4");
    var asyncStartReady = false;
    using (var recording = new ScreenRecordingService())
    {
        var startupWatch = Stopwatch.StartNew();
        await recording.StartAsync(new CaptureRegion(0, 0, 64, 64), cancelPath, 10, watermarkEnabled: false);
        startupWatch.Stop();
        asyncStartReady = recording.IsRecording;
        Console.WriteLine($"{(asyncStartReady ? "PASS" : "FAIL")} asynchronous recording startup reaches capture state ({startupWatch.ElapsedMilliseconds} ms)");
        await recording.CancelAsync();
    }

    var cancelDeleted = !File.Exists(cancelPath);
    Console.WriteLine($"{(cancelDeleted ? "PASS" : "FAIL")} cancelled recording removes its partial output");
    return topIsRed && bottomIsBlue && asyncStartReady && cancelDeleted ? 0 : 1;
}
finally
{
    if (Directory.Exists(tempDirectory))
    {
        Directory.Delete(tempDirectory, true);
    }
}

static byte[] ConvertYuy2ToBgra(byte[] pixels, int width, int height)
{
    var bgra = new byte[width * height * 4];
    var stride = width * 2;
    for (var y = 0; y < height; y++)
    {
        for (var x = 0; x < width; x += 2)
        {
            var inputOffset = y * stride + x * 2;
            var y0 = pixels[inputOffset];
            var u = pixels[inputOffset + 1] - 128f;
            var y1 = pixels[inputOffset + 2];
            var v = pixels[inputOffset + 3] - 128f;
            WritePixel(bgra, (y * width + x) * 4, y0, u, v);
            if (x + 1 < width)
            {
                WritePixel(bgra, (y * width + x + 1) * 4, y1, u, v);
            }
        }
    }

    return bgra;
}

static (int Red, int Blue) ReadRedBlue(byte[] bgra, int width, int x, int y)
{
    var offset = (y * width + x) * 4;
    return (bgra[offset + 2], bgra[offset]);
}

static void WritePixel(byte[] destination, int offset, float y, float u, float v)
{
    destination[offset] = (byte)Math.Clamp(y + 2.032f * u, 0f, 255f);
    destination[offset + 1] = (byte)Math.Clamp(y - 0.394f * u - 0.581f * v, 0f, 255f);
    destination[offset + 2] = (byte)Math.Clamp(y + 1.402f * v, 0f, 255f);
    destination[offset + 3] = 255;
}
