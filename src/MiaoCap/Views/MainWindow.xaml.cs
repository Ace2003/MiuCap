using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using MiaoCap.Assets.Miao;
using MiaoCap.Core;
using MiaoCap.Utilities;
using MiaoCap.ViewModels;

namespace MiaoCap.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    private readonly AppSettings _settings;
    private readonly Action<AppSettings> _persistSettings;
    private readonly DispatcherTimer _positionTimer;
    private bool _allowClose;
    private bool _restoringPosition;

    public MainWindow(MainViewModel viewModel, AppSettings settings, Action<AppSettings> persistSettings)
    {
        AppLog.Write("MainWindow constructor enter");
        InitializeComponent();
        AppLog.Write("MainWindow InitializeComponent complete");
        _viewModel = viewModel;
        _settings = settings;
        _persistSettings = persistSettings;
        DataContext = _viewModel;
        Miu.CaptureRequested += (_, _) => _viewModel.CaptureCommand.Execute(null);
        Miu.RecordRequested += (_, _) => _viewModel.RecordCommand.Execute(null);
        Miu.SettingsRequested += (_, _) => _viewModel.SettingsCommand.Execute(null);

        _positionTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(450)
        };
        _positionTimer.Tick += (_, _) =>
        {
            _positionTimer.Stop();
            SavePosition();
        };

        Loaded += OnLoaded;
        LocationChanged += OnLocationChanged;
        Closing += OnClosing;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        AppLog.Write("MainWindow Loaded enter");
        ApplySettings();
        RestorePosition();
        AppLog.Write($"MainWindow Loaded complete Left={Left} Top={Top} Visible={IsVisible}");
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        AppLog.Write("MainWindow SourceInitialized enter");
        base.OnSourceInitialized(e);
        var hwnd = new WindowInteropHelper(this).Handle;
        var style = NativeMethods.GetWindowLong(hwnd, -20);
        style |= NativeMethods.WsExNoActivate | NativeMethods.WsExToolWindow;
        NativeMethods.SetWindowLong(hwnd, -20, style);
        NativeMethods.SetWindowPos(
            hwnd,
            NativeMethods.HwndTopmost,
            0, 0, 0, 0,
            NativeMethods.SwpNoMove | NativeMethods.SwpNoSize | NativeMethods.SwpNoActivate | NativeMethods.SwpShowWindow);
    }

    private void MainRoot_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (ContextMenu is null || ContextMenu.IsOpen)
        {
            return;
        }

        ContextMenu.PlacementTarget = MainRoot;
        ContextMenu.Placement = System.Windows.Controls.Primitives.PlacementMode.MousePoint;
        ContextMenu.IsOpen = true;
        AppLog.Write("MainRoot context menu opened");
        e.Handled = true;
    }

    private void Miu_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource is DependencyObject source && FindParent<Button>(source) is not null)
        {
            return;
        }

        DragMove();
    }

    private void Miu_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        Miu.PlayBounce();
        _viewModel.MiaoClickedCommand.Execute(null);
    }

    private void Settings_Click(object sender, RoutedEventArgs e) => _viewModel.SettingsCommand.Execute(null);

    private void AlwaysOnTop_Click(object sender, RoutedEventArgs e)
    {
        _settings.AlwaysOnTop = AlwaysOnTopMenuItem.IsChecked;
        _viewModel.ApplySettings(_settings);
        ApplySettings();
        _persistSettings(_settings);
    }

    private void Animations_Click(object sender, RoutedEventArgs e)
    {
        _settings.AnimationsEnabled = AnimationsMenuItem.IsChecked;
        _viewModel.ApplySettings(_settings);
        ApplySettings();
        _persistSettings(_settings);
    }

    private void Exit_Click(object sender, RoutedEventArgs e) => _viewModel.ExitCommand.Execute(null);

    public void ApplySettings()
    {
        Topmost = _settings.AlwaysOnTop;
        Miu.AnimationsEnabled = _settings.AnimationsEnabled;
        Miu.ApplyLanguage();
        MainRoot.LayoutTransform = new ScaleTransform(_settings.ToolbarScale, _settings.ToolbarScale);
        AlwaysOnTopMenuItem.IsChecked = _settings.AlwaysOnTop;
        AnimationsMenuItem.IsChecked = _settings.AnimationsEnabled;
    }

    public void ShowMiao()
    {
        if (!IsVisible)
        {
            Show();
        }

        Topmost = _settings.AlwaysOnTop;
        var hwnd = new WindowInteropHelper(this).Handle;
        NativeMethods.SetWindowPos(
            hwnd,
            _settings.AlwaysOnTop ? NativeMethods.HwndTopmost : new IntPtr(-2),
            0, 0, 0, 0,
            NativeMethods.SwpNoMove | NativeMethods.SwpNoSize | NativeMethods.SwpNoActivate | NativeMethods.SwpShowWindow);
    }

    public void HideMiao() => Hide();

    public void PlayCaptureWave() => Miu.PlayWave();

    public void CloseForExit()
    {
        SavePosition();
        _allowClose = true;
        Close();
    }

    private void RestorePosition()
    {
        _restoringPosition = true;
        try
        {
            var width = Width * _settings.ToolbarScale;
            var height = Height * _settings.ToolbarScale;
            var maxLeft = SystemParameters.VirtualScreenLeft + SystemParameters.VirtualScreenWidth - width;
            var maxTop = SystemParameters.VirtualScreenTop + SystemParameters.VirtualScreenHeight - height;
            if (_settings.HasSavedPosition)
            {
                Left = Math.Clamp(_settings.WindowLeft, SystemParameters.VirtualScreenLeft, maxLeft);
                Top = Math.Clamp(_settings.WindowTop, SystemParameters.VirtualScreenTop, maxTop);
            }
            else
            {
                Left = maxLeft - 24;
                Top = SystemParameters.VirtualScreenTop + 90;
            }
        }
        finally
        {
            _restoringPosition = false;
        }
    }

    private void OnLocationChanged(object? sender, EventArgs e)
    {
        if (_restoringPosition || !IsLoaded)
        {
            return;
        }

        _positionTimer.Stop();
        _positionTimer.Start();
    }

    private void SavePosition()
    {
        if (!IsLoaded || double.IsNaN(Left) || double.IsNaN(Top))
        {
            return;
        }

        _settings.WindowLeft = Left;
        _settings.WindowTop = Top;
        _persistSettings(_settings);
    }

    private void OnClosing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (_allowClose)
        {
            return;
        }

        e.Cancel = true;
        _viewModel.CancelCapture();
        HideMiao();
    }

    private static T? FindParent<T>(DependencyObject child) where T : DependencyObject
    {
        var current = child;
        while (current is not null)
        {
            if (current is T match)
            {
                return match;
            }

            current = current is Visual or System.Windows.Media.Media3D.Visual3D
                ? VisualTreeHelper.GetParent(current)
                : null;
        }

        return null;
    }
}
