# Miao Cap — Build in Public

Only post updates that match verified repository and runtime results.

## 2026-12-21 — Recording and annotation

> Miao Cap now records a selected Windows region to H.264 MP4 and keeps recording while you annotate live. Arrows, rectangles, text, pen, and opaque blocking are composited into the video; the Miao controls stay outside the shot. Screenshot annotation exports the same tools into a merged PNG.

Verified basis:

- Real 30 FPS region recording produced MP4 files.
- Recording timer and Stop flow worked on the real desktop.
- Screenshot annotation exported a PNG with a visible arrow.
- Live annotation remained active while recording continued.
- A decoded MP4 frame showed the annotation line and no annotation toolbar.
- Release build completed with 0 warnings and 0 errors; 35 smoke checks passed.

Do not add performance numbers, user counts, or feature claims until they are measured or demonstrated.

## 2026-12-21 — Miu interface and settings exit

> Miao Cap's floating toolbar and supporting windows now use a frost/navy Miu interface with an original vector companion, a visible Settings entry, and a localized Exit button in settings.

Verified basis:

- Release build completed with 0 warnings and 0 errors.
- Core smoke checks passed 36/36.
- WPF UI smoke checks passed 6/6.
- The packaged release was launched on the real desktop.
- The Miu toolbar and settings window were visually verified from captured window images.
- The settings Exit button was invoked through UI Automation and the application process exited cleanly.
- The initial vector iteration did not bundle the supplied reference images; the later user-requested artwork update is documented below.

## 2026-12-22 — Miu artwork, visible annotation, watermark, and orientation fix

> Miao Cap now uses the supplied Miu artwork as an irregular transparent component, exposes Annotate directly in screenshot preview and recording controls, applies the Miu watermark to captures and recordings, and records video in the correct orientation.

Verified basis:

- Release build completed with 0 warnings and 0 errors.
- Core smoke checks passed 36/36.
- WPF UI smoke checks passed 48/48.
- Encoding orientation smoke checks passed 2/2.
- A real screenshot workflow opened the preview, exposed Annotate, opened annotation, and saved a watermarked PNG.
- A real recording workflow exposed Annotate, opened live annotation, stopped cleanly, and produced an MP4.
- The decoded recording frame showed the correct orientation and the Miu watermark.
- Save As now suggests an unused `-copy` filename.

## 2026-12-22 — Embedded actions and annotation refinements

> The Miu artwork is now the entire floating component: its upper-left and lower-right buttons trigger capture and recording, the ring charm opens Settings, and the visible character can be dragged. Annotation gained color and font-size controls plus a draggable text editor, and the watermark background is transparent.

Verified basis:

- Release build completed with 0 warnings and 0 errors.
- Core smoke checks passed 36/36.
- WPF UI smoke checks passed 48/48.
- Encoding orientation smoke checks passed 2/2.
- The Miu component dragged on the real desktop and its ring-charm Settings entry opened Settings.
- Annotation color/font controls were visible, and the text editor dragged successfully.
- The transparent watermark was verified in the asset and in captured output.

## 2026-12-22 — Miu Cap process, tray icon, and interaction fixes

> The process is now `MiuCap`, the desktop Miu component is larger, the system tray uses the embedded Miu icon, right-click no longer shows a binding error, the record button responds reliably, and annotation text dragging/commit alignment is corrected.

Verified basis:

- Release build completed with 0 warnings and 0 errors.
- Core smoke checks passed 36/36.
- WPF UI smoke checks passed 48/48.
- Encoding orientation smoke checks passed 2/2.
- Right-click opened the ContextMenu without an error dialog.
- A physical click on the red record button opened region selection.
- The text editor followed pointer movement and retained its position after commit.
- The tray service reported a visible icon using the embedded Miu application icon.

## 2026-12-22 — Clean artwork, sound, watermark toggle, and hover effects

> Miu now appears without the dark backdrop, capture and record buttons have frost/red-fog hover feedback, sound effects are wired to real actions and a test button, and Settings can disable the Miu watermark for both screenshots and recordings.

Verified basis:

- Release build completed with 0 warnings and 0 errors.
- Core smoke checks passed 36/36.
- WPF UI smoke checks passed 48/48.
- Encoding orientation smoke checks passed 2/2.
- The cleaned Miu component was captured against the real desktop with no dark panel.
- Miu's central device frame retains its original gray-blue fill.
- Capture and record hover effects were captured and visually inspected.
- The Settings sound test invoked without error.
- Watermark-enabled and watermark-disabled screenshot/recording outputs were both verified.

## 2026-12-22 — Filled Miu artwork and compact annotation UI

> Miu now uses the supplied `Miu1.png` directly, preserving its transparent exterior, ice-blue bug body, black/dark device panel, and original UI color details without a derived fill layer. Annotation uses a compact icon toolbar with active-tool state, and the enlarged text editor supports header dragging, Alt+drag, an explicit Done button, and synchronized font size.

Verified basis:

- Release build completed with 0 warnings and 0 errors.
- Core smoke checks passed 36/36.
- WPF UI smoke checks passed 64/64.
- Encoding orientation smoke checks passed 2/2.
- A live WPF host verified pointer dragging, Alt-drag focus return, and committed text origin.
- Runtime evidence was rendered for the filled Miu toolbar and compact annotation window.
- Full desktop automation was not claimed for this iteration because Windows LockApp blocked synthetic mouse delivery to the region selector.

## 2026-12-23 — Maximizable preview and top-left text editing

> The screenshot preview can now resize and maximize, uses high-quality image scaling, and the shared screenshot/recording text editor can move fully to the canvas top-left without disappearing under the edge.

Verified basis:

- Release build completed with 0 warnings and 0 errors.
- Core smoke checks passed 36/36.
- WPF UI smoke checks passed 71/71.
- Encoding orientation smoke checks passed 2/2.
- A live WPF host verified preview maximize/restore, high-quality scaling configuration, full top-left text dragging, and committed text alignment.
- Runtime evidence was rendered for the maximized preview and top-left text editor.

## 2026-12-24 — Direct snapshot and unified annotation toolbars

> Screenshot capture now opens a borderless snapshot directly at about three quarters of the screen, with a light blue-white toolbar for Line, Pen, Rectangle, Text, Occlusion, Copy, and Save As. Recording annotation uses the same visual language as a single row above the recorded region.

Verified basis:

- Release build completed with 0 warnings and 0 errors.
- Core smoke checks passed 39/39.
- WPF UI smoke checks passed 80/80.
- Encoding orientation smoke checks passed 2/2.
- A live WPF host rendered the borderless snapshot with its seven-action toolbar and the matching recording toolbar.
- The new line tool/model checks passed.

## 2026-12-24 — Browse mode, dashed text entry, and undo

> Screenshot and recording annotation now stay in browse mode until a tool is selected. The snapshot close X is borderless light blue and turns red on hover, text opens as a centered dashed box and is fixed with Enter, and the screenshot toolbar includes Undo.

Verified basis:

- Release build completed with 0 warnings and 0 errors.
- Core smoke checks passed 39/39.
- WPF UI smoke checks passed 85/85.
- Encoding orientation smoke checks passed 2/2.
- A live WPF host verified disabled-by-default drawing, tool activation, centered dashed text entry, Enter-to-fix, undo, and close-button styling.

## 2026-12-24 — Transparent text, auto-hide toolbar, and recording cancel

> Annotation text now uses a transparent dashed box. The recording toolbar sits at the screen top center, retracts after inactivity, and reveals at the top-center edge. Recording controls are semi-transparent and include Cancel, which discards the partial video.

Verified basis:

- Release build completed with 0 warnings and 0 errors.
- Core smoke checks passed 39/39.
- WPF UI smoke checks passed 99/99.
- Encoding orientation and cancellation smoke checks passed 3/3.
- A live WPF host verified toolbar top-centering, retract/reveal, transparent text, semi-transparent controls, and Cancel.
- The encoding smoke check verified cancelled recordings delete their partial MP4.

## 2026-12-24 — Paint-style red text editor

> The old text editor and drag code were removed. Annotation now defaults to red, and text uses a compact Paint-style box with a thin red border, corner handles, stable canvas-coordinate dragging, and Enter-to-fix.

Verified basis:

- Release build completed with 0 warnings and 0 errors.
- Core smoke checks passed 39/39.
- WPF UI smoke checks passed 97/97.
- Encoding orientation and cancellation smoke checks passed 3/3.
- A live WPF host verified red defaults, compact sizing, grab-point dragging, bounds clamping, and red text commit.

## 2026-12-24 — Text cancel shortcuts and compact Recording controls

> Empty Enter or right-click now cancels the Paint-style text editor. The Recording control bar is smaller and semi-transparent, with only a red status dot and Annotate, Cancel, and Stop actions.

Verified basis:

- Release build completed with 0 warnings and 0 errors.
- Core smoke checks passed 39/39.
- WPF UI smoke checks passed 102/102.
- Encoding orientation and cancellation smoke checks passed 3/3.
- A live WPF host verified both text cancel paths and the compact Recording control layout.

## 2026-12-24 — Compact draggable recording toolbar

> The recording annotation toolbar is smaller and semi-transparent, starts at the top center, drags only left/right along the top edge, and hides immediately when it loses focus.

Verified basis:

- Release build completed with 0 warnings and 0 errors.
- Core smoke checks passed 39/39.
- WPF UI smoke checks passed 107/107.
- Encoding orientation and cancellation smoke checks passed 3/3.
- A live WPF host verified top-centering, semi-transparent styling, compact sizing, horizontal dragging, and deactivation hiding.

## 2026-12-24 — Arrow annotation and GIF-inspired hover motion

> The annotation toolbar now uses Arrow instead of Line. Capture hover follows the icy swoop-and-flash rhythm of `MiuAct1.gif`, while record hover uses sequential leftward fog and a delayed red pulse from `MiuAct2.gif`.

Verified basis:

- Release build completed with 0 warnings and 0 errors.
- Core smoke checks passed 39/39.
- WPF UI smoke checks passed 116/116.
- Encoding orientation and cancellation smoke checks passed 3/3.
- Runtime evidence was rendered for both hover states.

## 2026-12-24 — Snapshot Move mode and open-source preparation

> The screenshot toolbar now starts in Move mode, uses a semi-transparent light-blue surface, and can return to window dragging after annotation. The application icon is generated from `icon.png`, and the project is prepared for an MIT-licensed public repository.

Verified basis:

- Release build completed with 0 warnings and 0 errors.
- Core smoke checks passed 39/39.
- WPF UI smoke checks passed 119/119.
- Encoding orientation and cancellation smoke checks passed 3/3.
- A live WPF host verified Move-mode restoration and translucent toolbar styling.

## 2026-12-24 — Faster recording startup

> Recording now overlaps a shorter 360 ms feedback animation with asynchronous software-encoder initialization, removing the previous sequential delay. The smoke probe reached capture state in 37 ms on a 64×64 region.

Verified basis:

- Release build completed with 0 warnings and 0 errors.
- Core smoke checks passed 39/39.
- WPF UI smoke checks passed 120/120.
- Encoding orientation, async startup, and cancellation smoke checks passed 4/4.
- The async startup probe reported 37 ms to capture state on a 64×64 region.

## 2026-12-24 — Localization and self-contained Windows installer

> Settings now provide complete Simplified Chinese and English localization. The Windows x64 release is self-contained, so users do not need to install .NET, plugins, or services separately.

Verified basis:

- Release build completed with 0 warnings and 0 errors.
- Core smoke checks passed 39/39.
- WPF UI smoke checks passed 126/126.
- Encoding orientation, async startup, and cancellation smoke checks passed 4/4.
- The final Inno Setup package installed silently with exit code 0.
- The installed self-contained app launched with `DOTNET_ROOT` removed.
- Release assets include a Windows installer and portable ZIP for Windows 10/11 x64.

## 2026-12-24 — Bilingual README and support section

> The repository README now has English and Simplified Chinese versions with switch links, and both end with a WeChat Pay and WeChat chat support section for Miu Cap.

Verified basis:

- Both README language links resolve to existing files.
- The supplied `money.png` and `wechat.png` are present and referenced by both READMEs.
