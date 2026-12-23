# Miao Cap Phase 1 Implementation Plan

> **For Claude:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Deliver a buildable WPF prototype with the Miao floating toolbar, real region screenshot, copy, save, preview, paw-wave animation, tray, and global hotkeys; Record is visibly marked as not yet implemented.

**Architecture:** `MiaoCap.Core` contains testable state/settings/geometry code. `MiaoCap` is the WPF host and Windows interop layer. `MiaoCap.Smoke` is a console verification harness with no third-party test packages.

**Tech Stack:** C# 14, .NET 10 LTS, WPF, Windows 10/11 x64, System.Text.Json, GDI screen capture for Phase 1, portable SDK under `.tools/dotnet`.

---

### Task 1: Solution and core model

**Files:**
- Create: `MiaoCap.sln`
- Create: `src/MiaoCap.Core/MiaoCap.Core.csproj`
- Create: `src/MiaoCap.Core/AppState.cs`
- Create: `src/MiaoCap.Core/AppStateMachine.cs`
- Create: `src/MiaoCap.Core/CaptureRegion.cs`
- Create: `src/MiaoCap.Core/HotkeyDefinition.cs`
- Create: `src/MiaoCap.Core/AppSettings.cs`
- Create: `src/MiaoCap.Core/SettingsStore.cs`
- Create: `tests/MiaoCap.Smoke/MiaoCap.Smoke.csproj`
- Create: `tests/MiaoCap.Smoke/Program.cs`

**Steps:**
1. Create the solution and projects with the portable SDK.
2. Write smoke assertions for legal/illegal state transitions, cancellation, rectangle normalization, hotkey formatting, and settings JSON round-trip.
3. Run the smoke harness and confirm all assertions pass.

### Task 2: Original Miao vector resource and floating window

**Files:**
- Create: `src/MiaoCap/MiaoCap.csproj`
- Create: `src/MiaoCap/App.xaml`
- Create: `src/MiaoCap/App.xaml.cs`
- Create: `src/MiaoCap/Assets/Miao/MiaoControl.xaml`
- Create: `src/MiaoCap/Assets/Miao/MiaoControl.xaml.cs`
- Create: `src/MiaoCap/Views/MainWindow.xaml`
- Create: `src/MiaoCap/Views/MainWindow.xaml.cs`
- Create: `src/MiaoCap/ViewModels/MainViewModel.cs`

**Steps:**
1. Define the sky-blue/ink design tokens and original Miao paths.
2. Build a transparent, borderless, topmost, no-activate floating window.
3. Add drag, position persistence, Capture/Record buttons, and a visible `Soon` state on Record.
4. Add breathing, blink, and paw-wave storyboards that do not block capture/copy/save.

### Task 3: Hotkeys and tray

**Files:**
- Create: `src/MiaoCap/Services/GlobalHotkeyService.cs`
- Create: `src/MiaoCap/Services/TrayService.cs`
- Create: `src/MiaoCap/Utilities/NativeMethods.cs`
- Create: `src/MiaoCap/Utilities/RelayCommand.cs`

**Steps:**
1. Register Ctrl+Shift+1/2/3/M with conflict reporting.
2. Add a tray icon with Show Miao, Capture, and Exit actions.
3. Route hotkeys through the same commands as the UI.

### Task 4: Region selection and capture

**Files:**
- Create: `src/MiaoCap/Views/RegionSelectionWindow.xaml`
- Create: `src/MiaoCap/Views/RegionSelectionWindow.xaml.cs`
- Create: `src/MiaoCap/Services/ScreenCaptureService.cs`
- Create: `src/MiaoCap/Services/RegionSelectionService.cs`

**Steps:**
1. Open one borderless transparent selector per monitor and hide the floating toolbar.
2. Track physical-pixel mouse bounds with `GetCursorPos`, normalize the rectangle, and support Esc cancellation.
3. Capture the selected physical rectangle to a `BitmapSource`, auto-save PNG, and copy to clipboard.
4. Verify selection, save, and copy manually on the real desktop.

### Task 5: Preview and settings

**Files:**
- Create: `src/MiaoCap/Views/ScreenshotPreviewWindow.xaml`
- Create: `src/MiaoCap/Views/ScreenshotPreviewWindow.xaml.cs`
- Create: `src/MiaoCap/ViewModels/ScreenshotPreviewViewModel.cs`
- Create: `src/MiaoCap/Views/SettingsWindow.xaml`
- Create: `src/MiaoCap/Views/SettingsWindow.xaml.cs`

**Steps:**
1. Show the captured image with Copy, Save As, and Close.
2. Add a Miao paw-wave moment after capture without delaying preview availability.
3. Add a compact settings window for save path, animation, sound, always-on-top, size, language, and exit.
4. Persist settings with safe JSON fallback.

### Task 6: Documentation and verification

**Files:**
- Modify: `README.md`
- Modify: `docs/PROGRESS.md`
- Modify: `docs/DESIGN_SYSTEM.md`
- Modify: `docs/BUILD_IN_PUBLIC.md`
- Create: `scripts/build.ps1`
- Create: `scripts/run.ps1`

**Steps:**
1. Build Release and run the smoke harness.
2. Launch the WPF app and perform the acceptance checklist.
3. Record only observed results, limitations, and measured binaries.
4. Add an English X post based strictly on verified work.
