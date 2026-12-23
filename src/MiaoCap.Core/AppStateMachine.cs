namespace MiaoCap.Core;

public sealed class AppStateMachine
{
    private static readonly Dictionary<AppState, HashSet<AppState>> Allowed = new()
    {
        [AppState.Idle] = [AppState.SelectingCaptureRegion, AppState.SelectingRecordingRegion, AppState.Error],
        [AppState.SelectingCaptureRegion] = [AppState.ScreenshotReady, AppState.Idle, AppState.Error],
        [AppState.ScreenshotReady] = [AppState.Idle, AppState.AnnotatingScreenshot, AppState.Exporting, AppState.Error],
        [AppState.SelectingRecordingRegion] = [AppState.Recording, AppState.Idle, AppState.Error],
        [AppState.Recording] = [AppState.AnnotatingRecording, AppState.Idle, AppState.Error],
        [AppState.AnnotatingScreenshot] = [AppState.ScreenshotReady, AppState.Idle, AppState.Error],
        [AppState.AnnotatingRecording] = [AppState.Recording, AppState.Idle, AppState.Error],
        [AppState.Exporting] = [AppState.ScreenshotReady, AppState.Idle, AppState.Error],
        [AppState.Error] = [AppState.Idle]
    };

    private readonly object _sync = new();
    private AppState _state = AppState.Idle;

    public AppState State
    {
        get
        {
            lock (_sync)
            {
                return _state;
            }
        }
    }

    public event EventHandler<AppState>? StateChanged;

    public bool TryTransition(AppState target, out string? error)
    {
        lock (_sync)
        {
            if (_state == target)
            {
                error = $"Already in {target}.";
                return false;
            }

            if (!Allowed.TryGetValue(_state, out var targets) || !targets.Contains(target))
            {
                error = $"Cannot transition from {_state} to {target}.";
                return false;
            }

            _state = target;
            error = null;
        }

        StateChanged?.Invoke(this, target);
        return true;
    }

    public bool Cancel()
    {
        if (State == AppState.Idle)
        {
            return false;
        }

        return TryTransition(AppState.Idle, out _);
    }

    public bool Fail(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("A failure reason is required.", nameof(reason));
        }

        return TryTransition(AppState.Error, out _);
    }

    public bool Recover() => TryTransition(AppState.Idle, out _);
}
