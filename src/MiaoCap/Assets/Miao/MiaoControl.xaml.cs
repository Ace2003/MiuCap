using System.Windows;
using System.Windows.Media.Animation;
using UserControl = System.Windows.Controls.UserControl;

namespace MiaoCap.Assets.Miao;

public partial class MiaoControl : UserControl
{
    private Storyboard? _breath;
    private Storyboard? _blink;
    private Storyboard? _wave;
    private Storyboard? _bounce;
    private Storyboard? _bite;
    private Storyboard? _typing;
    private bool _animationsEnabled = true;

    public MiaoControl()
    {
        InitializeComponent();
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
                StopIdleAnimation();
            }
        }
    }

    private void OnLoaded(object sender, RoutedEventArgs e) => StartIdleAnimation();

    private void OnUnloaded(object sender, RoutedEventArgs e) => StopIdleAnimation();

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

    private void StopIdleAnimation()
    {
        _breath?.Stop(this);
        _blink?.Stop(this);
        BreathTransform.ScaleY = 1;
        BlinkTransform.ScaleY = 1;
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

    public void PlayBite()
    {
        if (!_animationsEnabled)
        {
            return;
        }

        _bite ??= (Storyboard)FindResource("BiteStoryboard");
        _bite?.Begin(this, true);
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
