using System.ComponentModel;
using System.Runtime.CompilerServices;
using MiaoCap.Core;
using MiaoCap.Utilities;

namespace MiaoCap.ViewModels;

public sealed class MainViewModel : INotifyPropertyChanged
{
    private readonly AppStateMachine _stateMachine = new();
    private AppSettings _settings;
    private string _statusText = Strings.Get("IdleStatus");

    public MainViewModel(AppSettings settings)
    {
        _settings = settings;
        CaptureCommand = new RelayCommand(_ => BeginCapture(), _ => State == AppState.Idle);
        RecordCommand = new RelayCommand(
            _ => RecordRequested?.Invoke(this, EventArgs.Empty),
            _ => State is AppState.Idle or AppState.Recording or AppState.AnnotatingRecording);
        AnnotateCommand = new RelayCommand(
            _ => AnnotateRequested?.Invoke(this, EventArgs.Empty),
            _ => State is AppState.ScreenshotReady or AppState.Recording or AppState.AnnotatingRecording);
        ToggleCommand = new RelayCommand(_ => ToggleVisibilityRequested?.Invoke(this, EventArgs.Empty));
        SettingsCommand = new RelayCommand(_ => SettingsRequested?.Invoke(this, EventArgs.Empty));
        ExitCommand = new RelayCommand(_ => ExitRequested?.Invoke(this, EventArgs.Empty));
        MiaoClickedCommand = new RelayCommand(_ => MiaoInteracted?.Invoke(this, EventArgs.Empty));
        ApplySettings(settings);
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    public event EventHandler? CaptureRequested;
    public event EventHandler? RecordRequested;
    public event EventHandler? AnnotateRequested;
    public event EventHandler? ToggleVisibilityRequested;
    public event EventHandler? SettingsRequested;
    public event EventHandler? ExitRequested;
    public event EventHandler? MiaoInteracted;
    public event EventHandler<string>? NoticeRequested;

    public AppState State => _stateMachine.State;

    public bool IsRecording => State is AppState.Recording or AppState.AnnotatingRecording;

    public bool CanAnnotate => State is AppState.ScreenshotReady or AppState.Recording;

    public RelayCommand CaptureCommand { get; }
    public RelayCommand RecordCommand { get; }
    public RelayCommand AnnotateCommand { get; }
    public RelayCommand ToggleCommand { get; }
    public RelayCommand SettingsCommand { get; }
    public RelayCommand ExitCommand { get; }
    public RelayCommand MiaoClickedCommand { get; }

    public string CaptureText => Strings.Get("Capture");
    public string RecordText => Strings.Get("Record");
    public string SoonText => Strings.Get("Soon");
    public string RecordTooltip => Strings.Get("RecordTooltip");
    public string AnnotateTooltip => Strings.Get("AnnotateTooltip");
    public string HideMiaoText => Strings.Get("HideMiao");
    public string SettingsText => Strings.Get("Settings");
    public string AlwaysOnTopText => Strings.Get("AlwaysOnTop");
    public string AnimationsText => Strings.Get("Animations");
    public string ExitText => Strings.Get("Exit");

    public string StatusText
    {
        get => _statusText;
        private set
        {
            _statusText = value;
            OnPropertyChanged();
        }
    }

    public bool AlwaysOnTop => _settings.AlwaysOnTop;
    public bool AnimationsEnabled => _settings.AnimationsEnabled;
    public double ToolbarScale => _settings.ToolbarScale;

    public bool BeginCapture()
    {
        if (!_stateMachine.TryTransition(AppState.SelectingCaptureRegion, out _))
        {
            return false;
        }

        StatusText = Strings.Get("SelectingStatus");
        RaiseStateChanged();
        CaptureRequested?.Invoke(this, EventArgs.Empty);
        return true;
    }

    public void CompleteCapture(bool saved = true)
    {
        if (_stateMachine.TryTransition(AppState.ScreenshotReady, out _))
        {
            StatusText = saved ? Strings.Get("SavedStatus") : Strings.Get("ScreenshotStatus");
            RaiseStateChanged();
        }
    }

    public void CancelCapture()
    {
        if (_stateMachine.Cancel())
        {
            StatusText = Strings.Get("CancelledStatus");
            RaiseStateChanged();
        }
    }

    public void ClosePreview()
    {
        if (_stateMachine.TryTransition(AppState.Idle, out _))
        {
            StatusText = Strings.Get("IdleStatus");
            RaiseStateChanged();
        }
    }

    public bool BeginRecording()
    {
        if (!_stateMachine.TryTransition(AppState.SelectingRecordingRegion, out _))
        {
            return false;
        }

        StatusText = Strings.Get("SelectingRecordingStatus");
        RaiseStateChanged();
        RecordRequested?.Invoke(this, EventArgs.Empty);
        return true;
    }

    public void CancelRecordingSelection()
    {
        if (_stateMachine.TryTransition(AppState.Idle, out _))
        {
            StatusText = Strings.Get("CancelledStatus");
            RaiseStateChanged();
        }
    }

    public void MarkRecordingStarted()
    {
        if (_stateMachine.TryTransition(AppState.Recording, out _))
        {
            StatusText = Strings.Get("RecordStatus");
            RaiseStateChanged();
        }
    }

    public void MarkRecordingStopped(bool saved = true)
    {
        if (_stateMachine.TryTransition(AppState.Idle, out _))
        {
            StatusText = Strings.Get(saved ? "RecordingSavedStatus" : "RecordingCancelledStatus");
            RaiseStateChanged();
        }
    }

    public void EnterRecordingAnnotation()
    {
        if (_stateMachine.TryTransition(AppState.AnnotatingRecording, out _))
        {
            StatusText = Strings.Get("AnnotatingRecordingStatus");
            RaiseStateChanged();
        }
    }

    public void ExitRecordingAnnotation()
    {
        if (_stateMachine.TryTransition(AppState.Recording, out _))
        {
            StatusText = Strings.Get("RecordStatus");
            RaiseStateChanged();
        }
    }

    public void EnterScreenshotAnnotation()
    {
        if (_stateMachine.TryTransition(AppState.AnnotatingScreenshot, out _))
        {
            StatusText = Strings.Get("AnnotatingScreenshotStatus");
            RaiseStateChanged();
        }
    }

    public void ExitScreenshotAnnotation()
    {
        if (_stateMachine.TryTransition(AppState.ScreenshotReady, out _))
        {
            StatusText = Strings.Get("ScreenshotStatus");
            RaiseStateChanged();
        }
    }

    public void ReportError(string message)
    {
        _stateMachine.Fail(message);
        StatusText = Strings.Get("ErrorStatus");
        NoticeRequested?.Invoke(this, message);
        _stateMachine.Recover();
        RaiseStateChanged();
    }

    public void ApplySettings(AppSettings settings)
    {
        _settings = settings;
        Strings.CurrentLanguage = settings.Language;
        StatusText = State switch
        {
            AppState.SelectingCaptureRegion => Strings.Get("SelectingStatus"),
            AppState.SelectingRecordingRegion => Strings.Get("SelectingRecordingStatus"),
            AppState.ScreenshotReady => Strings.Get("ScreenshotStatus"),
            AppState.Recording => Strings.Get("RecordStatus"),
            AppState.AnnotatingRecording => Strings.Get("AnnotatingRecordingStatus"),
            AppState.AnnotatingScreenshot => Strings.Get("AnnotatingScreenshotStatus"),
            _ => Strings.Get("IdleStatus")
        };
        OnPropertyChanged(nameof(AlwaysOnTop));
        OnPropertyChanged(nameof(AnimationsEnabled));
        OnPropertyChanged(nameof(ToolbarScale));
        RefreshTexts();
    }

    public void RefreshTexts()
    {
        OnPropertyChanged(nameof(CaptureText));
        OnPropertyChanged(nameof(RecordText));
        OnPropertyChanged(nameof(SoonText));
        OnPropertyChanged(nameof(RecordTooltip));
        OnPropertyChanged(nameof(AnnotateTooltip));
        OnPropertyChanged(nameof(HideMiaoText));
        OnPropertyChanged(nameof(SettingsText));
        OnPropertyChanged(nameof(AlwaysOnTopText));
        OnPropertyChanged(nameof(AnimationsText));
        OnPropertyChanged(nameof(ExitText));
        OnPropertyChanged(nameof(StatusText));
    }

    private void RaiseStateChanged()
    {
        OnPropertyChanged(nameof(State));
        OnPropertyChanged(nameof(IsRecording));
        OnPropertyChanged(nameof(CanAnnotate));
        CaptureCommand.RaiseCanExecuteChanged();
        RecordCommand.RaiseCanExecuteChanged();
        AnnotateCommand.RaiseCanExecuteChanged();
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
