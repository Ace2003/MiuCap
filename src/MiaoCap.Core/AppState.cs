namespace MiaoCap.Core;

public enum AppState
{
    Idle,
    SelectingCaptureRegion,
    ScreenshotReady,
    SelectingRecordingRegion,
    Recording,
    AnnotatingScreenshot,
    AnnotatingRecording,
    Exporting,
    Error
}
