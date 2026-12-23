# Miu Fill and Annotation UI Implementation Plan

> **For Claude:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Fill Miu's body/device gaps without an outline or external decorations, compact the annotation toolbar, and make text editing freely draggable.

**Architecture:** Generate a derived transparent PNG from the existing cleaned Miu artwork, then update WPF resources and annotation controls. Annotation document/renderer contracts stay unchanged.

**Tech Stack:** C# / .NET 10 LTS / WPF / Windows Forms interop; portable SDK under `.tools/dotnet`.

---

### Task 1: Add failing UI smoke coverage

**Files:**
- Modify: `tests/MiaoCap.UiSmoke/Program.cs`

**Steps:**
1. Add checks for `MiuFilled.png`: resource exists, corner stays transparent, a known enclosed body gap at `(400,200)` becomes filled, and the central device remains colored.
2. Add checks for named annotation tool buttons, active-tool reporting, a text commit button, a drag header at least 32 DIPs high, an editor at least 320 DIPs wide, and inline font-size synchronization.
3. Run `.\.tools\dotnet\dotnet.exe run --project tests/MiaoCap.UiSmoke/MiaoCap.UiSmoke.csproj -c Release`.
4. Confirm the new checks fail because the filled asset and new controls do not exist yet.

### Task 2: Generate the filled Miu asset

**Files:**
- Create: `artifacts/miu-fill/MiuFill.csproj`
- Create: `artifacts/miu-fill/Program.cs`
- Create: `src/MiaoCap/Assets/Miao/MiuFilled.png`
- Modify: `src/MiaoCap/MiaoCap.csproj`
- Modify: `src/MiaoCap/Assets/Miao/MiuControl.xaml`

**Steps:**
1. Implement an offline generator that reads `MiuClean.png`, closes small internal gaps, keeps the main body/device silhouette, fills enclosed transparent regions from nearby colors, and discards disconnected exterior decorations.
2. Generate `MiuFilled.png` with no stroke and no added exterior shapes.
3. Package the new resource and point `MiuImage` at it.
4. Run the UI smoke project and confirm the asset checks pass.

### Task 3: Compact the annotation toolbar

**Files:**
- Modify: `src/MiaoCap/Views/AnnotationToolBar.xaml`
- Modify: `src/MiaoCap/Views/AnnotationToolBar.xaml.cs`
- Modify: `src/MiaoCap/App.xaml`

**Steps:**
1. Add reusable icon and active-tool styles.
2. Group color/font controls, tool buttons, history actions, and Done with clear spacing and separators.
3. Keep existing events and localization; update the active tool visual in `Tool_Click`.
4. Run the UI smoke project and confirm toolbar checks pass.

### Task 4: Improve text-editor dragging and layout

**Files:**
- Modify: `src/MiaoCap/Views/AnnotationCanvas.xaml`
- Modify: `src/MiaoCap/Views/AnnotationCanvas.xaml.cs`
- Modify: `src/MiaoCap/Views/ScreenshotAnnotationWindow.xaml`

**Steps:**
1. Enlarge the editor and drag header, add a visible grip and Done button, and bind the inline font size to the selected annotation size.
2. Start drags from the full header; support Alt+drag from the text box without interfering with normal editing.
3. Preserve canvas-coordinate clamping, Ctrl+Enter commit, Esc cancel, focus behavior, and text-origin alignment.
4. Remove the duplicate screenshot-footer Done action and add a concise keyboard hint.
5. Run the UI smoke project and confirm editor checks pass.

### Task 5: Verify on the real desktop

**Files:**
- Modify: `tests/verify-capture-workflow.ps1`
- Modify: `README.md`
- Modify: `docs/DESIGN_SYSTEM.md`
- Modify: `docs/PROGRESS.md`
- Modify: `docs/BUILD_IN_PUBLIC.md`

**Steps:**
1. Extend desktop automation to drag from the header and Alt+drag from the text area, then cancel and confirm normal text entry still works.
2. Run `.\.tools\dotnet\dotnet.exe build MiaoCap.sln -c Release`.
3. Run the core, UI, and encoding smoke projects.
4. Run the focused desktop workflow and inspect captured evidence.
5. Update required docs with only observed build/runtime results.
