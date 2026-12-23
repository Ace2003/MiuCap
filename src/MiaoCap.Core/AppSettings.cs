using System.Text.Json.Serialization;

namespace MiaoCap.Core;

public sealed class AppSettings
{
    public string SaveDirectory { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
        "Miu Cap");

    public string CaptureHotkey { get; set; } = "Ctrl+Shift+1";
    public string RecordHotkey { get; set; } = "Ctrl+Shift+2";
    public string AnnotateHotkey { get; set; } = "Ctrl+Shift+3";
    public string ToggleHotkey { get; set; } = "Ctrl+Shift+M";
    public bool AnimationsEnabled { get; set; } = true;
    public bool SoundEnabled { get; set; }
    public bool WatermarkEnabled { get; set; } = true;
    public bool RunOnStartup { get; set; }
    public bool AlwaysOnTop { get; set; } = true;
    public double ToolbarScale { get; set; } = 1.0;
    public string Language { get; set; } = "zh-CN";
    public double WindowLeft { get; set; } = double.NaN;
    public double WindowTop { get; set; } = double.NaN;

    [JsonIgnore]
    public bool HasSavedPosition => !double.IsNaN(WindowLeft) && !double.IsNaN(WindowTop);

    public AppSettings Normalize()
    {
        ToolbarScale = Math.Clamp(ToolbarScale, 0.8, 1.4);
        Language = Language == "en-US" ? "en-US" : "zh-CN";
        if (string.IsNullOrWhiteSpace(SaveDirectory))
        {
            SaveDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
                "Miu Cap");
        }

        return this;
    }

    public void CopyFrom(AppSettings other)
    {
        ArgumentNullException.ThrowIfNull(other);
        SaveDirectory = other.SaveDirectory;
        CaptureHotkey = other.CaptureHotkey;
        RecordHotkey = other.RecordHotkey;
        AnnotateHotkey = other.AnnotateHotkey;
        ToggleHotkey = other.ToggleHotkey;
        AnimationsEnabled = other.AnimationsEnabled;
        SoundEnabled = other.SoundEnabled;
        WatermarkEnabled = other.WatermarkEnabled;
        RunOnStartup = other.RunOnStartup;
        AlwaysOnTop = other.AlwaysOnTop;
        ToolbarScale = other.ToolbarScale;
        Language = other.Language;
        WindowLeft = other.WindowLeft;
        WindowTop = other.WindowTop;
        Normalize();
    }
}
