# Miao Cap — Progress

## 2026-12-21

### Phase 0 — Environment and feasibility

- Working directory inspected: only the supplied `mioamiao.jpg` reference was present.
- Windows 10 Home China x64 confirmed.
- No system .NET SDK or MSBuild was available on PATH.
- Portable .NET SDK `10.0.405` downloaded from the official endpoint, SHA-512 verified, and extracted under `.tools/dotnet`.
- WPF runtime `Microsoft.WindowsDesktop.App 10.0.16` is present in the portable SDK.
- Transparent, borderless, no-activate floating window verified on the real desktop.
- Per-monitor DPI-aware region selector verified at a 1920×1080 physical desktop.
- Screen capture uses GDI `BitBlt` with `CAPTUREBLT` so layered transparent windows are included in screenshots.

### Phase 1 — Screenshot slice

Implemented and verified:

- Original sky-blue vector Miao placeholder with breathing, blink, bounce, and paw-wave animation.
- Transparent floating toolbar with `Capture` and `Record`.
- Drag positioning, saved window position, always-on-top, animation toggle, and tray recovery.
- Global hotkeys with conflict detection.
- Real rectangular region selection with Esc cancellation.
- Real PNG capture and save.
- Clipboard image copy verified through `System.Windows.Forms.Clipboard.GetImage()` after capture.
- Screenshot preview with Copy, Save As, and Close.
- Compact settings window.

### Phase 3 — Region recording

Implemented and verified:

- Real rectangular region recording at 30 FPS.
- H.264 MP4 encoding through Media Foundation sink writer.
- Hardware-transform preference with software fallback path.
- Recording start bite animation, red indicator, elapsed timer, and Stop control.
- Automatic MP4 save and clean resource release.
- Recording controls positioned outside the selected region.

### Phase 4 — Contextual annotation

Implemented and verified:

- Screenshot annotation from preview Miao or global hotkey.
- Arrow, rectangle, text, pen, opaque occlusion, undo, clear, and done.
- Annotated PNG export with drawings merged into pixels.
- Live recording annotation while recording continues.
- Annotation overlay and toolbar separated from the recorded region.
- Decoded MP4 frame confirms the annotation line is present and the toolbar is absent.

### Miu UI refresh

Implemented and verified:

- Replaced the sky-blue placeholder UI with a frost/navy theme derived from the two supplied Miu references.
- Added an original vector Miu mascot with breathing, blink, bounce, charm-wave, bite, and typing motion.
- Added a visible Settings entry to the floating toolbar.
- Refreshed settings, preview, annotation, and recording controls with shared frost tokens.
- Added a localized Exit button to the settings footer and routed it through the existing application shutdown path.
- Added repeated-exit protection so duplicate exit requests are ignored.
- Generated an original Miu application/tray icon; the supplied reference images are not bundled.
- Added WPF UI smoke coverage for the mascot, Settings entry, Capture/Record actions, and settings Exit request.

## 2026-12-22

### Miu artwork, annotation visibility, watermark, and recording orientation

Implemented and verified:

- Replaced the vector mascot with the supplied `Miu.png` as a transparent irregular component.
- Added MiuSet-style breathing, eyelid blink, frost burst, recording fog, and red glow.
- Added visible contextual Annotate buttons to screenshot preview and recording controls.
- Extracted the Miu watermark from `MiuSet.png` and applied it to screenshot saves, clipboard images, previews, and encoded recording frames.
- Fixed recording orientation by reversing bitmap rows at the Media Foundation RGB32 boundary.
- Added a synthetic encoding regression test that verifies top and bottom rows remain oriented correctly.
- Changed Save As to suggest an unused `-copy` filename instead of the auto-saved file.
- Added WPF UI checks for the Miu asset, watermark resource/service, annotation buttons, and Save As suggestions.

### Embedded Miu actions, dragging, annotation controls, and transparent watermark

Implemented and verified:

- Removed the extra Capture / Record dock; the upper-left and lower-right artwork buttons are now transparent hit areas.
- Added a Settings hit area on Miu's ring charm.
- Fixed dragging on the visible Miu component while preserving action hit areas.
- Added annotation color selection, font size selection, and a draggable multiline text editor with a 24-pixel default.
- Removed the Miu watermark's dark background so only the transparent mark remains.
- Added UI and runtime checks for embedded actions, dragging, color/font controls, text-editor dragging, and watermark alpha.

### Miu Cap rename, larger component, tray icon, and interaction fixes

Implemented and verified:

- Renamed the process/assembly to `MiuCap` and user-visible window/tray titles to `Miu Cap`.
- Enlarged the Miu artwork to 200 DIPs and allowed the image to scale up inside its transparent component.
- Fixed the right-click binding error by making ContextMenu checkbox bindings one-way and guarding repeated menu opens.
- Enlarged the record hit area and disabled hit testing on decorative effects so the red record button responds reliably.
- Reworked text-editor dragging to use pointer positions in canvas coordinates, eliminating scale drift.
- Aligned the committed text origin with the visible text area so confirmation no longer shifts the text.
- Switched the tray icon to the embedded Miu application icon and added a startup tray notification.

### Clean Miu artwork, sound feedback, watermark toggle, and hover effects

Implemented and verified:

- Removed the dark backdrop from the Miu artwork while preserving the character, frame, and buttons.
- Restored the original gray-blue fill inside Miu's central device frame.
- Added synthesized capture, record, stop, and error sounds tied to the Sound setting.
- Added a Settings sound test button.
- Added a persistent Watermark setting that controls screenshot and recording output.
- Added capture hover frost and record hover red highlight/fog effects based on the MiuSet reference.
- Added UI coverage for the cleaned asset, hover methods, sound service, watermark setting, and settings controls.

### Filled Miu artwork and compact annotation UI

Implemented and verified:

- Switched the floating toolbar to the supplied `Miu1.png` directly, preserving its transparent exterior, ice-blue body, black/dark device panel, and original UI color details without a derived fill layer.
- Added `MiuFilled.png`, derived offline from `MiuClean.png`, with internal body/device gaps filled and disconnected exterior ornaments removed.
- Kept Miu's face, embedded Capture / Record buttons, ring charm, transparent window exterior, and existing hit areas.
- Composited the central device panel from the original `Miu.png`, preserving its black/dark frame, button colors, icons, and small UI details instead of covering them with body fill.
- Preserved Miu's original dark detail colors from `Miu.png`, including the eye socket, wrapped device, and accessory lines, while removing only the outer black background/outline.
- Replaced the wide annotation toolbar with compact icon+label groups, active-tool state, and one primary Done action.
- Enlarged the text editor to 360×140 DIPs with a 38-DIP drag header, visible grip, explicit Done button, and synchronized font size.
- Added Alt+drag from the text area while preserving normal editing, Ctrl+Enter, Esc cancel, focus return, and committed text origin.
- Removed the duplicate screenshot-footer Done action and retained Cancel plus a keyboard hint.
- Added live WPF host checks for the shared pointer-drag path and rendered runtime evidence for both the filled toolbar and annotation window.

### Screenshot preview maximize and text-editor bounds

Implemented and verified:

- Made the screenshot preview resizable and maximizable, with a header maximize/restore button and double-click support.
- Removed the fixed preview size caps and enabled high-quality bitmap scaling for clearer downscaled screenshots.
- Changed text-editor clamping to use the full editor bounds instead of the text origin, allowing the shared screenshot/recording editor to move fully to the top-left and bottom-right.
- Kept drag offsets relative to the editor top-left so header and Alt+drag movement remain stable.
- Added live WPF checks and runtime evidence for maximized preview and top-left text placement.

### Direct snapshot workspace and unified light toolbars

Implemented and verified:

- Changed capture to open a borderless snapshot directly instead of the separate preview window.
- Sized the snapshot to roughly 75% of the work area while preserving the captured aspect ratio.
- Added a light blue-white screenshot toolbar with Line, Pen, Rectangle, Text, Occlusion, Copy, and Save As.
- Added Copy and Save As rendering of the current annotations without closing the snapshot.
- Added a straight-line annotation primitive and localized label.
- Restyled recording annotation as the same light single-row toolbar above the recorded region, without the mascot card.
- Added runtime evidence for the snapshot workspace and recording toolbar.

### Snapshot browse mode, dashed text entry, and undo

Implemented and verified:

- Disabled snapshot drawing by default; clicking a tool enables annotation, while browse mode supports dragging the borderless window.
- Changed the snapshot close X to a borderless light-blue affordance that turns red only on hover.
- Replaced the text editor header/button decorations with a centered dashed box that can be dragged freely and fixed with Enter.
- Added Undo to the screenshot toolbar and wired it to the annotation document.
- Applied the same disabled-until-selected drawing model and dashed Enter-to-fix text entry to recording annotation.

### Transparent text, top-center auto-hide toolbar, and recording cancel

Implemented and verified:

- Made the dashed text editor fill fully transparent for screenshot and recording annotation.
- Moved the recording annotation toolbar to the screen top center and excluded it from capture.
- Added 2.5-second inactivity retract plus top-center leave-and-return reveal.
- Made the Recording control surface semi-transparent and removed its heavy shadow.
- Added Cancel to stop recording, abort the sink writer, and delete partial output.
- Added an encoding smoke check proving cancelled recordings remove their partial MP4.
- Fixed normal press-and-drag inside the text box: movement beyond a small threshold now drags the editor, while a click still places the caret.
- Reduced the text editor to 240×80 DIPs with a thinner dashed border and changed dragging to capture the text box itself, preserving the grab-point offset until mouse release.

### Paint-style red text editor

Implemented and verified:

- Removed the legacy inline text editor and its drag implementation.
- Added a separate Paint-style text control with a transparent background, thin red border, corner handles, compact starting size, and automatic growth.
- Changed all annotation defaults, including text and drawing colors, to red.
- Positioned the editor with canvas coordinates and stable pointer capture so the grabbed point keeps a fixed offset until mouse release.
- Kept Enter-to-commit and added bounds clamping when the box grows or moves.

### Text cancel shortcuts and compact Recording controls

Implemented and verified:

- Empty Enter now cancels and removes the text editor.
- Right-click inside the annotation canvas cancels the active text editor.
- Removed the Recording timer and mascot; the control bar now contains only a red status dot plus Annotate, Cancel, and Stop.
- Reduced the Recording control window to a compact semi-transparent pill.
- Added Recording window dragging from the control surface while keeping button clicks independent.

### Compact draggable recording annotation toolbar

Implemented and verified:

- Reduced the recording annotation toolbar size and changed its surface to semi-transparent light blue-white.
- Kept the initial position at the screen top center.
- Added horizontal-only dragging along the top edge and remembered the new position for reveal.
- Made the toolbar hide immediately on deactivation while retaining the inactivity timer and edge reveal.

### Arrow annotation and GIF-inspired hover motion

Implemented and verified:

- Replaced the straight-line toolbar action with Arrow in screenshot and recording annotation.
- Added two icy swoosh layers and a broader flash for capture hover based on `MiuAct1.gif`.
- Added a third fog layer, leftward fog drift, and a delayed red pulse for record hover based on `MiuAct2.gif`.
- Rendered runtime evidence for both hover states.

### Snapshot Move mode and new application icon

Implemented and verified:

- Added Move as the default screenshot toolbar mode; selecting it disables annotation and restores snapshot dragging.
- Changed the screenshot toolbar surface to semi-transparent light blue.
- Generated a multi-size `icon.ico` from the supplied `icon.png` and switched the executable/tray icon source.
- Added the MIT license for the open-source repository.

### Fast recording startup

Implemented and verified:

- Shortened the recording feedback animation from 580 ms to 360 ms.
- Ran encoder initialization asynchronously and overlapped it with the feedback animation instead of blocking startup first.
- Switched recording startup to the software H.264 path to avoid hardware encoder probing delays.
- Added async startup coverage; the smoke probe reached capture state in 37 ms on a 64×64 region.

### Localization and self-contained Windows release

Implemented and verified:

- Confirmed Simplified Chinese and English settings, with Simplified Chinese as the default.
- Completed English translations for annotation tools, settings, recording status, tooltips, and accessibility names.
- Published a self-contained win-x64 single-file executable and built an Inno Setup installer plus portable ZIP.
- Reinstalled the final setup silently and launched the installed app with `DOTNET_ROOT` removed.
- Documented Windows 10/11 x64 support and the no-additional-runtime installation flow.

### Bilingual README and support section

Implemented and verified:

- Added a simplified Chinese README with English/Chinese switch links on both versions.
- Added a WeChat Pay and WeChat chat support section with the supplied `money.png` and `wechat.png` QR codes at the end of both READMEs.
- Verified both language links and the donation image path.

### Verification summary

- `scripts\build.ps1`: **0 warnings, 0 errors**.
- Smoke harness: **39/39 passed**.
- WPF UI smoke harness: **126/126 passed**.
- Encoding orientation, async startup, and cancellation smoke harness: **4/4 passed**.
- Packaged build output launched on the real desktop; screenshot preview and recording controls showed enabled Annotate buttons, and the recording button opened live annotation.
- Miu artwork embedded actions, direct dragging, and ring-charm Settings entry were verified.
- Right-click opened the ContextMenu without an error dialog.
- Physical clicks on the red record button opened region selection.
- Text-editor dragging and committed text position were verified.
- Process name and visible tray icon state were verified.
- Cleaned Miu artwork was verified against the real desktop with no dark backdrop.
- Capture and record hover effects were captured and visually verified.
- Settings sound test invoked without error.
- Watermark-enabled and watermark-disabled screenshot/recording outputs were both verified.
- Annotation color/font controls, header dragging, Alt+drag, focus return, and committed text origin were verified in a live WPF host; runtime evidence was rendered for the filled toolbar and compact annotation UI.
- Full desktop automation was attempted but Windows LockApp held the foreground process and blocked synthetic mouse delivery to the region selector; no end-to-end desktop pass is claimed for this iteration.
- Auto-saved screenshot and decoded recording frame both showed the transparent-background Miu watermark.
- Decoded recording frame kept the correct orientation.
- Settings Exit button was invoked through UI Automation and the application process exited cleanly.
- Real desktop screenshot, clipboard, PNG export, MP4 recording, and live annotation verified.
- Current release files: `dist/MiaoCap`.
- Framework-dependent release output is approximately 1.6 MB across runtime dependency files; this is not a self-contained installer.

### Technical deviation and remaining work

- Recording currently uses GDI capture plus Media Foundation, not Windows Graphics Capture.
- Audio recording, social beautification, installer, performance measurements, and WGC migration remain future work.
- The build script uses isolated outputs so a running Miao Cap instance does not block release packaging.
