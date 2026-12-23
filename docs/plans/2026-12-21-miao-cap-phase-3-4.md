# Miao Cap Phase 3/4 Implementation Plan

> **For Claude:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Add real region recording with H.264 MP4 output, recording controls, screenshot annotation, and live recording annotation while keeping control/annotation windows out of the encoded video.

**Architecture:** A `MediaFoundationRecorder` wraps Vortice.MediaFoundation sink-writer encoding. `ScreenRecordingService` captures the selected physical rectangle at 30 FPS with GDI `BitBlt` without `CAPTUREBLT`, which excludes layered WPF control/annotation windows, then composites the current annotation document into each frame before encoding. Annotation shapes live in a testable core document and are rendered by one GDI renderer for both screenshot export and video frames.

**Tech Stack:** C# / .NET 10 / WPF / Vortice.MediaFoundation 3.9.0 / GDI+ / System.Text.Json.

---

### Task 1: Annotation core model

**Files:**
- Create: `src/MiaoCap.Core/Annotation/AnnotationTool.cs`
- Create: `src/MiaoCap.Core/Annotation/AnnotationPoint.cs`
- Create: `src/MiaoCap.Core/Annotation/AnnotationShape.cs`
- Create: `src/MiaoCap.Core/Annotation/AnnotationDocument.cs`
- Modify: `tests/MiaoCap.Smoke/Program.cs`

**Steps:**
1. Add failing smoke checks for add, undo, clear, snapshot isolation, and shape normalization.
2. Implement the annotation document and shape records.
3. Run smoke checks until green.

### Task 2: Media Foundation recorder

**Files:**
- Create: `src/MiaoCap/Services/MediaFoundationRecorder.cs`
- Create: `src/MiaoCap/Services/VideoEncodingOptions.cs`

**Steps:**
1. Wrap the verified sink-writer probe in a reusable IDisposable recorder.
2. Prefer hardware transforms and retry with software transforms if writer creation fails.
3. Normalize H.264 dimensions to even values and expose encoder mode.
4. Build and fix API issues.

### Task 3: Screen recording service

**Files:**
- Create: `src/MiaoCap/Services/ScreenRecordingService.cs`
- Modify: `src/MiaoCap/Services/ScreenCaptureService.cs`
- Modify: `src/MiaoCap/Utilities/NativeMethods.cs`

**Steps:**
1. Refactor bitmap capture so recording can omit `CAPTUREBLT` and exclude layered overlays.
2. Capture and encode frames on a background task at 30 FPS.
3. Finalize MP4 cleanly on stop and release all GDI/MF resources on failure.
4. Record a real test clip and verify MP4 properties.

### Task 4: Recording UI and state

**Files:**
- Create: `src/MiaoCap/Views/RecordingControlWindow.xaml`
- Create: `src/MiaoCap/Views/RecordingControlWindow.xaml.cs`
- Create: `src/MiaoCap/Views/RecordingStartWindow.xaml`
- Create: `src/MiaoCap/Views/RecordingStartWindow.xaml.cs`
- Modify: `src/MiaoCap/Assets/Miao/MiaoControl.xaml`
- Modify: `src/MiaoCap/Assets/Miao/MiaoControl.xaml.cs`
- Modify: `src/MiaoCap/ViewModels/MainViewModel.cs`
- Modify: `src/MiaoCap/App.xaml.cs`

**Steps:**
1. Add bite and typing animations to Miao.
2. Add recording start animation, red indicator, elapsed timer, Stop, and Miao annotation trigger.
3. Route Record hotkey/button through real region recording and stop flow.
4. Verify controls are absent from encoded frames.

### Task 5: Annotation renderer and canvas

**Files:**
- Create: `src/MiaoCap/Services/AnnotationRenderer.cs`
- Create: `src/MiaoCap/Views/AnnotationSurface.xaml`
- Create: `src/MiaoCap/Views/AnnotationSurface.xaml.cs`
- Create: `src/MiaoCap/Views/AnnotationCanvas.xaml`
- Create: `src/MiaoCap/Views/AnnotationCanvas.xaml.cs`
- Create: `src/MiaoCap/Views/AnnotationToolBar.xaml`
- Create: `src/MiaoCap/Views/AnnotationToolBar.xaml.cs`

**Steps:**
1. Render arrow, rectangle, text, pen, and opaque occlusion to GDI.
2. Build a reusable WPF annotation canvas with mouse drawing and inline text entry.
3. Add undo, clear, and done controls.
4. Verify screenshot export merges annotations into pixels.

### Task 6: Screenshot annotation

**Files:**
- Create: `src/MiaoCap/Views/ScreenshotAnnotationWindow.xaml`
- Create: `src/MiaoCap/Views/ScreenshotAnnotationWindow.xaml.cs`
- Modify: `src/MiaoCap/Views/ScreenshotPreviewWindow.xaml.cs`
- Modify: `src/MiaoCap/App.xaml.cs`

**Steps:**
1. Open annotation from preview Miao or global hotkey.
2. Draw on the frozen screenshot and export a new annotated PNG.
3. Update preview and clipboard with the merged image.
4. Verify occlusion pixels are replaced in the output file.

### Task 7: Live recording annotation

**Files:**
- Create: `src/MiaoCap/Views/RecordingAnnotationOverlay.xaml`
- Create: `src/MiaoCap/Views/RecordingAnnotationOverlay.xaml.cs`
- Modify: `src/MiaoCap/App.xaml.cs`
- Modify: `src/MiaoCap/ViewModels/MainViewModel.cs`

**Steps:**
1. Show a layered annotation overlay over the recording region.
2. Keep recording active while entering/exiting annotation.
3. Composite the document into every encoded frame and exclude the overlay itself.
4. Record a clip with annotation and verify the shape appears in the video.

### Task 8: Verification and docs

**Files:**
- Modify: `README.md`
- Modify: `docs/PROGRESS.md`
- Modify: `docs/BUILD_IN_PUBLIC.md`
- Modify: `docs/evidence/README.md`

**Steps:**
1. Run full Release build and smoke tests.
2. Record real clips with and without annotation.
3. Verify MP4 dimensions, duration, file size, and visible annotation.
4. Document only observed results and remaining limitations.
