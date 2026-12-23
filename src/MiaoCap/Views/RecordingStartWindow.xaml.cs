using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using MiaoCap.Core;
using MiaoCap.Utilities;

namespace MiaoCap.Views;

public partial class RecordingStartWindow : Window
{
    private readonly CaptureRegion _region;
    private readonly DispatcherTimer _closeTimer;

    public RecordingStartWindow(CaptureRegion region, AppSettings settings)
    {
        InitializeComponent();
        _region = region;
        StartMiu.AnimationsEnabled = settings.AnimationsEnabled;
        RecordingText.Text = Strings.Get("RecordingStart");
        _closeTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(360)
        };
        _closeTimer.Tick += (_, _) => Close();
        Loaded += OnLoaded;
        Closed += OnClosed;
    }

    public static Task ShowAsync(CaptureRegion region, AppSettings settings)
    {
        var completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var window = new RecordingStartWindow(region, settings);
        window.Closed += (_, _) => completion.TrySetResult(true);
        window.Show();
        return completion.Task;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        PositionInRegion();
        StartMiu.PlayBite();
        var animation = new DoubleAnimationUsingKeyFrames
        {
            Duration = TimeSpan.FromMilliseconds(360)
        };
        animation.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.Zero)));
        animation.KeyFrames.Add(new LinearDoubleKeyFrame(-24, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(160))));
        animation.KeyFrames.Add(new LinearDoubleKeyFrame(-34, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(220))));
        animation.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(360))));
        BiteDot.BeginAnimation(UIElement.OpacityProperty, animation);
        _closeTimer.Start();
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var hwnd = new WindowInteropHelper(this).Handle;
        var style = NativeMethods.GetWindowLong(hwnd, -20);
        style |= NativeMethods.WsExNoActivate | NativeMethods.WsExToolWindow;
        NativeMethods.SetWindowLong(hwnd, -20, style);
        PositionInRegion();
    }

    private void PositionInRegion()
    {
        if (!IsLoaded)
        {
            return;
        }

        var dpi = VisualTreeHelper.GetDpi(this);
        var width = ActualWidth * dpi.DpiScaleX;
        var height = ActualHeight * dpi.DpiScaleY;
        var x = _region.X + (_region.Width - width) / 2;
        var y = _region.Y + (_region.Height - height) / 2;
        NativeMethods.SetWindowPos(
            new WindowInteropHelper(this).Handle,
            NativeMethods.HwndTopmost,
            (int)x,
            (int)y,
            0, 0,
            NativeMethods.SwpNoSize | NativeMethods.SwpNoActivate | NativeMethods.SwpShowWindow);
    }

    private void OnClosed(object? sender, EventArgs e) => _closeTimer.Stop();
}
