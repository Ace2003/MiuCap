# Miu Cap

**Capture your little wins.**

Miu Cap is a lightweight Windows desktop capture tool built around the supplied Miu character artwork. The current release includes real screenshots, region recording, contextual annotation, capture/recording watermarks, and Miu interaction effects.

## Current status

Working in `dist/MiaoCap`:

- Uses the supplied `Miu1.png` directly: transparent background, ice-blue bug body, black/dark device panel, original UI colors and details, embedded Capture / Record hit areas, and Settings on the ring charm
- Application and tray icon generated from the supplied `icon.png`
- Visible Miu artwork can be dragged directly
- Capture hover plays an icy swoop and flash inspired by `MiuAct1.gif`; record hover drifts cold fog and finishes with a delayed red pulse inspired by `MiuAct2.gif`
- Synthesized capture, record, stop, and error sound effects with a settings test button
- `Capture` and `Record` entries
- Global hotkeys and system-tray recovery
- Real rectangular screenshot capture with PNG save, clipboard copy, and top-right Miu watermark
- Capture opens a borderless snapshot directly at roughly 75% of the screen; drawing stays disabled until a tool is clicked, and the snapshot can be dragged while in browse mode
- Light blue-white toolbar below the snapshot: Move, Arrow, Pen, Rectangle, Text, Occlusion, Undo, Copy, and Save As
- Compact Paint-style text box with a thin red border, corner handles, free dragging, Enter-to-fix, empty-Enter/right-click cancel
- Borderless light-blue close X turns red only on hover
- Compact light blue-white annotation toolbars with icon+label buttons and active-tool state
- Centered Paint-style red text editor with free dragging and Enter-to-fix behavior
- Save As suggestions use an unused `-copy` filename
- Fast recording startup: encoder initialization runs asynchronously behind a 360 ms feedback animation, using the software H.264 path to avoid hardware probing delays
- Recording status dot with compact Annotate, Cancel, and Stop controls
- Live recording annotation uses a compact semi-transparent toolbar at the screen top center; it drags left/right along the top, hides immediately on focus loss, and reveals at its current top-edge position
- Recording controls are compact, draggable, and semi-transparent, showing only a red status dot plus Annotate, Cancel, and Stop
- Line, rectangle, text, pen, opaque occlusion, undo, clear, and done
- Control windows positioned outside the recorded region
- Compact frost/navy settings for save folder, hotkeys, animation, sound, startup, topmost, size, language, watermark, and application exit

Not yet complete: audio recording, social beautification, measured performance targets, and migration to Windows Graphics Capture.

## Install

Download the latest Windows installer from [GitHub Releases](https://github.com/Ace2003/MiuCap/releases).

**Supported platforms**

- Windows 10 or Windows 11
- 64-bit (x64)
- No separate .NET runtime, plugin, or service installation is required; the app is self-contained and works offline.

**Install steps**

1. Download `MiuCap-0.2.0-win-x64-setup.exe`.
2. Run the installer and choose the installation folder.
3. Optionally create a desktop shortcut.
4. Launch Miu Cap from the Start Menu, desktop shortcut, or the final installer page.

A portable ZIP is also available. Extract it anywhere and run `MiuCap.exe` directly.

## Build

```powershell
.\scripts\build.ps1
```

The script uses the portable .NET 10 SDK under `.tools/dotnet`, builds to an isolated output, runs the core, WPF UI, and encoding smoke checks, and copies release files to `dist/MiaoCap`.

To build the self-contained Windows installer and portable ZIP:

```powershell
.\scripts\package-release.ps1 -Version 0.2.0
```

This requires Inno Setup 6 and writes the release assets to `artifacts/installer`.

## Run

```powershell
.\scripts\run.ps1
```

Or double-click:

```text
dist\MiaoCap\Run-MiuCap.cmd
```

The executable is:

```text
dist\MiaoCap\MiuCap.exe
```

This development output is framework-dependent and uses the portable runtime in `.tools/dotnet`. The Windows installer and portable ZIP from `scripts/package-release.ps1` are self-contained and do not require .NET to be installed.

## Controls

- `Ctrl + Shift + 1` — Capture
- `Ctrl + Shift + 2` — Record / Stop recording
- `Ctrl + Shift + 3` — Annotate screenshot / Toggle live annotation
- `Ctrl + Shift + M` — Hide/show Miao
- `Esc` — Cancel selection, close preview, or finish annotation

Captures are saved to `Pictures\Miu Cap` by default. Screenshots are PNG; recordings are MP4.

## Verification

- Release build: 0 warnings, 0 errors.
- Core smoke checks: 39/39 passed.
- WPF UI smoke checks: 126/126 passed.
- Encoding orientation, async startup, and cancellation smoke checks: 4/4 passed.
- Real desktop screenshot, clipboard, PNG export, recording, and annotation verified.
- Miu toolbar uses embedded image hit areas, drags directly, and opens Settings from the ring charm.
- The cleaned Miu artwork has no dark backdrop on the real desktop.
- Capture and record hover effects were captured and visually verified.
- Settings sound test invoked without error; watermark toggle was verified with watermarked and non-watermarked captures.
- Screenshot snapshot and recording controls expose working annotation toolbars.
- Snapshot browse/annotation modes, tool-enabled drawing, centered dashed text entry, Enter-to-fix, undo, and the borderless hover-to-red close button were verified in a live WPF host.
- Recording toolbar top-centering, auto-retract/reveal, semi-transparent controls, and Cancel were verified in a live WPF host; cancelled recordings were verified to delete partial output.
- The shared screenshot/recording text editor was verified to drag fully to the canvas top-left and bottom-right while keeping committed text aligned.
- Runtime evidence for the filled Miu toolbar and compact annotation UI is under `docs/evidence`.
- Full desktop automation was not claimed for this iteration because Windows LockApp blocked synthetic mouse delivery to the region selector.
- Miu watermark has a transparent background and is visible in the auto-saved screenshot and decoded recording frame.
- Decoded recording frame keeps the correct orientation.
- Miu toolbar and settings visually verified; the settings Exit button shuts down the app cleanly.
- Evidence is under `docs/evidence`; detailed status is in `docs/PROGRESS.md`.

## Project layout

- `src/MiaoCap.Core` — state machine, settings, hotkeys, geometry, annotation document
- `src/MiaoCap` — WPF UI, Miu artwork and effects, Windows interop, capture, recording, annotation
- `src/MiaoCap/Assets/Miao` — Miu artwork, watermark, control, and icon resources
- `tests/MiaoCap.Smoke` — dependency-free core smoke checks
- `tests/MiaoCap.UiSmoke` — WPF control, annotation-button, watermark, and Save As checks
- `tests/MiaoCap.EncodingSmoke` — synthetic recording-orientation regression check
- `dist/MiaoCap` — current release files
- `docs` — progress, design system, public build log, evidence, plans

## Technical note

Phase 3 uses GDI `BitBlt` capture plus Media Foundation sink-writer encoding through Vortice.MediaFoundation. It does not claim to use Windows Graphics Capture. Recording control and annotation toolbars are placed outside the selected region so they do not appear in encoded frames.

## License

MIT. See `LICENSE`. Miu artwork and GIFs are user-supplied assets included with the owner's permission; confirm redistribution rights before publishing derivative works.
