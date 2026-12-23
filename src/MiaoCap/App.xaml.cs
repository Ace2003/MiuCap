using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using Application = System.Windows.Application;
using BitmapSource = System.Windows.Media.Imaging.BitmapSource;
using MiaoCap.Core;
using MiaoCap.Core.Annotation;
using MiaoCap.Services;
using MiaoCap.Utilities;
using MiaoCap.ViewModels;
using MiaoCap.Views;

namespace MiaoCap;

public partial class App : Application
{
    private Mutex? _singleInstanceMutex;
    private SettingsStore? _settingsStore;
    private AppSettings _settings = new();
    private MainViewModel? _viewModel;
    private MainWindow? _mainWindow;
    private TrayService? _trayService;
    private GlobalHotkeyService? _hotkeyService;
    private readonly RegionSelectionService _regionSelectionService = new();
    private readonly ScreenCaptureService _screenCaptureService = new();
    private readonly StartupService _startupService = new();
    private bool _captureInProgress;
    private bool _recordingInProgress;
    private ScreenshotAnnotationWindow? _screenshotSnapshotWindow;
    private ScreenRecordingService? _recordingService;
    private RecordingControlWindow? _recordingControl;
    private RecordingAnnotationOverlay? _recordingAnnotationOverlay;
    private AnnotationDocument? _recordingDocument;
    private TaskCompletionSource<bool>? _recordingStop;
    private bool _isExiting;

    protected override void OnStartup(StartupEventArgs e)
    {
        AppLog.Write("OnStartup enter");
        var instanceId = Environment.GetEnvironmentVariable("MIAOCAP_INSTANCE_ID");
        var mutexName = string.IsNullOrWhiteSpace(instanceId) ? @"Local\MiuCap" : @"Local\MiuCap-" + instanceId;
        _singleInstanceMutex = new Mutex(true, mutexName, out var createdNew);
        AppLog.Write($"Mutex {mutexName} createdNew={createdNew}");
        if (!createdNew)
        {
            Shutdown();
            return;
        }

        base.OnStartup(e);
        DispatcherUnhandledException += OnDispatcherUnhandledException;

        var settingsPath = Environment.GetEnvironmentVariable("MIAOCAP_SETTINGS_PATH");
        _settingsStore = new SettingsStore(string.IsNullOrWhiteSpace(settingsPath) ? null : settingsPath);
        _settings = _settingsStore.Load();
        Strings.CurrentLanguage = _settings.Language;
        SoundService.Enabled = _settings.SoundEnabled;
        AppLog.Write("Settings loaded");
        _viewModel = new MainViewModel(_settings);
        AppLog.Write("ViewModel created");
        _mainWindow = new MainWindow(_viewModel, _settings, PersistSettings);
        AppLog.Write("MainWindow constructed");
        _mainWindow.Show();
        AppLog.Write("MainWindow Show returned");

        _trayService = new TrayService(ShowMiao, Capture, ExitApplication, showBalloonTip: true);
        AppLog.Write("Tray created");
        _viewModel.CaptureRequested += async (_, _) => await StartCaptureAsync();
        _viewModel.RecordRequested += (_, _) => HandleRecordRequested();
        _viewModel.AnnotateRequested += (_, _) => HandleAnnotateRequested();
        _viewModel.ToggleVisibilityRequested += (_, _) => ToggleMiao();
        _viewModel.SettingsRequested += (_, _) => ShowSettings();
        _viewModel.ExitRequested += (_, _) => ExitApplication();
        RegisterHotkeys();
        AppLog.Write("OnStartup complete");
    }

    private void RegisterHotkeys()
    {
        if (_mainWindow is null || _viewModel is null)
        {
            return;
        }

        _hotkeyService?.Dispose();
        _hotkeyService = new GlobalHotkeyService(_mainWindow);
        var failures = new List<string>();

        TryRegister(1, _settings.CaptureHotkey, () => _viewModel.CaptureCommand.Execute(null), failures);
        TryRegister(2, _settings.RecordHotkey, () => _viewModel.RecordCommand.Execute(null), failures);
        TryRegister(3, _settings.AnnotateHotkey, () => _viewModel.AnnotateCommand.Execute(null), failures);
        TryRegister(4, _settings.ToggleHotkey, ToggleMiao, failures);

        if (failures.Count > 0)
        {
            Dispatcher.BeginInvoke(() =>
                MessageBox.Show(
                    "These hotkeys could not be registered (they may be in use):\n" + string.Join("\n", failures),
                    "Miu Cap",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning));
        }
    }

    private void TryRegister(int id, string value, Action action, List<string> failures)
    {
        try
        {
            var hotkey = HotkeyDefinition.Parse(value);
            if (_hotkeyService is null || !_hotkeyService.Register(id, hotkey, action))
            {
                failures.Add(hotkey.ToString());
            }
        }
        catch (Exception exception)
        {
            failures.Add(value + " — " + exception.Message);
        }
    }

    private async Task StartCaptureAsync()
    {
        if (_captureInProgress || _viewModel is null || _mainWindow is null)
        {
            return;
        }

        _captureInProgress = true;
        AppLog.Write("StartCaptureAsync enter");
        _mainWindow.HideMiao();
        AppLog.Write("MainWindow hidden for capture");
        try
        {
            var region = await _regionSelectionService.SelectAsync();
            AppLog.Write($"Region selection returned {region?.ToString() ?? "null"}");
            if (region is null)
            {
                _viewModel.CancelCapture();
                _mainWindow.ShowMiao();
                return;
            }

            BitmapSource image;
            try
            {
                image = await Task.Run(() => _screenCaptureService.Capture(region.Value));
            }
            catch (Exception exception)
            {
                _viewModel.ReportError(exception.Message);
                _mainWindow.ShowMiao();
                return;
            }

            if (_settings.WatermarkEnabled)
            {
                image = WatermarkService.Apply(image);
            }

            string? savedPath = null;
            Exception? saveError = null;
            try
            {
                savedPath = await Task.Run(() => _screenCaptureService.SavePng(image, _settings.SaveDirectory));
            }
            catch (Exception exception)
            {
                saveError = exception;
            }

            Exception? clipboardError = null;
            try
            {
                CopyToClipboard(image);
            }
            catch (Exception exception)
            {
                clipboardError = exception;
            }

            _viewModel.CompleteCapture(savedPath is not null);
            _viewModel.EnterScreenshotAnnotation();
            _screenshotSnapshotWindow = new ScreenshotAnnotationWindow(image, _settings);
            _screenshotSnapshotWindow.Closed += (_, _) =>
            {
                _screenshotSnapshotWindow = null;
                _viewModel.ClosePreview();
                _mainWindow.ShowMiao();
            };
            _screenshotSnapshotWindow.Show();
            SoundService.PlayCapture();

            if (saveError is not null)
            {
                MessageBox.Show("Screenshot captured, but saving failed:\n" + saveError.Message, "Miu Cap", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            if (clipboardError is not null)
            {
                MessageBox.Show("Screenshot captured, but clipboard copy failed:\n" + clipboardError.Message, "Miu Cap", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        catch (Exception exception)
        {
            AppLog.Write("StartCaptureAsync exception: " + exception);
            SoundService.PlayError();
            _viewModel.ReportError(exception.Message);
            _mainWindow.ShowMiao();
        }
        finally
        {
            _captureInProgress = false;
        }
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
                Thread.Sleep(25);
            }
        }

        throw new InvalidOperationException("Clipboard is busy. Please try again.", lastError);
    }

    private void ShowMiao() => _mainWindow?.ShowMiao();

    private void ToggleMiao()
    {
        if (_mainWindow is null)
        {
            return;
        }

        if (_mainWindow.IsVisible)
        {
            _mainWindow.HideMiao();
        }
        else
        {
            _mainWindow.ShowMiao();
        }
    }

    private void Capture()
    {
        if (_viewModel is not null && _viewModel.State == AppState.Idle)
        {
            _viewModel.BeginCapture();
        }
    }

    private void HandleRecordRequested()
    {
        if (_viewModel is null)
        {
            return;
        }

        if (_viewModel.IsRecording)
        {
            _recordingStop?.TrySetResult(true);
            return;
        }

        if (_viewModel.State == AppState.Idle)
        {
            _ = StartRecordingAsync();
        }
    }

    private async Task StartRecordingAsync()
    {
        if (_recordingInProgress || _viewModel is null || _mainWindow is null)
        {
            return;
        }

        _recordingInProgress = true;
        _mainWindow.HideMiao();
        try
        {
            if (!_viewModel.BeginRecording())
            {
                _mainWindow.ShowMiao();
                return;
            }

            var region = await _regionSelectionService.SelectAsync();
            if (region is null)
            {
                _viewModel.CancelRecordingSelection();
                _mainWindow.ShowMiao();
                return;
            }

            var outputPath = CreateOutputPath(".mp4");
            var startFeedback = RecordingStartWindow.ShowAsync(region.Value, _settings);
            _recordingDocument = new AnnotationDocument();
            _recordingAnnotationOverlay = new RecordingAnnotationOverlay(region.Value, _recordingDocument, _settings);
            _recordingAnnotationOverlay.InitializeHidden();
            _recordingAnnotationOverlay.DoneRequested += (_, _) => HandleAnnotateRequested();
            var annotationScale = _recordingAnnotationOverlay.GetAnnotationScale();
            _recordingService = new ScreenRecordingService();
            var startupWatch = Stopwatch.StartNew();
            await _recordingService.StartAsync(
                region.Value,
                outputPath,
                30,
                _recordingDocument,
                annotationScale.X,
                annotationScale.Y,
                _settings.WatermarkEnabled);
            startupWatch.Stop();
            AppLog.Write($"Recording startup completed in {startupWatch.ElapsedMilliseconds} ms");
            _viewModel.MarkRecordingStarted();
            SoundService.PlayRecord();

            _recordingStop = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            _recordingControl = new RecordingControlWindow(region.Value, _settings);
            _recordingControl.StopRequested += (_, _) => _recordingStop.TrySetResult(true);
            _recordingControl.CancelRequested += (_, _) => _recordingStop.TrySetResult(false);
            _recordingControl.AnnotateRequested += (_, _) => HandleAnnotateRequested();
            _recordingControl.ShowControl();
            await startFeedback;

            var saveRecording = await _recordingStop.Task;
            await StopRecordingAsync(saveRecording);
            if (saveRecording)
            {
                AppLog.Write($"Recording saved: {outputPath}");
                MessageBox.Show($"Recording saved:\n{outputPath}", "Miu Cap", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                AppLog.Write("Recording cancelled; partial output discarded.");
            }
        }
        catch (Exception exception)
        {
            AppLog.Write("Recording failed: " + exception);
            SoundService.PlayError();
            try
            {
                await StopRecordingAsync(false);
            }
            catch
            {
                // Preserve the original recording error.
            }

            _viewModel.ReportError(exception.Message);
            _mainWindow.ShowMiao();
        }
        finally
        {
            _recordingInProgress = false;
        }
    }

    private async Task StopRecordingAsync(bool save)
    {
        var service = _recordingService;
        var control = _recordingControl;
        try
        {
            if (service is not null)
            {
                if (save)
                {
                    await service.StopAsync();
                }
                else
                {
                    await service.CancelAsync();
                }
            }
        }
        finally
        {
            if (control is not null)
            {
                control.Close();
            }

            _recordingAnnotationOverlay?.HideAnnotation();
            _recordingAnnotationOverlay?.Close();
            _recordingAnnotationOverlay = null;
            _recordingControl = null;
            _recordingService = null;
            _viewModel?.MarkRecordingStopped(save);
            if (service is not null && save)
            {
                SoundService.PlayStop();
            }
            _mainWindow?.ShowMiao();
        }
    }

    private void HandleAnnotateRequested()
    {
        if (_viewModel is null)
        {
            return;
        }

        if (_screenshotSnapshotWindow is not null)
        {
            _screenshotSnapshotWindow.Activate();
            return;
        }

        if (_viewModel.State == AppState.Recording)
        {
            _viewModel.EnterRecordingAnnotation();
            _recordingAnnotationOverlay?.ShowAnnotation();
        }
        else if (_viewModel.State == AppState.AnnotatingRecording)
        {
            _recordingAnnotationOverlay?.HideAnnotation();
            _viewModel.ExitRecordingAnnotation();
        }
    }

    private string CreateOutputPath(string extension)
    {
        Directory.CreateDirectory(_settings.SaveDirectory);
        var timestamp = DateTime.Now.ToString("yyyyMMdd-HHmmss-fff");
        return Path.Combine(_settings.SaveDirectory, $"miao-cap-{timestamp}{extension}");
    }

    private void ShowSettings()
    {
        if (_mainWindow is null)
        {
            return;
        }

        var window = new SettingsWindow(_settings)
        {
            Owner = _mainWindow
        };
        window.ExitRequested += (_, _) => ExitApplication();
        if (window.ShowDialog() != true)
        {
            return;
        }

        _settings.CopyFrom(window.ResultSettings);
        SoundService.Enabled = _settings.SoundEnabled;
        _startupService.Apply(_settings.RunOnStartup);
        PersistSettings(_settings);
        _viewModel?.ApplySettings(_settings);
        _mainWindow.ApplySettings();
        RegisterHotkeys();
    }

    private void PersistSettings(AppSettings settings) => _settingsStore?.Save(settings);

    private void ExitApplication()
    {
        if (_isExiting)
        {
            return;
        }

        _isExiting = true;
        _mainWindow?.CloseForExit();
        Shutdown();
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        MessageBox.Show(e.Exception.Message, "Miu Cap", MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _hotkeyService?.Dispose();
        _trayService?.Dispose();
        _singleInstanceMutex?.Dispose();
        base.OnExit(e);
    }
}
