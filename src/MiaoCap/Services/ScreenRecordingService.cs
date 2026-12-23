using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using MiaoCap.Core;
using MiaoCap.Core.Annotation;

namespace MiaoCap.Services;

public sealed class ScreenRecordingService : IDisposable
{
    private readonly ScreenCaptureService _captureService = new();
    private CancellationTokenSource? _cancellation;
    private Task? _captureTask;
    private MediaFoundationRecorder? _recorder;
    private Bitmap? _frame;
    private Graphics? _graphics;
    private AnnotationDocument? _document;
    private float _annotationScaleX = 1f;
    private float _annotationScaleY = 1f;
    private bool _watermarkEnabled = true;
    private bool _disposed;

    public CaptureRegion Region { get; private set; }

    public string OutputPath { get; private set; } = string.Empty;

    public string EncoderMode => _recorder?.EncoderMode ?? string.Empty;

    public long FrameCount => _recorder?.FrameCount ?? 0;

    public bool IsRecording => _captureTask is { IsCompleted: false };

    public void Start(
        CaptureRegion region,
        string outputPath,
        int fps = 30,
        AnnotationDocument? document = null,
        float annotationScaleX = 1f,
        float annotationScaleY = 1f,
        bool watermarkEnabled = true)
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(ScreenRecordingService));
        }

        if (_captureTask is not null)
        {
            throw new InvalidOperationException("A recording is already active.");
        }

        if (!region.IsValid)
        {
            throw new ArgumentException("Recording region is empty.", nameof(region));
        }

        var options = new VideoEncodingOptions(region.Width, region.Height, fps, PreferHardware: false);
        Region = new CaptureRegion(region.X, region.Y, options.NormalizedWidth, options.NormalizedHeight);
        OutputPath = outputPath;
        _document = document;
        _annotationScaleX = annotationScaleX;
        _annotationScaleY = annotationScaleY;
        _watermarkEnabled = watermarkEnabled;
        _recorder = new MediaFoundationRecorder(outputPath, options);
        _frame = new Bitmap(Region.Width, Region.Height, PixelFormat.Format32bppArgb);
        _graphics = Graphics.FromImage(_frame);
        _cancellation = new CancellationTokenSource();
        _captureTask = Task.Run(() => CaptureLoop(_cancellation.Token));
    }

    public Task StartAsync(
        CaptureRegion region,
        string outputPath,
        int fps = 30,
        AnnotationDocument? document = null,
        float annotationScaleX = 1f,
        float annotationScaleY = 1f,
        bool watermarkEnabled = true) =>
        Task.Run(() => Start(region, outputPath, fps, document, annotationScaleX, annotationScaleY, watermarkEnabled));

    public async Task StopAsync()
    {
        if (_cancellation is null || _captureTask is null)
        {
            return;
        }

        _cancellation.Cancel();
        try
        {
            await _captureTask;
        }
        catch (OperationCanceledException)
        {
            // Cancellation is the normal stop path.
        }
        finally
        {
            _recorder?.Finish();
            ReleaseFrameResources();
            _cancellation.Dispose();
            _cancellation = null;
            _captureTask = null;
        }
    }

    public async Task CancelAsync()
    {
        if (_cancellation is null || _captureTask is null)
        {
            return;
        }

        _cancellation.Cancel();
        try
        {
            await _captureTask;
        }
        catch (OperationCanceledException)
        {
            // Cancellation is the normal discard path.
        }
        finally
        {
            _recorder?.Abort();
            ReleaseFrameResources();
            _cancellation.Dispose();
            _cancellation = null;
            _captureTask = null;
            try
            {
                if (File.Exists(OutputPath))
                {
                    File.Delete(OutputPath);
                }
            }
            catch (IOException)
            {
                // Best-effort cleanup; a locked partial file must not break cancellation.
            }
            catch (UnauthorizedAccessException)
            {
                // Best-effort cleanup; a locked partial file must not break cancellation.
            }
        }
    }

    private void CaptureLoop(CancellationToken cancellationToken)
    {
        var recorder = _recorder ?? throw new InvalidOperationException("Recorder is not initialized.");
        var graphics = _graphics ?? throw new InvalidOperationException("Frame graphics are not initialized.");
        var stopwatch = Stopwatch.StartNew();
        var frameTicks = Stopwatch.Frequency / recorder.Fps;
        var nextFrame = 0L;

        while (!cancellationToken.IsCancellationRequested)
        {
            using var captured = _captureService.CaptureBitmap(Region, includeLayeredWindows: false);
            graphics.Clear(System.Drawing.Color.Transparent);
            graphics.DrawImageUnscaled(captured, 0, 0);
            if (_document is not null)
            {
                AnnotationRenderer.Draw(graphics, _document.Snapshot(), _annotationScaleX, _annotationScaleY);
            }

            if (_watermarkEnabled)
            {
                WatermarkService.Apply(_frame!);
            }
            recorder.WriteFrame(_frame!);
            nextFrame += frameTicks;
            var delayTicks = nextFrame - stopwatch.ElapsedTicks;
            if (delayTicks > 0)
            {
                cancellationToken.WaitHandle.WaitOne(TimeSpan.FromTicks(delayTicks));
            }
            else
            {
                nextFrame = stopwatch.ElapsedTicks;
            }
        }
    }

    private void ReleaseFrameResources()
    {
        _graphics?.Dispose();
        _frame?.Dispose();
        _graphics = null;
        _frame = null;
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _cancellation?.Cancel();
        if (_captureTask is not null)
        {
            try
            {
                _captureTask.Wait(TimeSpan.FromSeconds(5));
            }
            catch
            {
                // Dispose preserves the original failure and still releases native resources.
            }
        }

        _recorder?.Dispose();
        ReleaseFrameResources();
        _cancellation?.Dispose();
        _disposed = true;
    }
}
