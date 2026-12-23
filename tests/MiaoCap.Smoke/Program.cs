using MiaoCap.Core;
using MiaoCap.Core.Annotation;

var failures = new List<string>();

void Check(string name, bool condition)
{
    if (condition)
    {
        Console.WriteLine($"PASS {name}");
    }
    else
    {
        Console.WriteLine($"FAIL {name}");
        failures.Add(name);
    }
}

var machine = new AppStateMachine();
Check("initial state is Idle", machine.State == AppState.Idle);
Check("Idle can start capture", machine.TryTransition(AppState.SelectingCaptureRegion, out _));
Check("capture selection can finish", machine.TryTransition(AppState.ScreenshotReady, out _));
Check("illegal recording jump is rejected", !machine.TryTransition(AppState.Recording, out _));
Check("preview can enter annotation", machine.TryTransition(AppState.AnnotatingScreenshot, out _));
Check("annotation can return to preview", machine.TryTransition(AppState.ScreenshotReady, out _));
machine.Cancel();
Check("cancel returns to Idle", machine.State == AppState.Idle);
Check("recording selection can start", machine.TryTransition(AppState.SelectingRecordingRegion, out _));
Check("recording selection can start recording", machine.TryTransition(AppState.Recording, out _));
Check("recording can enter live annotation", machine.TryTransition(AppState.AnnotatingRecording, out _));
Check("live annotation returns to recording", machine.TryTransition(AppState.Recording, out _));
machine.Fail("test failure");
Check("failure enters Error", machine.State == AppState.Error);
machine.Recover();
Check("error recovers to Idle", machine.State == AppState.Idle);

var region = CaptureRegion.FromPoints(90, 80, 10, 20);
Check("region normalizes negative drag", region is { X: 10, Y: 20, Width: 80, Height: 60 });
Check("region is valid", region.IsValid);
Check("zero region is invalid", !new CaptureRegion(0, 0, 0, 10).IsValid);
var clipped = region.Intersect(new CaptureRegion(0, 0, 50, 50));
Check("region intersects bounds", clipped == new CaptureRegion(10, 20, 40, 30));

var document = new AnnotationDocument();
var arrow = new ArrowShape(new AnnotationPoint(5, 5), new AnnotationPoint(25, 30), "#FFFFFF", 3);
document.Add(arrow);
Check("annotation add increments count", document.Count == 1);
Check("annotation snapshot contains shape", document.Snapshot()[0] == arrow);
Check("annotation undo removes last shape", document.Undo() == arrow && document.Count == 0);
document.Add(new RectangleShape(1, 2, 30, 40, "#000000", 2));
document.Add(new PenShape(new[] { new AnnotationPoint(0, 0), new AnnotationPoint(4, 8) }, "#FF0000", 5));
Check("annotation adds multiple shapes", document.Count == 2);
document.Clear();
Check("annotation clear leaves zero shapes", document.Count == 0);
document.Add(arrow);
var snapshot = document.Snapshot();
snapshot[0] = new RectangleShape(0, 0, 1, 1, "#000000", 1);
Check("annotation snapshot is isolated", document.Snapshot()[0] == arrow);

var lineTool = Enum.TryParse<AnnotationTool>("Line", out var parsedLineTool) && parsedLineTool.ToString() == "Line";
Check("annotation tools include straight line", lineTool);
var lineShapeType = typeof(AnnotationShape).Assembly.GetType("MiaoCap.Core.Annotation.LineShape");
Check("annotation model includes a line shape", lineShapeType is not null);
if (lineShapeType is not null)
{
    var line = Activator.CreateInstance(
        lineShapeType,
        new object?[] { new AnnotationPoint(2, 3), new AnnotationPoint(20, 30), "#FFFFFF", 2f });
    Check("line shape can be created", line is AnnotationShape);
    if (line is AnnotationShape shape)
    {
        document.Add(shape);
        Check("line shape can be added to a document", document.Snapshot()[^1] == shape);
    }
}

var hotkey = HotkeyDefinition.Parse("Ctrl+Shift+1");
Check("hotkey parses control", hotkey.Modifiers.HasFlag(HotkeyModifiers.Control));
Check("hotkey parses shift", hotkey.Modifiers.HasFlag(HotkeyModifiers.Shift));
Check("hotkey parses digit key", hotkey.Key == 0x31);
Check("hotkey formats canonically", hotkey.ToString() == "Ctrl+Shift+1");

var settings = new AppSettings
{
    SaveDirectory = Path.Combine(Path.GetTempPath(), "MiaoCapSmoke", "captures"),
    CaptureHotkey = "Ctrl+Shift+1",
    RecordHotkey = "Ctrl+Shift+2",
    AnnotateHotkey = "Ctrl+Shift+3",
    ToggleHotkey = "Ctrl+Shift+M",
    AnimationsEnabled = false,
    SoundEnabled = true,
    WatermarkEnabled = false,
    AlwaysOnTop = false,
    ToolbarScale = 1.2,
    Language = "en-US",
    WindowLeft = 120.5,
    WindowTop = 80.25
};

var tempRoot = Path.Combine(Path.GetTempPath(), "MiaoCapSmoke", Guid.NewGuid().ToString("N"));
var settingsPath = Path.Combine(tempRoot, "settings.json");
try
{
    var store = new SettingsStore(settingsPath);
    store.Save(settings);
    var loaded = store.Load();
    Check("settings round-trip save directory", loaded.SaveDirectory == settings.SaveDirectory);
    Check("settings round-trip hotkeys", loaded.CaptureHotkey == settings.CaptureHotkey);
    Check("settings round-trip animation toggle", loaded.AnimationsEnabled == settings.AnimationsEnabled);
    Check("settings round-trip watermark toggle", !loaded.WatermarkEnabled);
    Check("settings round-trip scale", Math.Abs(loaded.ToolbarScale - settings.ToolbarScale) < 0.001);
    Check("settings round-trip window position", loaded.WindowLeft == settings.WindowLeft && loaded.WindowTop == settings.WindowTop);

    File.WriteAllText(settingsPath, "{ broken json");
    var fallback = store.Load();
    Check("corrupt settings fall back to defaults", fallback.AnimationsEnabled && !fallback.SoundEnabled);
    Check("corrupt settings are preserved", File.Exists(settingsPath + ".corrupt"));
}
finally
{
    if (Directory.Exists(tempRoot))
    {
        Directory.Delete(tempRoot, true);
    }
}

if (failures.Count > 0)
{
    Console.Error.WriteLine($"{failures.Count} smoke check(s) failed.");
    return 1;
}

Console.WriteLine("All Miao Cap smoke checks passed.");
return 0;
