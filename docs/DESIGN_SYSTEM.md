# Miu Cap — Design System V0.4

## Character

Miu uses the supplied `Miu1.png` directly as the floating-toolbar artwork. It already provides the transparent exterior, ice-blue bug body, black/dark device panel, original UI colors, and fine details, so no derived fill layer is applied at runtime. The capture button in the upper-left of the artwork and the record button in the lower-right are transparent hit areas; no extra visible action dock is drawn. The ring charm acts as the Settings hit area. `MiuControl` adds the interaction layer from `MiuSet.png`: breathing, an eyelid blink, frost burst on capture hover/click, and fog plus red recording glow on record hover/click. The supplied watermark mark is cropped from `MiuSet.png`, its dark background is removed, and it can be toggled in Settings before being applied to the top-right of screenshots and recorded frames.

Asset locations:

- `src/MiaoCap/Assets/Miao/Miu1.png`
- `src/MiaoCap/Assets/Miao/MiuControl.xaml`
- `src/MiaoCap/Assets/Miao/MiuWatermark.png`

## Color tokens

| Token | Value | Use |
| --- | --- | --- |
| `FrostBackground` | `#07111F` | Settings and large surfaces |
| `FrostSurface` | `#0E1D30` | Cards and floating toolbar |
| `FrostSurfaceRaised` | `#14273D` | Hover and raised controls |
| `FrostInput` | `#091827` | Text fields and combo boxes |
| `FrostBorder` | `#294A67` | Default borders |
| `IceBlue` | `#9AE7FF` | Primary actions and highlights |
| `IceBlueDark` | `#43B9E8` | Focus and active accents |
| `IceBlueSoft` | `#1C3B55` | Secondary controls |
| `Ink` | `#EAF8FF` | Primary text |
| `Muted` | `#8AA6C2` | Secondary text |
| `RecordRed` | `#FF5F78` | Recording state |
| `SuccessGreen` | `#62E6C3` | Saved state |
| `Danger` | `#FF9BAD` | Exit and destructive emphasis |
| `CanvasSurface` | `#F4F7FA` | Screenshot and annotation canvas |

## Shape and spacing

- Floating toolbar and settings corner radius: 22 DIPs
- Floating Miu artwork: 200 DIPs square inside a 220-DIP window
- Card corner radius: 14 DIPs
- Control corner radius: 8–10 DIPs
- Outer padding: 10–22 DIPs depending on surface
- Compact spacing: 6–12 DIPs
- Primary actions use ice-blue fills with dark navy labels
- Secondary controls use translucent navy fills with frost borders

## Typography

- Font family: `Segoe UI Variable`, falling back to `Segoe UI` and `Microsoft YaHei UI`
- Settings title: 22 DIPs, semibold
- Section headers: 12 DIPs, semibold, ice blue
- Body and fields: 12–13 DIPs
- Status text: 10.5–11 DIPs, muted

## Motion

- Breathing: 2.8s subtle scale on the Miu image
- Blink: brief ice-colored eyelid overlay every 5.6s
- Capture hover: two icy swoosh trails sweep around the capture button, followed by a broader frost flash and particles, matching the rhythm of `MiuAct1.gif`.
- Recording hover: three cold fog puffs drift left in sequence, followed by a delayed red record-button pulse and glow, matching the rhythm of `MiuAct2.gif`.
- Recording click/start: mascot bounce plus record-glow pulse
- All motion respects the animation setting

## Sound

- Short synthesized offline tones are used for capture, record start, stop, and errors.
- Sound is disabled by default and can be toggled in Settings.
- Settings includes a Test sound button for immediate feedback.
- Audio failures never interrupt capture or recording.

## Watermark

- The Miu watermark is positioned at the top-right of captured images and encoded video frames.
- Size scales with the shorter side of the capture, clamped between 48 and 112 pixels.
- The Settings watermark toggle controls both screenshot and recording output.
- The mark uses 88% opacity and a consistent margin.
- The source watermark PNG has a transparent background; no solid color panel is drawn behind it.
- Screenshot watermarking happens before PNG save, clipboard copy, and preview.
- Recording watermarking happens after annotation compositing and before encoding.

## Components

- The floating toolbar is the Miu artwork itself. The upper-left capture area and lower-right record area are transparent hit targets; the ring charm opens Settings.
- Dragging is handled on the visible Miu component while action hit areas remain clickable.
- Settings uses dark cards for General and Hotkeys, with a fixed footer.
- The settings footer keeps Cancel and Save on the right and places a clearly differentiated Exit button on the left.
- Screenshot preview and recording controls expose explicit contextual Annotate buttons.
- Annotation tools use a compact grouped toolbar with icon+label buttons, a visible active-tool state, color/font controls, undo/clear, and one primary Done action.
- Screenshot capture opens a borderless snapshot directly, sized to roughly 75% of the work area while preserving the captured aspect ratio.
- The snapshot toolbar is a semi-transparent light blue-white row below the image with Move, Arrow, Pen, Rectangle, Text, Occlusion, Undo, Copy, and Save As. Move is the default mode and restores snapshot dragging.
- Drawing is disabled by default; clicking a tool enables annotation, while browse mode allows dragging the borderless snapshot.
- The close affordance is a borderless light-blue X that turns red only on hover.
- All annotation drawing and text default to `#E53935` red.
- Text uses a separate Paint-style editor: transparent background, thin red border, four corner handles, compact 120×44 DIP starting size, automatic growth up to 360×72, and no legacy header/commit-button decorations.
- The text editor is positioned with canvas coordinates, captures the pointer during dragging, preserves the grab-point offset, clamps to the snapshot bounds, and commits red text with Enter. Empty Enter or right-click inside the annotation canvas cancels and removes the editor.
- Copy and Save As render the current annotations without closing the snapshot; Esc or the close button dismisses it.
- Recording annotation uses the same light blue-white single-row toolbar at the screen top center, with color/font controls, Arrow, Pen, Rectangle, Text, Occlusion, Undo, Clear, and Done; drawing is disabled until a tool is selected. The bar is compact, semi-transparent, draggable only along the top edge, and hides immediately when it loses focus.
- The recording toolbar retracts after 2.5 seconds without interaction or immediately on deactivation, and reveals again when the cursor leaves and returns to its current top-edge position.
- Recording controls use a compact semi-transparent surface with only a red status dot and Annotate, Cancel, and Stop actions; there is no timer or mascot in the control bar. The surface is draggable while button clicks remain isolated.
- The text editor can reach both top-left and bottom-right without disappearing under the canvas edge.
- Screenshot annotation keeps Cancel and a keyboard hint in the footer; Done lives only in the toolbar.
- Save As suggests an unused `-copy` filename instead of reopening the auto-saved file.
- Preview, annotation, and recording controls share the same frost/navy tokens.
- Screenshot and annotation canvases remain light so captured content is easy to judge.

## Localization

- Settings offers Simplified Chinese and English, with Simplified Chinese as the default.
- User-visible controls, tooltips, status messages, and accessibility names use the shared string table.
- English uses full labels such as Rectangle, Occlude, Font size, and Close snapshot.

## Accessibility

- Visible keyboard focus uses ice-blue borders
- Primary and secondary text maintain high contrast on navy surfaces
- Text labels accompany primary icons
- Exit is labeled and exposed through UI Automation
- Reduced motion respects the animation setting
