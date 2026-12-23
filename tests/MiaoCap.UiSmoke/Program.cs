using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using MiaoCap;
using MiaoCap.Core;
using MiaoCap.Core.Annotation;
using MiaoCap.Services;
using MiaoCap.Utilities;
using MiaoCap.ViewModels;
using MiaoCap.Views;

return RunOnStaThread();

static int RunOnStaThread()
{
    Exception? failure = null;
    var exitCode = 1;
    var thread = new Thread(() =>
    {
        try
        {
            exitCode = Run();
        }
        catch (Exception exception)
        {
            failure = exception;
        }
    });
    thread.SetApartmentState(ApartmentState.STA);
    thread.Start();
    thread.Join();

    if (failure is not null)
    {
        Console.Error.WriteLine(failure);
        return 1;
    }

    return exitCode;
}

static int Run()
{
    var failures = new List<string>();

    void Check(string name, bool condition)
    {
        Console.WriteLine($"{(condition ? "PASS" : "FAIL")} {name}");
        if (!condition)
        {
            failures.Add(name);
        }
    }

    try
    {
        var app = new App();
        app.InitializeComponent();
        Strings.CurrentLanguage = "zh-CN";

        var settings = new AppSettings
        {
            AnimationsEnabled = false,
            SoundEnabled = false,
            AlwaysOnTop = false,
            RunOnStartup = false,
            Language = "zh-CN"
        };
        var viewModel = new MainViewModel(settings);
        var mainWindow = new MainWindow(viewModel, settings, _ => { });
        var settingsWindow = new SettingsWindow(settings);
        var previewWindow = new ScreenshotPreviewWindow(
            CreateSyntheticScreenshot(),
            "preview.png",
            settings,
            () => { });
        var recordingWindow = new RecordingControlWindow(new CaptureRegion(0, 0, 100, 100), settings);
        var snapshotWindow = new ScreenshotAnnotationWindow(CreateSyntheticScreenshot(), settings);
        var recordingToolBarWindow = new AnnotationToolBarWindow(new CaptureRegion(100, 100, 800, 450), settings);
        var recordingStartWindow = new RecordingStartWindow(new CaptureRegion(100, 100, 800, 450), settings);
        var annotationToolBar = new AnnotationToolBar();
        var annotationCanvas = new AnnotationCanvas();
        Window? annotationHost = null;
        ScreenshotAnnotationWindow? visualAnnotationWindow = null;
        Layout(mainWindow, 260, 210);
        Layout(settingsWindow, 570, 660);
        Layout(previewWindow, 900, 650);
        Layout(recordingWindow, 320, 68);
        Layout(snapshotWindow, snapshotWindow.Width, snapshotWindow.Height);

        try
        {
            var miu = FindByName(mainWindow, "Miu");
            Check("floating toolbar uses Miu mascot", miu?.GetType().Name == "MiuControl");
            var miuImage = miu is null ? null : FindByName(miu, "MiuImage") as System.Windows.Controls.Image;
            Check("Miu component uses the Miu1 artwork asset", miuImage?.Source?.ToString()?.Contains("Miu1.png", StringComparison.OrdinalIgnoreCase) == true);
            var watermarkService = typeof(ScreenCaptureService).Assembly.GetType("MiaoCap.Services.WatermarkService");
            Check("capture pipeline has a Miu watermark service", watermarkService is not null);
            Check("Miu exposes capture and record effects", miu?.GetType().GetMethod("PlayCapture") is not null && miu.GetType().GetMethod("PlayRecord") is not null);
            Check("Miu exposes capture and record hover effects", miu?.GetType().GetMethod("PlayCaptureHover") is not null && miu.GetType().GetMethod("PlayRecordHover") is not null);
            if (miu is not null)
            {
                Check("Miu has capture swoosh layers", FindByName(miu, "CaptureSwoosh0") is not null && FindByName(miu, "CaptureSwoosh1") is not null);
                Check("Miu has an extra recording fog layer", FindByName(miu, "RecordFog2") is not null);
                var captureHover = (miu as FrameworkElement)?.FindResource("CaptureHoverStoryboard") as Storyboard;
                Check("capture hover animates the icy swoosh trails", captureHover is not null && captureHover.Children.Cast<Timeline>().Any(timeline => Storyboard.GetTargetName(timeline) == "CaptureSwoosh0"));
                var recordHover = (miu as FrameworkElement)?.FindResource("RecordHoverStoryboard") as Storyboard;
                Check("record hover animates drifting fog", recordHover is not null && recordHover.Children.Cast<Timeline>().Any(timeline => Storyboard.GetTargetName(timeline) == "RecordFog2"));
                Check("record hover delays the red button pulse", recordHover is not null && recordHover.Children.Cast<Timeline>().Any(timeline => Storyboard.GetTargetName(timeline) == "RecordButtonHighlight" && timeline.BeginTime > TimeSpan.Zero));
            }
            var soundService = typeof(ScreenCaptureService).Assembly.GetType("MiaoCap.Services.SoundService");
            Check("capture pipeline has a sound service", soundService is not null);
            Check("app settings expose watermark toggle", typeof(AppSettings).GetProperty("WatermarkEnabled") is not null);
            Check("Miu artwork keeps capture and record embedded with Settings on the charm", CountButtons(mainWindow) == 3);
            Check("Miu charm opens Settings", FindByName(miu!, "SettingsHitArea") is Button);

            var captureHitArea = FindByName(miu!, "CaptureHitArea") as Button;
            var recordHitArea = FindByName(miu!, "RecordHitArea") as Button;
            Check("Miu image has an embedded capture hit area", captureHitArea is not null);
            Check("Miu image has an embedded record hit area", recordHitArea is not null);
            var captureRequested = false;
            var recordRequested = false;
            if (miu is not null && captureHitArea is not null && recordHitArea is not null)
            {
                var captureEvent = miu.GetType().GetEvent("CaptureRequested");
                var recordEvent = miu.GetType().GetEvent("RecordRequested");
                EventHandler captureHandler = (_, _) => captureRequested = true;
                EventHandler recordHandler = (_, _) => recordRequested = true;
                captureEvent?.AddEventHandler(miu, captureHandler);
                recordEvent?.AddEventHandler(miu, recordHandler);
                captureHitArea.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                recordHitArea.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                captureEvent?.RemoveEventHandler(miu, captureHandler);
                recordEvent?.RemoveEventHandler(miu, recordHandler);
            }
            Check("embedded capture area raises CaptureRequested", captureRequested);
            Check("embedded record area raises RecordRequested", recordRequested);

            var topmostMenuItem = mainWindow.ContextMenu?.Items.OfType<MenuItem>().FirstOrDefault(item => item.Name == "AlwaysOnTopMenuItem");
            var topmostBinding = topmostMenuItem is null ? null : System.Windows.Data.BindingOperations.GetBinding(topmostMenuItem, MenuItem.IsCheckedProperty);
            Check("context menu checkbox binding is one-way", topmostBinding?.Mode == System.Windows.Data.BindingMode.OneWay);
            Check("process assembly is named MiuCap", typeof(MainWindow).Assembly.GetName().Name == "MiuCap");

            var trayIconVisibility = typeof(TrayService).GetProperty("IsIconVisible", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            Check("tray service exposes icon visibility", trayIconVisibility is not null);
            if (trayIconVisibility is not null)
            {
                using var trayService = new TrayService(() => { }, () => { }, () => { });
                Check("system tray icon is visible", trayIconVisibility.GetValue(trayService) is true);
            }

            var watermarkStream = Application.GetResourceStream(new Uri("pack://application:,,,/MiuCap;component/Assets/Miao/MiuWatermark.png"))?.Stream;
            Check("Miu watermark resource is packaged", watermarkStream is not null);
            if (watermarkStream is not null)
            {
                using var watermark = new System.Drawing.Bitmap(watermarkStream);
                Check("Miu watermark corner is transparent", watermark.GetPixel(0, 0).A < 16);
            }

            var cleanMiuStream = Application.GetResourceStream(new Uri("pack://application:,,,/MiuCap;component/Assets/Miao/MiuClean.png"))?.Stream;
            Check("cleaned Miu resource is packaged", cleanMiuStream is not null);
            if (cleanMiuStream is not null)
            {
                using var cleanMiu = new System.Drawing.Bitmap(cleanMiuStream);
                var devicePixel = cleanMiu.GetPixel(cleanMiu.Width / 2, cleanMiu.Height / 2);
                Check("Miu device frame keeps its gray-blue fill", devicePixel.A > 200 && devicePixel.B > devicePixel.R);
            }

            System.IO.Stream? miu1Stream = null;
            try
            {
                miu1Stream = Application.GetResourceStream(new Uri("pack://application:,,,/MiuCap;component/Assets/Miao/Miu1.png"))?.Stream;
            }
            catch (System.IO.IOException)
            {
            }
            Check("Miu1 resource is packaged", miu1Stream is not null);
            var applicationIconPath = Path.Combine(FindRepositoryRoot(), "src", "MiaoCap", "Assets", "Miao", "icon.ico");
            Check("application icon is generated from icon.png", File.Exists(applicationIconPath));
            if (miu1Stream is not null)
            {
                using var miu1 = new System.Drawing.Bitmap(miu1Stream);
                Check("Miu1 keeps a transparent exterior", miu1.GetPixel(0, 0).A < 16);
                var bodyPixel = miu1.GetPixel(600, 220);
                Check("Miu1 keeps the ice-blue body fill", bodyPixel.A > 200 && bodyPixel.B > bodyPixel.R + 40);
                var devicePixel = miu1.GetPixel(650, 600);
                Check("Miu1 keeps the device panel dark", devicePixel.A > 200 && devicePixel.R < 120 && devicePixel.G < 120 && devicePixel.B < 160);
                var hasRedDetail = false;
                var hasLightBlueDetail = false;
                for (var y = 600; y < 930; y += 4)
                {
                    for (var x = 380; x < 820; x += 4)
                    {
                        var pixel = miu1.GetPixel(x, y);
                        if (pixel.A <= 200)
                        {
                            continue;
                        }

                        hasRedDetail |= pixel.R > pixel.G + 40 && pixel.R > pixel.B + 40;
                        hasLightBlueDetail |= pixel.B > pixel.R + 30 && pixel.B > pixel.G + 10 && pixel.B > 180;
                    }
                }

                Check("Miu1 preserves the red record-button detail", hasRedDetail);
                Check("Miu1 preserves the light-blue capture-button detail", hasLightBlueDetail);
            }

            var exitButton = FindByName(settingsWindow, "ExitButton") as Button;
            Check("settings has an Exit button", exitButton is not null);
            var languageCombo = FindByName(settingsWindow, "LanguageCombo") as ComboBox;
            Check("settings offers Simplified Chinese and English", languageCombo is not null && languageCombo.Items.Count == 2 && languageCombo.SelectedIndex == 0);
            Check("Simplified Chinese is the default language", settings.Language == "zh-CN");
            Strings.CurrentLanguage = "en-US";
            Check("English translates annotation tools", Strings.Get("Rectangle") == "Rectangle" && Strings.Get("Occlusion") == "Occlude" && Strings.Get("Undo") == "Undo");
            Check("English translates settings and recording text", Strings.Get("Color") == "Color" && Strings.Get("FontSize") == "Font size" && Strings.Get("RecordingStart") == "Recording…" && Strings.Get("CloseSnapshot") == "Close snapshot");
            var englishMiu = new MiaoCap.Assets.Miao.MiuControl();
            var englishCapture = FindByName(englishMiu, "CaptureHitArea") as Button;
            var englishRecord = FindByName(englishMiu, "RecordHitArea") as Button;
            var englishSettings = FindByName(englishMiu, "SettingsHitArea") as Button;
            Check("Miu action tooltips are localized in English", englishCapture?.ToolTip as string == "Capture" && englishRecord?.ToolTip as string == "Record" && englishSettings?.ToolTip as string == "Settings");
            var englishRecordingStart = new RecordingStartWindow(new CaptureRegion(0, 0, 100, 100), settings);
            var englishRecordingText = FindByName(englishRecordingStart, "RecordingText") as TextBlock;
            Check("recording start status is localized in English", englishRecordingText?.Text == "Recording…");
            englishRecordingStart.Close();
            Strings.CurrentLanguage = "zh-CN";
            Check("settings has a watermark toggle", FindByName(settingsWindow, "WatermarkCheck") is CheckBox);
            Check("settings has a sound test button", FindByName(settingsWindow, "SoundTestButton") is Button);
            Check("settings Exit button is localized", exitButton?.Content as string == Strings.Get("Exit"));

            var exitEvent = typeof(SettingsWindow).GetEvent("ExitRequested");
            var exitRaised = false;
            if (exitButton is not null && exitEvent is not null)
            {
                EventHandler handler = (_, _) => exitRaised = true;
                exitEvent.AddEventHandler(settingsWindow, handler);
                exitButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                exitEvent.RemoveEventHandler(settingsWindow, handler);
            }

            Check("settings Exit button raises ExitRequested", exitRaised);

            var previewAnnotateButton = FindByName(previewWindow, "AnnotateButton") as Button;
            Check("screenshot preview has a visible Annotate button", previewAnnotateButton?.Content as string == Strings.Get("AnnotateTooltip"));
            Check("screenshot preview supports resizing and maximizing", previewWindow.ResizeMode == ResizeMode.CanResize);
            var maximizeButton = FindByName(previewWindow, "MaximizeButton") as Button;
            Check("screenshot preview has a maximize button", maximizeButton is not null);
            var previewImage = FindByName(previewWindow, "PreviewImage") as System.Windows.Controls.Image;
            Check("screenshot preview uses high-quality image scaling", previewImage is not null && RenderOptions.GetBitmapScalingMode(previewImage) == BitmapScalingMode.HighQuality);
            if (maximizeButton is not null)
            {
                maximizeButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Check("screenshot preview maximize button maximizes the window", previewWindow.WindowState == WindowState.Maximized);
                maximizeButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Check("screenshot preview maximize button restores the window", previewWindow.WindowState == WindowState.Normal);
            }

            var previewAnnotationRaised = false;
            if (previewAnnotateButton is not null)
            {
                previewWindow.AnnotationRequested += (_, _) => previewAnnotationRaised = true;
                previewAnnotateButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            }
            Check("screenshot Annotate button requests annotation", previewAnnotationRaised);

            Check("screenshot snapshot is borderless", snapshotWindow.WindowStyle == WindowStyle.None && snapshotWindow.Background is System.Windows.Media.SolidColorBrush backgroundBrush && backgroundBrush.Color.A == 0);
            var workArea = SystemParameters.WorkArea;
            Check("screenshot snapshot uses about three quarters of the screen", snapshotWindow.Width >= workArea.Width * 0.6 && snapshotWindow.Width <= workArea.Width * 0.8 && snapshotWindow.Height >= workArea.Height * 0.6 && snapshotWindow.Height <= workArea.Height * 0.8);
            var snapshotToolBar = FindByName(snapshotWindow, "SnapshotToolBar");
            Check("screenshot snapshot has its own toolbar", snapshotToolBar is not null);
            if (snapshotToolBar is not null)
            {
                Check("screenshot toolbar has the requested actions",
                    FindByName(snapshotToolBar, "MoveToolButton") is not null &&
                    FindByName(snapshotToolBar, "ArrowToolButton") is not null &&
                    FindByName(snapshotToolBar, "PenToolButton") is not null &&
                    FindByName(snapshotToolBar, "RectangleToolButton") is not null &&
                    FindByName(snapshotToolBar, "TextToolButton") is not null &&
                    FindByName(snapshotToolBar, "OcclusionToolButton") is not null &&
                    FindByName(snapshotToolBar, "UndoButton") is not null &&
                    FindByName(snapshotToolBar, "CopyButton") is not null &&
                    FindByName(snapshotToolBar, "SaveAsButton") is not null);
                Check("screenshot toolbar exposes undo, copy, and save-as actions", snapshotToolBar.GetType().GetEvent("UndoRequested") is not null && snapshotToolBar.GetType().GetEvent("CopyRequested") is not null && snapshotToolBar.GetType().GetEvent("SaveAsRequested") is not null);
                Check("screenshot toolbar defaults to move", snapshotToolBar.GetType().GetProperty("CurrentTool")?.GetValue(snapshotToolBar) is AnnotationTool tool && tool.ToString() == "Move");
                var screenshotToolBarSurface = FindByName(snapshotToolBar, "ScreenshotToolBarSurface") as Border;
                Check("screenshot toolbar is semi-transparent light blue", screenshotToolBarSurface is not null && screenshotToolBarSurface.Background is System.Windows.Media.SolidColorBrush screenshotToolBarBackground && screenshotToolBarBackground.Color.A > 0 && screenshotToolBarBackground.Color.A < 255);
            }

            var snapshotCanvas = FindByName(snapshotWindow, "Canvas") as AnnotationCanvas;
            var annotationEnabledProperty = snapshotCanvas?.GetType().GetProperty("AnnotationEnabled");
            Check("screenshot snapshot starts with annotation disabled", annotationEnabledProperty is not null && !(bool)annotationEnabledProperty.GetValue(snapshotCanvas!)!);
            var snapshotSurface = typeof(AnnotationCanvas).GetField("Surface", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.GetValue(snapshotCanvas) as AnnotationSurface;
            Check("snapshot canvas ignores drawing until a tool is selected", snapshotCanvas is not null && !snapshotCanvas.AnnotationEnabled && snapshotSurface is not null && !snapshotSurface.IsHitTestVisible);
            var snapshotTextTool = FindByName(snapshotToolBar!, "TextToolButton") as Button;
            snapshotTextTool?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Check("clicking a snapshot tool enables annotation", snapshotCanvas is not null && snapshotCanvas.AnnotationEnabled && snapshotCanvas.Tool == AnnotationTool.Text);
            var snapshotMoveTool = FindByName(snapshotToolBar!, "MoveToolButton") as Button;
            snapshotMoveTool?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Check("clicking Move returns the snapshot to browse mode", snapshotCanvas is not null && !snapshotCanvas.AnnotationEnabled && snapshotCanvas.Tool.ToString() == "Move");
            var snapshotCloseButton = FindByName(snapshotWindow, "CloseSnapshotButton") as Button;
            Check("snapshot close button is borderless and transparent", snapshotCloseButton is not null && snapshotCloseButton.BorderThickness == new Thickness(0) && snapshotCloseButton.Background is System.Windows.Media.SolidColorBrush closeBackground && closeBackground.Color.A == 0);

            var snapshotImage = FindByName(snapshotWindow, "SourceImage") as System.Windows.Controls.Image;
            Check("screenshot snapshot uses high-quality scaling", snapshotImage is not null && RenderOptions.GetBitmapScalingMode(snapshotImage) == BitmapScalingMode.HighQuality);
            Check("recording annotation toolbar keeps a single row without the mascot card", FindByName(recordingToolBarWindow, "ToolMiu") is null && FindByName(recordingToolBarWindow, "ToolBar") is not null);
            Check("recording annotation toolbar includes the arrow tool", FindByName(recordingToolBarWindow, "ArrowToolButton") is not null);
            recordingToolBarWindow.Show();
            recordingToolBarWindow.UpdateLayout();
            recordingToolBarWindow.PositionOutsideRegion(new CaptureRegion(100, 100, 800, 450));
            var toolbarDpi = VisualTreeHelper.GetDpi(recordingToolBarWindow);
            var toolbarWidth = recordingToolBarWindow.ActualWidth * toolbarDpi.DpiScaleX;
            var expectedToolbarLeft = (SystemParameters.VirtualScreenLeft + (SystemParameters.VirtualScreenWidth - toolbarWidth) / 2) / toolbarDpi.DpiScaleX;
            var expectedToolbarTop = (SystemParameters.VirtualScreenTop + 8) / toolbarDpi.DpiScaleY;
            Check("recording annotation toolbar is centered at the screen top", Math.Abs(recordingToolBarWindow.Top - expectedToolbarTop) <= 12 && Math.Abs(recordingToolBarWindow.Left - expectedToolbarLeft) <= 12);
            var toolBarSurface = FindByName(recordingToolBarWindow, "ToolBarSurface") as Border;
            Check("recording annotation toolbar is semi-transparent", toolBarSurface is not null && toolBarSurface.Background is System.Windows.Media.SolidColorBrush toolBarBackground && toolBarBackground.Color.A > 0 && toolBarBackground.Color.A < 255);
            var arrowToolButton = FindByName(recordingToolBarWindow, "ArrowToolButton") as Button;
            Check("recording annotation toolbar is more compact", arrowToolButton is not null && arrowToolButton.Height <= 34 && recordingToolBarWindow.ActualWidth <= 920);
            var beginToolbarDrag = recordingToolBarWindow.GetType().GetMethod("BeginToolbarDrag", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            var dragToolbarTo = recordingToolBarWindow.GetType().GetMethod("DragToolbarTo", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            var endToolbarDrag = recordingToolBarWindow.GetType().GetMethod("EndToolbarDrag", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            Check("recording annotation toolbar supports top-edge dragging", beginToolbarDrag is not null && dragToolbarTo is not null && endToolbarDrag is not null);
            if (beginToolbarDrag is not null && dragToolbarTo is not null && endToolbarDrag is not null)
            {
                var beforeDragLeft = recordingToolBarWindow.Left;
                var beforeDragTop = recordingToolBarWindow.Top;
                beginToolbarDrag.Invoke(recordingToolBarWindow, new object[] { 0 });
                dragToolbarTo.Invoke(recordingToolBarWindow, new object[] { 80 });
                endToolbarDrag.Invoke(recordingToolBarWindow, null);
                Check("recording annotation toolbar drags horizontally without changing its top position", Math.Abs(recordingToolBarWindow.Left - beforeDragLeft - 80) < 0.01 && Math.Abs(recordingToolBarWindow.Top - beforeDragTop) < 0.01);
            }
            Check("recording annotation toolbar hides immediately on deactivation", recordingToolBarWindow.GetType().GetMethod("ToolbarWindow_Deactivated", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic) is not null);
            Check("recording annotation toolbar supports auto-hide and reveal", recordingToolBarWindow.GetType().GetMethod("HideToolbar") is not null && recordingToolBarWindow.GetType().GetMethod("ShowToolbar") is not null);
            recordingToolBarWindow.HideToolbar();
            Check("recording annotation toolbar retracts after inactivity", !recordingToolBarWindow.IsVisible);
            recordingToolBarWindow.ShowToolbar();
            Check("recording annotation toolbar can be revealed again", recordingToolBarWindow.IsVisible);
            recordingToolBarWindow.Hide();

            var recordingSurface = FindByName(recordingWindow, "RecordingSurface") as Border;
            Check("recording control surface is semi-transparent", recordingSurface is not null && recordingSurface.Background is System.Windows.Media.SolidColorBrush recordingBackground && recordingBackground.Color.A > 0 && recordingBackground.Color.A < 255);
            var recordingCancelButton = FindByName(recordingWindow, "CancelButton") as Button;
            Check("recording controls have a Cancel button", recordingCancelButton is not null);
            Check("recording controls expose cancellation", recordingWindow.GetType().GetEvent("CancelRequested") is not null);
            Check("recording controls are compact", recordingWindow.Width <= 340 && recordingWindow.Height <= 80);
            Check("recording controls show only the status dot and actions", FindByName(recordingWindow, "RecordDot") is not null && FindByName(recordingWindow, "TimerText") is null && FindByName(recordingWindow, "ControlMiu") is null);
            Check("recording controls support window dragging", recordingWindow.GetType().GetMethod("RecordingSurface_MouseLeftButtonDown", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic) is not null);
            var recordingCloseTimer = recordingStartWindow.GetType().GetField("_closeTimer", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.GetValue(recordingStartWindow) as System.Windows.Threading.DispatcherTimer;
            Check("recording start feedback no longer blocks startup", recordingCloseTimer is not null && recordingCloseTimer.Interval <= TimeSpan.FromMilliseconds(400));
            var recordingCancelRaised = false;
            if (recordingCancelButton is not null)
            {
                recordingWindow.CancelRequested += (_, _) => recordingCancelRaised = true;
                recordingCancelButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            }
            Check("recording Cancel button raises cancellation", recordingCancelRaised);

            var recordingAnnotateButton = FindByName(recordingWindow, "AnnotateButton") as Button;
            Check("recording controls have a visible Annotate button", recordingAnnotateButton?.Content as string == Strings.Get("AnnotateTooltip"));
            var recordingAnnotationRaised = false;
            if (recordingAnnotateButton is not null)
            {
                recordingWindow.AnnotateRequested += (_, _) => recordingAnnotationRaised = true;
                recordingAnnotateButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            }
            Check("recording Annotate button requests live annotation", recordingAnnotationRaised);

            Check("annotation toolbar has a color picker", FindByName(annotationToolBar, "ColorButton") is Button);
            Check("annotation toolbar has a font size selector", FindByName(annotationToolBar, "FontSizeCombo") is ComboBox);
            Check("annotation toolbar exposes color changes", annotationToolBar.GetType().GetEvent("ColorChanged") is not null);
            Check("annotation toolbar exposes font size changes", annotationToolBar.GetType().GetEvent("FontSizeChanged") is not null);
            Check("annotation toolbar has named tool buttons",
                FindByName(annotationToolBar, "ArrowToolButton") is Button &&
                FindByName(annotationToolBar, "RectangleToolButton") is Button &&
                FindByName(annotationToolBar, "TextToolButton") is Button &&
                FindByName(annotationToolBar, "PenToolButton") is Button &&
                FindByName(annotationToolBar, "OcclusionToolButton") is Button);
            Check("annotation canvas starts with drawing disabled", !annotationCanvas.AnnotationEnabled);
            Check("annotation text editor defaults to a readable size", annotationCanvas.TextFontSize >= 24);

            Check("annotation toolbar defaults to arrow", annotationToolBar.CurrentTool == AnnotationTool.Arrow);
            var rectangleToolButton = FindByName(annotationToolBar, "RectangleToolButton") as Button;
            var activeToolChanged = false;
            if (rectangleToolButton is not null)
            {
                annotationToolBar.ToolSelected += (_, _) => activeToolChanged = true;
                rectangleToolButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            }
            Check("annotation toolbar updates the active tool", activeToolChanged && annotationToolBar.CurrentTool == AnnotationTool.Rectangle);

            Check("annotation tools default to red", annotationToolBar.CurrentColor == "#E53935");
            Check("screenshot tools default to red", snapshotToolBar?.GetType().GetProperty("CurrentColor")?.GetValue(snapshotToolBar) as string == "#E53935");
            Check("annotation canvas defaults to red", annotationCanvas.Color == "#E53935");

            var selectColorMethod = annotationToolBar.GetType().GetMethod("SelectColor");
            Check("annotation toolbar can apply a selected color", selectColorMethod is not null);
            if (selectColorMethod is not null)
            {
                var colorChanged = false;
                annotationToolBar.ColorChanged += (_, _) => colorChanged = true;
                selectColorMethod.Invoke(annotationToolBar, new object[] { "#22CC88" });
                Check("selected annotation color is applied and announced", colorChanged && annotationToolBar.CurrentColor == "#22CC88");
            }

            var fontSizeCombo = FindByName(annotationToolBar, "FontSizeCombo") as ComboBox;
            var fontSizeChanged = false;
            if (fontSizeCombo is not null)
            {
                annotationToolBar.FontSizeChanged += (_, _) => fontSizeChanged = true;
                fontSizeCombo.SelectedIndex = 3;
                Check("font size selector updates annotation text size", fontSizeChanged && annotationToolBar.TextFontSize == 32);
            }

            var textEditor = FindByName(annotationCanvas, "TextEditor") as FrameworkElement;
            Check("legacy text editor implementation is removed", FindByName(annotationCanvas, "InlineTextEditor") is null && FindByName(annotationCanvas, "InlineTextBox") is null);
            if (textEditor is not null)
            {
                annotationHost = new Window
                {
                    Content = annotationCanvas,
                    Width = 820,
                    Height = 470,
                    WindowStyle = WindowStyle.None,
                    ShowInTaskbar = false,
                    Topmost = true
                };
                annotationHost.Show();
                annotationHost.UpdateLayout();
                annotationCanvas.Width = 800;
                annotationCanvas.Height = 450;
                annotationCanvas.Measure(new System.Windows.Size(800, 450));
                annotationCanvas.Arrange(new System.Windows.Rect(0, 0, 800, 450));
                annotationCanvas.UpdateLayout();

                annotationCanvas.TextFontSize = 24;
                var showCenteredTextEditor = typeof(AnnotationCanvas).GetMethod("ShowTextEditorAtCenter", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                Check("annotation canvas can open the text editor centered", showCenteredTextEditor is not null);
                showCenteredTextEditor?.Invoke(annotationCanvas, null);
                Check("text editor uses a compact Paint-like size", textEditor.Width <= 200 && textEditor.Height <= 60);
                var expectedEditorLeft = (800 - textEditor.Width) / 2;
                var expectedEditorTop = (450 - textEditor.Height) / 2;
                Check("text editor opens in the snapshot center", Math.Abs(Canvas.GetLeft(textEditor) - expectedEditorLeft) < 0.01 && Math.Abs(Canvas.GetTop(textEditor) - expectedEditorTop) < 0.01);

                var editorTextBox = FindByName(textEditor, "Editor") as TextBox;
                Check("inline editor follows the selected font size", editorTextBox is not null && Math.Abs(editorTextBox.FontSize - 24) < 0.01);
                if (editorTextBox is not null)
                {
                    var emptyEnter = new KeyEventArgs(Keyboard.PrimaryDevice, System.Windows.PresentationSource.FromVisual(editorTextBox), Environment.TickCount, Key.Enter)
                    {
                        RoutedEvent = Keyboard.KeyDownEvent
                    };
                    editorTextBox.RaiseEvent(emptyEnter);
                    Check("Enter on empty text cancels the editor", textEditor.Visibility == Visibility.Collapsed);
                    showCenteredTextEditor?.Invoke(annotationCanvas, null);
                    var rightClick = new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Right)
                    {
                        RoutedEvent = UIElement.PreviewMouseRightButtonDownEvent
                    };
                    annotationCanvas.RaiseEvent(rightClick);
                    Check("right-click cancels the text editor", textEditor.Visibility == Visibility.Collapsed);
                    showCenteredTextEditor?.Invoke(annotationCanvas, null);
                }

                var editorBorder = FindByName(textEditor, "EditorBorder") as System.Windows.Shapes.Rectangle;
                Check("text editor has a thin transparent Paint-style border", editorBorder is not null && editorBorder.StrokeThickness <= 1.5 && editorBorder.Fill is System.Windows.Media.SolidColorBrush textFill && textFill.Color.A == 0);

                var moveTextEditorMethod = typeof(AnnotationCanvas).GetMethod("MoveTextEditorTo", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                Check("annotation canvas can move the text editor by canvas coordinates", moveTextEditorMethod is not null);
                if (moveTextEditorMethod is not null)
                {
                    moveTextEditorMethod.Invoke(annotationCanvas, new object[] { new AnnotationPoint(160, 140) });
                    var expectedMoveLeft = 160 - (editorTextBox?.Padding.Left ?? 0);
                    var expectedMoveTop = 140 - (editorTextBox?.Padding.Top ?? 0);
                    Check("text editor follows canvas-coordinate movement", Math.Abs(Canvas.GetLeft(textEditor) - expectedMoveLeft) < 0.01 && Math.Abs(Canvas.GetTop(textEditor) - expectedMoveTop) < 0.01);

                    var prepareDragMethod = textEditor.GetType().GetMethod("PrepareDrag", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                    var dragToMethod = textEditor.GetType().GetMethod("DragTo", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                    var endDragMethod = textEditor.GetType().GetMethod("EndDrag", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                    Check("text editor exposes stable canvas-coordinate dragging", prepareDragMethod is not null && dragToMethod is not null && endDragMethod is not null);
                    if (prepareDragMethod is not null && dragToMethod is not null && endDragMethod is not null)
                    {
                        var dragStart = new System.Windows.Point(Canvas.GetLeft(textEditor) + 30, Canvas.GetTop(textEditor) + 20);
                        var dragStartLeft = Canvas.GetLeft(textEditor);
                        var dragStartTop = Canvas.GetTop(textEditor);
                        prepareDragMethod.Invoke(textEditor, new object[] { dragStart });
                        dragToMethod.Invoke(textEditor, new object[] { new System.Windows.Point(dragStart.X + 2, dragStart.Y + 1) });
                        Check("small movement keeps caret editing", Math.Abs(Canvas.GetLeft(textEditor) - dragStartLeft) < 0.01 && Math.Abs(Canvas.GetTop(textEditor) - dragStartTop) < 0.01);
                        dragToMethod.Invoke(textEditor, new object[] { new System.Windows.Point(dragStart.X + 60, dragStart.Y + 40) });
                        Check("text box follows the grabbed point without drift", Math.Abs((Canvas.GetLeft(textEditor) - dragStartLeft) - 60) < 0.01 && Math.Abs((Canvas.GetTop(textEditor) - dragStartTop) - 40) < 0.01);
                        dragToMethod.Invoke(textEditor, new object[] { new System.Windows.Point(0, 0) });
                        Check("text box can drag fully to the top-left corner", Math.Abs(Canvas.GetLeft(textEditor)) < 0.01 && Math.Abs(Canvas.GetTop(textEditor)) < 0.01);
                        endDragMethod.Invoke(textEditor, null);
                    }

                    annotationCanvas.Document = new AnnotationDocument();
                    if (editorTextBox is not null)
                    {
                        editorTextBox.Text = "Miu";
                        var enterEvent = new KeyEventArgs(Keyboard.PrimaryDevice, System.Windows.PresentationSource.FromVisual(editorTextBox), Environment.TickCount, Key.Enter)
                        {
                            RoutedEvent = Keyboard.KeyDownEvent
                        };
                        editorTextBox.RaiseEvent(enterEvent);
                        var textShape = annotationCanvas.Document.Snapshot().OfType<TextShape>().FirstOrDefault();
                        Check("Enter commits red text and removes the editor", textShape is not null && textShape.Color == "#E53935" && textEditor.Visibility == Visibility.Collapsed);
                    }
                }
            }

            var visualSource = CreateSyntheticScreenshot();
            visualAnnotationWindow = new ScreenshotAnnotationWindow(visualSource, settings);
            visualAnnotationWindow.Show();
            visualAnnotationWindow.UpdateLayout();
            var visualCanvas = FindByName(visualAnnotationWindow, "Canvas") as AnnotationCanvas;
            if (visualCanvas is not null)
            {
                var visualTextInput = typeof(AnnotationCanvas).GetMethod("ShowTextEditorAtCenter", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                visualTextInput?.Invoke(visualCanvas, null);
                var visualTextEditor = FindByName(visualCanvas, "TextEditor") as FrameworkElement;
                var visualTextBox = visualTextEditor is null ? null : FindByName(visualTextEditor, "Editor") as TextBox;
                if (visualTextBox is not null)
                {
                    visualTextBox.Text = "Miu";
                }
            }

            var evidenceDirectory = Path.Combine(FindRepositoryRoot(), "docs", "evidence");
            Directory.CreateDirectory(evidenceDirectory);
            var toolbarEvidence = Path.Combine(evidenceDirectory, "2026-12-22-miu1-toolbar.png");
            mainWindow.Show();
            mainWindow.UpdateLayout();
            var miuControl = (MiaoCap.Assets.Miao.MiuControl)miu!;
            miuControl.AnimationsEnabled = true;
            miuControl.PlayCaptureHover();
            WaitFor(TimeSpan.FromMilliseconds(260));
            var captureHoverEvidence = Path.Combine(evidenceDirectory, "2026-12-24-miu-capture-hover.png");
            RenderToPng(mainWindow, captureHoverEvidence);
            Check("GIF-inspired capture hover renders to runtime evidence", File.Exists(captureHoverEvidence));
            miuControl.PlayRecordHover();
            WaitFor(TimeSpan.FromMilliseconds(520));
            var recordHoverEvidence = Path.Combine(evidenceDirectory, "2026-12-24-miu-record-hover.png");
            RenderToPng(mainWindow, recordHoverEvidence);
            Check("GIF-inspired record hover renders to runtime evidence", File.Exists(recordHoverEvidence));
            miuControl.AnimationsEnabled = false;
            RenderToPng(mainWindow, toolbarEvidence);
            mainWindow.Hide();
            Check("Miu1 toolbar renders to runtime evidence", File.Exists(toolbarEvidence));
            var previewEvidence = Path.Combine(evidenceDirectory, "2026-12-23-screenshot-preview-maximized.png");
            previewWindow.Show();
            previewWindow.WindowState = WindowState.Maximized;
            previewWindow.UpdateLayout();
            RenderToPng(previewWindow, previewEvidence);
            Check("maximized screenshot preview renders to runtime evidence", File.Exists(previewEvidence));
            previewWindow.WindowState = WindowState.Normal;
            previewWindow.Hide();
            var annotationEvidence = Path.Combine(evidenceDirectory, "2026-12-24-screenshot-snapshot.png");
            RenderToPng(visualAnnotationWindow, annotationEvidence);
            Check("borderless screenshot snapshot renders to runtime evidence", File.Exists(annotationEvidence));
            visualAnnotationWindow.Close();
            visualAnnotationWindow = null;
            recordingToolBarWindow.Show();
            recordingToolBarWindow.UpdateLayout();
            var recordingToolbarEvidence = Path.Combine(evidenceDirectory, "2026-12-24-recording-toolbar.png");
            RenderToPng(recordingToolBarWindow, recordingToolbarEvidence);
            Check("recording annotation toolbar renders to runtime evidence", File.Exists(recordingToolbarEvidence));
            recordingToolBarWindow.Hide();
            recordingWindow.ShowControl();
            recordingWindow.UpdateLayout();
            var recordingControlEvidence = Path.Combine(evidenceDirectory, "2026-12-24-recording-control-transparent.png");
            RenderToPng(recordingWindow, recordingControlEvidence);
            Check("semi-transparent recording controls render to runtime evidence", File.Exists(recordingControlEvidence));
            recordingWindow.HideControl();

            var saveAsSuggestionMethod = typeof(ScreenshotPreviewWindow).GetMethod(
                "CreateSaveAsSuggestion",
                System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
            Check("screenshot preview provides a unique Save As suggestion", saveAsSuggestionMethod is not null);
            if (saveAsSuggestionMethod is not null)
            {
                var tempDirectory = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "MiaoCapUiSmoke", Guid.NewGuid().ToString("N"));
                System.IO.Directory.CreateDirectory(tempDirectory);
                try
                {
                    var original = System.IO.Path.Combine(tempDirectory, "capture.png");
                    System.IO.File.WriteAllText(original, "test");
                    var first = (string?)saveAsSuggestionMethod.Invoke(null, new object[] { original });
                    var second = (string?)saveAsSuggestionMethod.Invoke(null, new object[] { original });
                    Check("Save As suggestion avoids the auto-saved file", first is not null && first != original && !System.IO.File.Exists(first));
                    Check("Save As suggestion remains stable while unused", first == second);
                    if (first is not null)
                    {
                        System.IO.File.WriteAllText(first, "copy");
                    }
                    var third = (string?)saveAsSuggestionMethod.Invoke(null, new object[] { original });
                    Check("Save As suggestion skips an existing copy", third is not null && third != first && !System.IO.File.Exists(third));
                }
                finally
                {
                    System.IO.Directory.Delete(tempDirectory, true);
                }
            }
        }
        finally
        {
            recordingStartWindow.Close();
            recordingToolBarWindow.Close();
            snapshotWindow.Close();
            visualAnnotationWindow?.Close();
            annotationHost?.Close();
            previewWindow.Close();
            recordingWindow.Close();
            settingsWindow.Close();
            mainWindow.CloseForExit();
            app.Shutdown();
        }
    }
    catch (Exception exception)
    {
        Console.Error.WriteLine(exception);
        return 1;
    }

    if (failures.Count > 0)
    {
        Console.Error.WriteLine($"{failures.Count} UI smoke check(s) failed.");
        return 1;
    }

    Console.WriteLine("All Miao Cap UI smoke checks passed.");
    return 0;
}

static BitmapSource CreateSyntheticScreenshot()
{
    var visual = new System.Windows.Media.DrawingVisual();
    using (var context = visual.RenderOpen())
    {
        context.DrawRectangle(System.Windows.Media.Brushes.White, null, new System.Windows.Rect(0, 0, 800, 450));
        context.DrawRectangle(new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(14, 29, 48)), null, new System.Windows.Rect(0, 0, 800, 42));
        var title = new System.Windows.Media.FormattedText(
            "Miu Cap runtime verification",
            System.Globalization.CultureInfo.InvariantCulture,
            System.Windows.FlowDirection.LeftToRight,
            new System.Windows.Media.Typeface("Segoe UI"),
            18,
            System.Windows.Media.Brushes.White,
            96);
        context.DrawText(title, new System.Windows.Point(18, 9));
        for (var index = 0; index < 8; index++)
        {
            var y = 70 + index * 38;
            context.DrawRectangle(new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(28, 59, 85)), null, new System.Windows.Rect(28, y, 90 + index * 12, 10));
            context.DrawRectangle(new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(154, 231, 255)), null, new System.Windows.Rect(140, y, 360 - index * 18, 10));
        }
    }

    var bitmap = new System.Windows.Media.Imaging.RenderTargetBitmap(800, 450, 96, 96, PixelFormats.Pbgra32);
    bitmap.Render(visual);
    bitmap.Freeze();
    return bitmap;
}

static void WaitFor(TimeSpan duration)
{
    var frame = new System.Windows.Threading.DispatcherFrame();
    var timer = new System.Windows.Threading.DispatcherTimer(duration, System.Windows.Threading.DispatcherPriority.ApplicationIdle, (_, _) =>
    {
        frame.Continue = false;
    }, System.Windows.Threading.Dispatcher.CurrentDispatcher);
    timer.Start();
    System.Windows.Threading.Dispatcher.PushFrame(frame);
    timer.Stop();
}

static void RenderToPng(Window window, string path)
{
    var width = Math.Max(1, (int)Math.Ceiling(window.ActualWidth));
    var height = Math.Max(1, (int)Math.Ceiling(window.ActualHeight));
    var bitmap = new System.Windows.Media.Imaging.RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
    bitmap.Render(window);
    var encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
    encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bitmap));
    using var stream = File.Create(path);
    encoder.Save(stream);
}

static string FindRepositoryRoot()
{
    var directory = new DirectoryInfo(AppContext.BaseDirectory);
    while (directory is not null)
    {
        if (File.Exists(Path.Combine(directory.FullName, "MiaoCap.slnx")))
        {
            return directory.FullName;
        }

        directory = directory.Parent;
    }

    return Directory.GetCurrentDirectory();
}

static void Layout(Window window, double width, double height)
{
    window.Measure(new System.Windows.Size(width, height));
    window.Arrange(new System.Windows.Rect(0, 0, width, height));
    window.UpdateLayout();
}

static DependencyObject? FindByName(DependencyObject root, string name)
{
    if (root is FrameworkElement element && element.Name == name)
    {
        return root;
    }

    foreach (var logicalChild in System.Windows.LogicalTreeHelper.GetChildren(root))
    {
        if (logicalChild is not DependencyObject child)
        {
            continue;
        }

        var logicalMatch = FindByName(child, name);
        if (logicalMatch is not null)
        {
            return logicalMatch;
        }
    }

    if (root is not System.Windows.Media.Visual and not System.Windows.Media.Media3D.Visual3D)
    {
        return null;
    }

    for (var index = 0; index < System.Windows.Media.VisualTreeHelper.GetChildrenCount(root); index++)
    {
        var child = System.Windows.Media.VisualTreeHelper.GetChild(root, index);
        var match = FindByName(child, name);
        if (match is not null)
        {
            return match;
        }
    }

    return null;
}

static int CountButtons(DependencyObject root)
{
    var count = root is Button ? 1 : 0;
    foreach (var logicalChild in System.Windows.LogicalTreeHelper.GetChildren(root))
    {
        if (logicalChild is DependencyObject child)
        {
            count += CountButtons(child);
        }
    }

    return count;
}
