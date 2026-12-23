# Miao Cap — Phase 0/1 Design

**Goal:** Build the first real Windows desktop slice of Miao Cap: a transparent, borderless, draggable floating Miao toolbar with Capture and Record entries, global hotkeys, tray recovery, region screenshot, clipboard copy, PNG save, preview, and a non-blocking paw-wave animation.

**Architecture:** A small `MiaoCap.Core` library owns the explicit application state machine, settings models, hotkey definitions, and capture-region geometry. A WPF shell owns transparent windows, original vector character art, animation, tray/hotkey interop, region selection, and the GDI screenshot bridge. Recording and annotation are isolated behind interfaces so Phase 3/4 can add Windows Graphics Capture without reshaping the UI.

**Phase 1 data flow:** `Idle -> SelectingCaptureRegion -> ScreenshotReady`. Capture hides the floating window, opens one transparent selector per monitor, returns physical-pixel bounds, captures with GDI, saves a PNG, copies it to the clipboard, then opens a preview. `Esc` returns to `Idle`; failures move to `Error` and surface a visible message before returning to `Idle`.

**Character direction:** Original sky-blue caterpillar-cat placeholder with a new silhouette, ear placement, eye proportions, feet arrangement, and back markings. It uses only the broad palette and shape language of the supplied reference, not tracing or close reproduction. Art lives under `src/MiaoCap/Assets/Miao`.

**Validation scope:** Phase 0 verifies portable .NET 10 SDK availability, WPF build, transparent no-activate window behavior, per-monitor selector geometry, DPI-aware physical-pixel capture, and the separation needed for recording overlays. It does not claim that WGC recording or video annotation is complete; those remain Phase 3/4 and must be demonstrated before being marked done.

**Error handling:** Capture failures never crash the app; they are logged, shown in the preview/status area, and leave the floating toolbar recoverable. Invalid saved window positions are clamped back to the virtual desktop. JSON settings failures fall back to defaults and preserve the corrupt file for diagnosis.

**Testing:** A dependency-free smoke test project exercises state transitions, cancellation, region normalization, hotkey parsing, and settings round-trips. Manual acceptance verifies real screen capture, clipboard content, saved PNG, multi-monitor selection, tray restore, hotkeys, and animation responsiveness.
