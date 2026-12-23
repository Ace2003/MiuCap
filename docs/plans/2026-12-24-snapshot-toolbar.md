# Screenshot Snapshot and Toolbar Implementation Plan

> **For Claude:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Open captures directly in a borderless 75%-screen snapshot with a light toolbar, and move recording annotation to a matching top single-row bar.

**Architecture:** Reuse `ScreenshotAnnotationWindow` as the snapshot workspace, add a dedicated screenshot toolbar, restyle the shared recording toolbar, and add a line primitive to the existing annotation model/renderer.

**Tech Stack:** C# / .NET 10 LTS / WPF; portable SDK under `.tools/dotnet`.

---

### Task 1: Add failing coverage

**Files:**
- Modify: `tests/MiaoCap.Smoke/Program.cs`
- Modify: `tests/MiaoCap.UiSmoke/Program.cs`

**Steps:**
1. Add reflection-based smoke checks for `AnnotationTool.Line` and `LineShape`.
2. Add UI checks for the snapshot window style, screenshot toolbar buttons/events, and recording toolbar structure.
3. Run both smoke projects and confirm the new checks fail cleanly.

### Task 2: Add the line primitive

**Files:**
- Modify: `src/MiaoCap.Core/Annotation/AnnotationTool.cs`
- Modify: `src/MiaoCap.Core/Annotation/AnnotationShape.cs`
- Modify: `src/MiaoCap/Services/AnnotationRenderer.cs`
- Modify: `src/MiaoCap/Views/AnnotationSurface.cs`
- Modify: `src/MiaoCap/Utilities/Strings.cs`

**Steps:**
1. Add `Line` to the tool enum and `LineShape` to the model.
2. Render lines with rounded caps and update surface drawing/committing.
3. Add localized Line text.
4. Run core/UI smoke and confirm line checks pass.

### Task 3: Build the snapshot workspace and screenshot toolbar

**Files:**
- Create: `src/MiaoCap/Views/ScreenshotToolBar.xaml`
- Create: `src/MiaoCap/Views/ScreenshotToolBar.xaml.cs`
- Modify: `src/MiaoCap/Views/ScreenshotAnnotationWindow.xaml`
- Modify: `src/MiaoCap/Views/ScreenshotAnnotationWindow.xaml.cs`
- Modify: `src/MiaoCap/App.xaml`

**Steps:**
1. Add light blue-white toolbar brushes and button styles.
2. Build the seven-action screenshot toolbar.
3. Replace the annotation window chrome with a borderless snapshot sized to about 75% of the work area.
4. Implement Copy and Save As against the annotated render while keeping the snapshot open.
5. Run UI smoke and confirm snapshot checks pass.

### Task 4: Route capture directly to the snapshot

**Files:**
- Modify: `src/MiaoCap/App.xaml.cs`

**Steps:**
1. Replace preview-window creation with direct snapshot creation after capture.
2. Enter screenshot annotation state while the snapshot is open and return to Idle on close.
3. Make the annotate hotkey focus an already-open snapshot.
4. Build and run smoke checks.

### Task 5: Unify recording annotation toolbar

**Files:**
- Modify: `src/MiaoCap/Views/AnnotationToolBar.xaml`
- Modify: `src/MiaoCap/Views/AnnotationToolBar.xaml.cs`
- Modify: `src/MiaoCap/Views/AnnotationToolBarWindow.xaml`
- Modify: `src/MiaoCap/Views/AnnotationToolBarWindow.xaml.cs`

**Steps:**
1. Restyle the shared toolbar with the light snapshot palette and Line tool.
2. Remove the mascot card from the recording toolbar window.
3. Keep the bar above the recorded region and outside capture bounds.
4. Run UI smoke and confirm recording toolbar checks pass.

### Task 6: Verify and document

**Files:**
- Modify: `README.md`
- Modify: `docs/DESIGN_SYSTEM.md`
- Modify: `docs/PROGRESS.md`
- Modify: `docs/BUILD_IN_PUBLIC.md`
- Modify: `docs/evidence/README.md`

**Steps:**
1. Run `scripts/build.ps1`.
2. Render runtime evidence for the snapshot and recording toolbar.
3. Update required docs with observed results only.
