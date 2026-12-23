using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using SharpGen.Runtime;
using Vortice.MediaFoundation;

namespace MiaoCap.Services;

public sealed class MediaFoundationRecorder : IDisposable
{
    private static readonly Guid VideoMajorType = new("73646976-0000-0010-8000-00AA00389B71");
    private static readonly Guid DefaultStride = new("1F437821-0000-0010-8000-00AA00389B71");

    private readonly string _outputPath;
    private readonly VideoEncodingOptions _options;
    private IMFSinkWriter? _writer;
    private int _streamIndex;
    private long _frameIndex;
    private readonly long _frameDuration;
    private byte[]? _copyBuffer;
    private bool _mediaStarted;
    private bool _finalized;
    private bool _disposed;

    public MediaFoundationRecorder(string outputPath, VideoEncodingOptions options)
    {
        if (string.IsNullOrWhiteSpace(outputPath))
        {
            throw new ArgumentException("Output path is required.", nameof(outputPath));
        }

        _outputPath = outputPath;
        _options = options;
        Width = options.NormalizedWidth;
        Height = options.NormalizedHeight;
        Fps = options.NormalizedFps;
        _frameDuration = 10_000_000L / Fps;

        MediaFactory.MFStartup(false).CheckError();
        _mediaStarted = true;

        if (options.PreferHardware)
        {
            try
            {
                InitializeCore(true);
                EncoderMode = "Hardware-preferred H.264";
                return;
            }
            catch (Exception hardwareException)
            {
                CleanupWriter();
                try
                {
                    InitializeCore(false);
                    EncoderMode = "Software H.264 fallback";
                    return;
                }
                catch (Exception softwareException)
                {
                    throw new AggregateException("Media Foundation could not initialize an H.264 encoder.", hardwareException, softwareException);
                }
            }
        }

        InitializeCore(false);
        EncoderMode = "Software H.264";
    }

    public int Width { get; }

    public int Height { get; }

    public int Fps { get; }

    public string EncoderMode { get; }

    public long FrameCount
    {
        get
        {
            lock (this)
            {
                return _frameIndex;
            }
        }
    }

    public void WriteFrame(Bitmap frame)
    {
        ArgumentNullException.ThrowIfNull(frame);
        ThrowIfDisposed();
        if (_writer is null || _finalized)
        {
            throw new InvalidOperationException("Recorder is not accepting frames.");
        }

        if (frame.Width != Width || frame.Height != Height)
        {
            throw new ArgumentException($"Frame must be {Width}x{Height}.", nameof(frame));
        }

        var data = frame.LockBits(
            new Rectangle(0, 0, Width, Height),
            ImageLockMode.ReadOnly,
            PixelFormat.Format32bppArgb);
        try
        {
            var length = Math.Abs(data.Stride) * Height;
            _copyBuffer ??= new byte[length];
            if (_copyBuffer.Length != length)
            {
                _copyBuffer = new byte[length];
            }

            // Media Foundation's RGB32 sink-writer input expects bottom-up rows,
            // while System.Drawing.Bitmap exposes top-down rows for a positive stride.
            // Copy rows in reverse so encoded video keeps the same orientation as the screen.
            var rowBytes = Width * 4;
            var topRowOffset = data.Stride >= 0 ? 0 : (Height - 1) * Math.Abs(data.Stride);
            for (var row = 0; row < Height; row++)
            {
                var sourceRow = Height - 1 - row;
                var sourceOffset = topRowOffset + (sourceRow * data.Stride);
                Marshal.Copy(
                    IntPtr.Add(data.Scan0, sourceOffset),
                    _copyBuffer,
                    row * rowBytes,
                    rowBytes);
            }

            using var buffer = MediaFactory.MFCreateMemoryBuffer(length);
            buffer.Lock(out var destination, out _, out _);
            try
            {
                Marshal.Copy(_copyBuffer, 0, destination, length);
            }
            finally
            {
                buffer.Unlock();
            }

            buffer.CurrentLength = length;
            using var sample = MediaFactory.MFCreateSample();
            sample.AddBuffer(buffer);
            sample.SampleTime = _frameIndex * _frameDuration;
            sample.SampleDuration = _frameDuration;
            _writer.WriteSample(_streamIndex, sample);
            _frameIndex++;
        }
        finally
        {
            frame.UnlockBits(data);
        }
    }

    public void Finish()
    {
        lock (this)
        {
            ThrowIfDisposed();
            if (_finalized)
            {
                return;
            }

            _writer?.Finalize();
            _finalized = true;
            CleanupWriter();
            ShutdownMediaFoundation();
        }
    }

    public void Abort()
    {
        lock (this)
        {
            ThrowIfDisposed();
            if (_finalized)
            {
                return;
            }

            CleanupWriter();
            ShutdownMediaFoundation();
            _finalized = true;
        }
    }

    public void Dispose()
    {
        lock (this)
        {
            if (_disposed)
            {
                return;
            }

            if (!_finalized && _writer is not null && _frameIndex > 0)
            {
                try
                {
                    _writer.Finalize();
                    _finalized = true;
                }
                catch
                {
                    // Preserve the original encoding failure; partial output is not reported as success.
                }
            }

            CleanupWriter();
            ShutdownMediaFoundation();
            _disposed = true;
        }
    }

    private void InitializeCore(bool enableHardware)
    {
        var attributes = MediaFactory.MFCreateAttributes(2);
        try
        {
            if (enableHardware)
            {
                attributes.Set(SinkWriterAttributeKeys.ReadwriteEnableHardwareTransforms, 1u);
            }

            attributes.Set(TranscodeAttributeKeys.TranscodeContainertype, TranscodeContainerTypeGuids.Mpeg4);
            _writer = MediaFactory.MFCreateSinkWriterFromURL(_outputPath, null, attributes);
        }
        finally
        {
            attributes.Dispose();
        }

        using var target = MediaFactory.MFCreateMediaType();
        target.Set(MediaTypeAttributeKeys.MajorType, VideoMajorType);
        target.Set(MediaTypeAttributeKeys.Subtype, VideoFormatGuids.H264);
        target.Set(MediaTypeAttributeKeys.AvgBitrate, (uint)_options.NormalizedBitrate);
        target.Set(MediaTypeAttributeKeys.InterlaceMode, (uint)VideoInterlaceMode.Progressive);
        target.Set(MediaTypeAttributeKeys.FrameSize, MediaFactory.PackSize((uint)Width, (uint)Height));
        target.Set(MediaTypeAttributeKeys.FrameRate, MediaFactory.PackRatio(Fps, 1));
        target.Set(MediaTypeAttributeKeys.PixelAspectRatio, MediaFactory.PackRatio(1, 1));
        _streamIndex = _writer.AddStream(target);

        using var input = MediaFactory.MFCreateMediaType();
        input.Set(MediaTypeAttributeKeys.MajorType, VideoMajorType);
        input.Set(MediaTypeAttributeKeys.Subtype, VideoFormatGuids.Rgb32);
        input.Set(MediaTypeAttributeKeys.FixedSizeSamples, 1u);
        input.Set(MediaTypeAttributeKeys.InterlaceMode, (uint)VideoInterlaceMode.Progressive);
        input.Set(MediaTypeAttributeKeys.FrameSize, MediaFactory.PackSize((uint)Width, (uint)Height));
        input.Set(MediaTypeAttributeKeys.FrameRate, MediaFactory.PackRatio(Fps, 1));
        input.Set(MediaTypeAttributeKeys.PixelAspectRatio, MediaFactory.PackRatio(1, 1));
        input.Set(DefaultStride, (uint)(Width * 4));
        _writer.SetInputMediaType(_streamIndex, input, null);
        _writer.BeginWriting();
    }

    private void CleanupWriter()
    {
        _writer?.Dispose();
        _writer = null;
    }

    private void ShutdownMediaFoundation()
    {
        if (!_mediaStarted)
        {
            return;
        }

        MediaFactory.MFShutdown();
        _mediaStarted = false;
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(MediaFoundationRecorder));
        }
    }
}
