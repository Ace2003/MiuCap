using System.Windows;
using System.Windows.Automation;
using System.Windows.Input;
using System.Windows.Media.Animation;
using MiaoCap.Utilities;
using UserControl = System.Windows.Controls.UserControl;

namespace MiaoCap.Assets.Miao;

public partial class MiuControl : UserControl
{
    private Storyboard? _breath;
    private Storyboard? _blink;
    private Storyboard? _wave;
    private Storyboard? _bounce;
    private Storyboard? _capture;
    private Storyboard? _captureHover;
    private Storyboard? _record;
    private Storyboard? _recordHover;
    private Storyboard? _recordLoop;
    private Storyboard? _typing;
    private bool _animationsEnabled = true;

    public event EventHandler? CaptureRequested;
    public event EventHandler? RecordRequested;
    public event EventHandler? SettingsRequested;

    public MiuControl()
    {
        InitializeComponent();
        ApplyLanguage();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    public bool AnimationsEnabled
    {
        get => _animationsEnabled;
        set
        {
            _animationsEnabled = value;
            if (value)
            {
                StartIdleAnimation();
            }
            else
            {
                StopAllAnimations();
            }
        }
    }

    public void ApplyLanguage()
    {
        CaptureHitArea.ToolTip = Strings.Get("Capture");
        RecordHitArea.ToolTip = Strings.Get("Record");
        SettingsHitArea.ToolTip = Strings.Get("Settings");
        AutomationProperties.SetName(CaptureHitArea, Strings.Get("Capture"));
        AutomationProperties.SetName(RecordHitArea, Strings.Get("Record"));
        AutomationProperties.SetName(SettingsHitArea, Strings.Get("Settings"));
    }

    private void OnLoaded(object sender, RoutedEventArgs e) => StartIdleAnimation();

    private void OnUnloaded(object sender, RoutedEventArgs e) => StopAllAnimations();

    private void StartIdleAnimation()
    {
        if (!_animationsEnabled)
        {
            return;
        }

        _breath ??= (Storyboard)FindResource("BreathStoryboard");
        _blink ??= (Storyboard)FindResource("BlinkStoryboard");
        _breath?.Begin(this, true);
        _blink?.Begin(this, true);
    }

    private void StopAllAnimations()
    {
        _breath?.Stop(this);
        _blink?.Stop(this);
        _wave?.Stop(this);
        _bounce?.Stop(this);
        _capture?.Stop(this);
        _captureHover?.Stop(this);
        _record?.Stop(this);
        _recordHover?.Stop(this);
        _recordLoop?.Stop(this);
        _typing?.Stop(this);
        BreathTransform.ScaleX = 1;
        BreathTransform.ScaleY = 1;
        BounceTransform.X = 0;
        BounceTransform.Y = 0;
        WaveTransform.Angle = 0;
        Eyelid.Opacity = 0;
        EyeTransform.ScaleY = 0.1;
        RecordGlow.Opacity = 0.2;
        RecordFog0.Opacity = 0;
        RecordFog1.Opacity = 0;
        RecordFog2.Opacity = 0;
        RecordFog0Transform.X = 0;
        RecordFog0Transform.Y = 0;
        RecordFog1Transform.X = 0;
        RecordFog1Transform.Y = 0;
        RecordFog2Transform.X = 0;
        RecordFog2Transform.Y = 0;
        CaptureFlash.Opacity = 0;
        CaptureSwoosh0.Opacity = 0;
        CaptureSwoosh1.Opacity = 0;
        CaptureSwoosh0Transform.X = 0;
        CaptureSwoosh0Transform.Y = 0;
        CaptureSwoosh1Transform.X = 0;
        CaptureSwoosh1Transform.Y = 0;
        CaptureButtonHighlight.Opacity = 0;
        RecordButtonHighlight.Opacity = 0;
        CaptureParticle0.Opacity = 0;
        CaptureParticle1.Opacity = 0;
        CaptureParticle2.Opacity = 0;
    }

    private void CaptureHitArea_MouseEnter(object sender, MouseEventArgs e) => PlayCaptureHover();

    private void RecordHitArea_MouseEnter(object sender, MouseEventArgs e) => PlayRecordHover();

    private void CaptureHitArea_Click(object sender, RoutedEventArgs e)
    {
        PlayCapture();
        CaptureRequested?.Invoke(this, EventArgs.Empty);
    }

    private void RecordHitArea_Click(object sender, RoutedEventArgs e)
    {
        PlayRecord();
        RecordRequested?.Invoke(this, EventArgs.Empty);
    }

    private void SettingsHitArea_Click(object sender, RoutedEventArgs e)
    {
        PlayBounce();
        SettingsRequested?.Invoke(this, EventArgs.Empty);
    }

    public void PlayWave()
    {
        if (!_animationsEnabled)
        {
            return;
        }

        _wave ??= (Storyboard)FindResource("WaveStoryboard");
        _wave?.Begin(this, true);
    }

    public void PlayBounce()
    {
        if (!_animationsEnabled)
        {
            return;
        }

        _bounce ??= (Storyboard)FindResource("BounceStoryboard");
        _bounce?.Begin(this, true);
    }

    public void PlayCapture()
    {
        if (!_animationsEnabled)
        {
            return;
        }

        _capture ??= (Storyboard)FindResource("CaptureStoryboard");
        _capture?.Begin(this, true);
    }

    public void PlayCaptureHover()
    {
        if (!_animationsEnabled)
        {
            return;
        }

        _captureHover ??= (Storyboard)FindResource("CaptureHoverStoryboard");
        _captureHover?.Begin(this, true);
    }

    public void PlayRecordHover()
    {
        if (!_animationsEnabled)
        {
            return;
        }

        _recordHover ??= (Storyboard)FindResource("RecordHoverStoryboard");
        _recordHover?.Begin(this, true);
    }

    public void PlayRecord()
    {
        if (!_animationsEnabled)
        {
            return;
        }

        _record ??= (Storyboard)FindResource("RecordStoryboard");
        _record?.Begin(this, true);
    }

    public void PlayBite() => PlayRecord();

    public void StartRecordingLoop()
    {
        if (!_animationsEnabled)
        {
            return;
        }

        _recordLoop ??= (Storyboard)FindResource("RecordLoopStoryboard");
        _recordLoop?.Begin(this, true);
    }

    public void StopRecordingLoop()
    {
        _recordLoop?.Stop(this);
        RecordGlow.Opacity = 0.2;
        RecordFog0.Opacity = 0;
        RecordFog1.Opacity = 0;
        RecordFog2.Opacity = 0;
        RecordFog0Transform.X = 0;
        RecordFog0Transform.Y = 0;
        RecordFog1Transform.X = 0;
        RecordFog1Transform.Y = 0;
        RecordFog2Transform.X = 0;
        RecordFog2Transform.Y = 0;
    }

    public void PlayTyping()
    {
        if (!_animationsEnabled)
        {
            return;
        }

        _typing ??= (Storyboard)FindResource("TypingStoryboard");
        _typing?.Begin(this, true);
    }
}
