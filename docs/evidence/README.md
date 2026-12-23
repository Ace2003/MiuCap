# Miao Cap — Verification Evidence

Date: 2026-12-22

## Build and tests

- `scripts\build.ps1`: 0 warnings, 0 errors.
- Smoke harness: 39/39 checks passed.
- WPF UI smoke harness: 126/126 checks passed.
- Encoding orientation, async startup, and cancellation smoke harness: 4/4 checks passed.
- Release files copied to `dist/MiaoCap`; the current iteration was verified with build/smoke checks and live WPF runtime evidence.

## Desktop acceptance

- Transparent floating toolbar visible on the real desktop.
- Region screenshot saved PNG and copied an image to the clipboard.
- Screenshot annotation opened from the preview Miu/Annotate button/hotkey and exported a merged PNG.
- Region recording produced real H.264 MP4 files.
- Live annotation drew on a separate overlay while recording continued.
- Recording controls and annotation toolbar were positioned outside the recorded region.
- A decoded MP4 frame showed the red annotation line and no toolbar.
- The packaged Miu toolbar and settings window were visually verified.
- The settings Exit button was invoked through UI Automation and the application exited cleanly.
- Screenshot preview and recording controls exposed enabled Annotate buttons; the recording button opened live annotation.
- Miu embedded capture/record hit areas, direct dragging, and ring-charm Settings entry were verified.
- Right-click opened the ContextMenu without an error dialog.
- A physical click on the red record button opened region selection.
- Annotation color/font controls and the draggable text editor were verified; committed text kept its visible origin.
- Process name `MiuCap` and visible tray icon state were verified.
- Cleaned Miu artwork was verified against the real desktop with no dark backdrop.
- Capture and record hover effects were captured and visually verified.
- Settings sound test invoked without error.
- Watermark-enabled and watermark-disabled screenshot/recording outputs were both verified.
- The Miu watermark has a transparent background and is visible in the auto-saved screenshot and decoded recording frame.
- The decoded recording frame kept the correct orientation.
- Miu1 artwork was rendered directly with its transparent exterior, ice-blue body, black/dark device panel, and original red/light-blue UI details.
- Snapshot browse/annotation modes, tool-enabled drawing, centered dashed text entry, Enter-to-fix, undo, and the borderless hover-to-red close button were verified in a live WPF host.
- The recording annotation toolbar was verified to be compact and semi-transparent, start top-center, drag horizontally without changing its top position, and hide immediately on deactivation.
- Transparent dashed text entry, top-center toolbar retract/reveal, semi-transparent Recording controls, and Cancel were verified in a live WPF host; cancelled recordings were verified to delete partial output.
- The shared screenshot/recording text editor was verified to drag fully to the canvas top-left and bottom-right while keeping committed text aligned.
- Full desktop automation was attempted but Windows LockApp held the foreground process and blocked synthetic mouse delivery to the region selector; no end-to-end desktop pass is claimed for this iteration.

## Key images

- `phase1-toolbar-final.png` — floating toolbar.
- `phase4-screenshot-annotation-drawn-2.png` — screenshot annotation canvas.
- `miao-cap-20261221-202844-811-annotated.png` — exported annotated PNG under `artifacts/captures`.
- `phase4-recording-control-outside.png` — recording control outside the selected region.
- `phase4-live-annotation-outside.png` — live annotation with toolbar outside the region.
- `phase4-video-final-frame.png` — decoded MP4 frame with annotation and no toolbar.
- `2026-12-21-miu-toolbar.png` — first Miu-themed toolbar.
- `2026-12-21-miu-settings.png` — first Miu-themed settings window.
- `2026-12-21-miu-ui-verification.txt` — first Miu UI Automation results.
- `2026-12-22-miu-toolbar.png` — final irregular cleaned Miu artwork toolbar.
- `2026-12-22-miu-toolbar-screen.png` — cleaned Miu toolbar composited on the real desktop.
- `2026-12-22-miu-device-fill.png` — Miu device frame with restored gray-blue fill on white.
- `2026-12-22-miu-capture-hover.png` — capture hover frost effect.
- `2026-12-22-miu-record-hover.png` — record hover red highlight and fog effect.
- `2026-12-22-miu-settings.png` — final settings window with Exit button.
- `2026-12-22-miu-ui-verification.txt` — final toolbar/settings/exit results.
- `2026-12-22-screenshot-preview.png` — screenshot preview with visible Annotate button.
- `2026-12-22-annotation-toolbar.png` — annotation color and font-size controls.
- `2026-12-22-annotation-text-editor.png` — draggable annotation text editor.
- `2026-12-22-miu1-toolbar.png` — supplied Miu1 artwork used directly in the floating toolbar.
- `2026-12-24-installer-runtime.png` — installed self-contained app running without DOTNET_ROOT.
- `2026-12-24-language-installer-verification.txt` — localization and standalone installer verification summary.
- `2026-12-24-recording-startup-verification.txt` — asynchronous recording startup and 37 ms smoke-probe result.
- `2026-12-24-move-icon-verification.txt` — Move mode, translucent toolbar, and icon verification summary.
- `2026-12-24-arrow-hover-verification.txt` — Arrow toolbar and GIF-inspired hover verification summary.
- `2026-12-24-recording-toolbar-verification.txt` — compact translucent top-edge recording toolbar verification summary.
- `2026-12-24-text-cancel-compact-controls-verification.txt` — text cancel shortcuts and compact Recording control verification summary.
- `2026-12-24-paint-text-verification.txt` — Paint-style red text editor verification summary.
- `2026-12-24-text-drag-verification.txt` — normal press-and-drag text editor verification summary.
- `2026-12-24-recording-interaction-verification.txt` — transparent text, auto-hide toolbar, and recording cancel verification summary.
- `2026-12-24-annotation-interaction-verification.txt` — browse mode, dashed text, undo, and close-button verification summary.
- `2026-12-24-snapshot-toolbar-verification.txt` — direct snapshot and unified toolbar verification summary.
- `2026-12-24-screenshot-snapshot.png` — borderless snapshot with translucent toolbar, default Move mode, and Paint-style red text box.
- `2026-12-24-recording-control-transparent.png` — compact semi-transparent Recording controls with red dot, Annotate, Cancel, and Stop.
- `2026-12-24-recording-toolbar.png` — matching single-row recording annotation toolbar.
- `2026-12-24-miu-capture-hover.png` — GIF-inspired icy capture hover swoop and flash.
- `2026-12-24-miu-record-hover.png` — GIF-inspired recording hover fog and delayed red pulse.
- `2026-12-23-preview-annotation-verification.txt` — maximize, scaling, and top-left text-editor verification summary.
- `2026-12-23-screenshot-preview-maximized.png` — maximized screenshot preview with high-quality scaling.
- `2026-12-22-annotation-ui-runtime.png` — compact annotation toolbar with the text editor at the canvas top-left.
- `2026-12-22-fill-annotation-verification.txt` — current build, smoke, and live WPF verification summary.
- `2026-12-22-screenshot-watermark.png` — auto-saved screenshot with transparent Miu watermark.
- `2026-12-22-screenshot-watermark-no-watermark.png` — screenshot with watermark disabled.
- `2026-12-22-recording-control.png` — recording controls with visible Annotate button.
- `2026-12-22-recording-frame.png` — decoded recording frame with correct orientation and Miu watermark.
- `2026-12-22-recording-frame-no-watermark.png` — decoded recording frame with watermark disabled.
- `2026-12-22-capture-workflow-verification.txt` — latest full desktop automation attempt; blocked by LockApp in this iteration.
- `2026-12-22-interaction-fixes-verification.txt` — process name, right-click, record click, drag, text origin, and tray results.
- `2026-12-22-orientation-source.png` / `2026-12-22-orientation-decoded.png` — synthetic top/bottom encoding probe.

The MP4 frame was decoded with a development-only Media Foundation probe. Semi-transparent layered-window screenshots may not represent alpha perfectly, so the decoded video frame is the authoritative evidence for control-window exclusion.
