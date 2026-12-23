using System.Windows;
using System.Windows.Automation;
using System.Windows.Input;
using MiaoCap.Core;
using MiaoCap.Services;
using MiaoCap.Utilities;

namespace MiaoCap.Views;

public partial class SettingsWindow : Window
{
    private readonly AppSettings _draft;

    public SettingsWindow(AppSettings settings)
    {
        InitializeComponent();
        _draft = new AppSettings
        {
            SaveDirectory = settings.SaveDirectory,
            CaptureHotkey = settings.CaptureHotkey,
            RecordHotkey = settings.RecordHotkey,
            AnnotateHotkey = settings.AnnotateHotkey,
            ToggleHotkey = settings.ToggleHotkey,
            AnimationsEnabled = settings.AnimationsEnabled,
            SoundEnabled = settings.SoundEnabled,
            WatermarkEnabled = settings.WatermarkEnabled,
            RunOnStartup = settings.RunOnStartup,
            AlwaysOnTop = settings.AlwaysOnTop,
            ToolbarScale = settings.ToolbarScale,
            Language = settings.Language,
            WindowLeft = settings.WindowLeft,
            WindowTop = settings.WindowTop
        };

        SaveDirectoryBox.Text = _draft.SaveDirectory;
        StartupCheck.IsChecked = _draft.RunOnStartup;
        AlwaysOnTopCheck.IsChecked = _draft.AlwaysOnTop;
        AnimationsCheck.IsChecked = _draft.AnimationsEnabled;
        SoundCheck.IsChecked = _draft.SoundEnabled;
        WatermarkCheck.IsChecked = _draft.WatermarkEnabled;
        ScaleSlider.Value = _draft.ToolbarScale;
        LanguageCombo.SelectedIndex = _draft.Language == "en-US" ? 1 : 0;
        CaptureHotkeyBox.Text = _draft.CaptureHotkey;
        RecordHotkeyBox.Text = _draft.RecordHotkey;
        AnnotateHotkeyBox.Text = _draft.AnnotateHotkey;
        ToggleHotkeyBox.Text = _draft.ToggleHotkey;
        ScaleSlider.ValueChanged += (_, _) => ScaleValue.Text = ScaleSlider.Value.ToString("0.00");
        HeaderMiu.AnimationsEnabled = _draft.AnimationsEnabled;
        ApplyText();
    }

    public AppSettings ResultSettings => _draft;

    public event EventHandler? ExitRequested;

    private void ApplyText()
    {
        Title = Strings.Get("SettingsTitle");
        TitleText.Text = Strings.Get("SettingsTitle");
        SubtitleText.Text = Strings.Get("SettingsSubtitle");
        CloseButton.ToolTip = Strings.Get("Close");
        AutomationProperties.SetName(CloseButton, Strings.Get("Close"));
        GeneralHeader.Text = Strings.Get("General");
        SaveDirectoryLabel.Text = Strings.Get("SaveDirectory");
        BrowseButton.Content = Strings.Get("Browse");
        StartupCheck.Content = Strings.Get("RunOnStartup");
        AlwaysOnTopCheck.Content = Strings.Get("AlwaysOnTop");
        AnimationsCheck.Content = Strings.Get("Animations");
        SoundCheck.Content = Strings.Get("Sound");
        SoundTestButton.Content = Strings.Get("TestSound");
        WatermarkCheck.Content = Strings.Get("Watermark");
        ScaleLabel.Text = Strings.Get("ToolbarScale");
        LanguageLabel.Text = Strings.Get("Language");
        HotkeysHeader.Text = Strings.Get("Hotkeys");
        CaptureHotkeyLabel.Text = Strings.Get("CaptureHotkey");
        RecordHotkeyLabel.Text = Strings.Get("RecordHotkey");
        AnnotateHotkeyLabel.Text = Strings.Get("AnnotateHotkey");
        ToggleHotkeyLabel.Text = Strings.Get("ToggleHotkey");
        SaveButton.Content = Strings.Get("Save");
        CancelButton.Content = Strings.Get("Cancel");
        ExitButton.Content = Strings.Get("Exit");
        ExitButton.ToolTip = Strings.Get("ExitApp");
    }

    private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left && e.ButtonState == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Cancel_Click(sender, e);

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            Cancel_Click(sender, e);
            e.Handled = true;
        }
    }

    private void Exit_Click(object sender, RoutedEventArgs e) => ExitRequested?.Invoke(this, EventArgs.Empty);

    private void SoundTest_Click(object sender, RoutedEventArgs e)
    {
        var wasEnabled = SoundService.Enabled;
        SoundService.Enabled = true;
        SoundService.PlayCapture();
        SoundService.Enabled = wasEnabled;
    }

    private void Browse_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new Microsoft.Win32.OpenFolderDialog
        {
            Title = Strings.Get("SaveDirectory"),
            Multiselect = false
        };

        if (dialog.ShowDialog(this) == true)
        {
            SaveDirectoryBox.Text = dialog.FolderName;
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            _ = HotkeyDefinition.Parse(CaptureHotkeyBox.Text);
            _ = HotkeyDefinition.Parse(RecordHotkeyBox.Text);
            _ = HotkeyDefinition.Parse(AnnotateHotkeyBox.Text);
            _ = HotkeyDefinition.Parse(ToggleHotkeyBox.Text);
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, exception.Message, Strings.Get("InvalidHotkey"), MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        _draft.SaveDirectory = SaveDirectoryBox.Text.Trim();
        _draft.RunOnStartup = StartupCheck.IsChecked == true;
        _draft.AlwaysOnTop = AlwaysOnTopCheck.IsChecked == true;
        _draft.AnimationsEnabled = AnimationsCheck.IsChecked == true;
        _draft.SoundEnabled = SoundCheck.IsChecked == true;
        _draft.WatermarkEnabled = WatermarkCheck.IsChecked == true;
        _draft.ToolbarScale = ScaleSlider.Value;
        _draft.Language = LanguageCombo.SelectedIndex == 1 ? "en-US" : "zh-CN";
        _draft.CaptureHotkey = HotkeyDefinition.Parse(CaptureHotkeyBox.Text).ToString();
        _draft.RecordHotkey = HotkeyDefinition.Parse(RecordHotkeyBox.Text).ToString();
        _draft.AnnotateHotkey = HotkeyDefinition.Parse(AnnotateHotkeyBox.Text).ToString();
        _draft.ToggleHotkey = HotkeyDefinition.Parse(ToggleHotkeyBox.Text).ToString();
        _draft.Normalize();
        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
