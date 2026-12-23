# Miu Fill and Annotation UI Design

## Goal

Make Miu read as a solid, fully colored body and device without an outline or extra objects around the body, while making contextual annotation controls more compact and the text editor easier to move.

## Approved Direction

- Preserve Miu's face, capture device, embedded Capture / Record buttons, and ring charm.
- Remove disconnected decorative stars and orbit marks outside the body.
- Fill transparent gaps inside the body/device silhouette with nearby body colors; do not draw a contour stroke or add new external elements.
- Keep the existing transparent floating-window behavior and embedded hit areas.

## Annotation UI

- Replace the wide text-only toolbar with a compact grouped toolbar: color/font controls, five tool buttons with icons and labels, undo/clear, and one primary Done action.
- Show a clear selected state for the active annotation tool.
- Keep the screenshot footer for Cancel and a short keyboard hint; remove the duplicate Done action.
- Enlarge the text editor and its drag header, add a visible grip and explicit Done button, and keep Ctrl+Enter / Esc behavior.
- Allow dragging from the whole header and from the text area while Alt is held.
- Synchronize the inline editor font size with the toolbar font-size selection.

## Architecture

- Add a derived `MiuFilled.png` asset generated from `MiuClean.png`; keep the source asset for provenance.
- Add a small offline artwork-generation utility under `artifacts/miu-fill` so the derived asset can be reproduced without runtime dependencies.
- Keep annotation document and rendering models unchanged; adjust WPF markup, styles, and pointer handling only.

## Verification

- UI smoke checks cover the packaged filled asset, transparent exterior, filled body gap, compact toolbar controls, selected tool state, larger drag target, commit button, and font-size synchronization.
- Desktop automation drags the text editor from both the visible header and Alt+drag inside the text area, then verifies committed text position.
- Release build, core smoke, UI smoke, encoding smoke, and focused desktop annotation verification must pass before completion is reported.
