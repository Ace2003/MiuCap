# Screenshot Snapshot and Annotation Toolbar Design

## Goal

Replace the separate screenshot preview step with a borderless snapshot workspace, and unify screenshot/recording annotation controls as light blue-white single-row toolbars.

## Screenshot Flow

- Capture keeps the existing drag-to-select region interaction.
- After capture, open a borderless snapshot directly instead of the old preview window.
- Size the snapshot to roughly 75% of the work area while preserving the captured aspect ratio.
- Place one light blue-white toolbar row below the snapshot: Line, Pen, Rectangle, Text, Occlusion, Copy, Save As.
- Keep Esc and a small close affordance for dismissing the snapshot.
- Copy and Save As render the current annotations without closing the snapshot.

## Recording Annotation

- Keep the annotation toolbar outside the recorded region.
- Show it as a single light blue-white row above the region when space allows.
- Use the same visual language as the snapshot toolbar.
- Include Line, Pen, Rectangle, Text, Occlusion, color/font controls, Undo, Clear, and Done.

## Shared Model

- Add a straight-line tool and shape while retaining the existing arrow model for compatibility.
- Keep annotation document/rendering contracts intact except for the new line primitive.
- Use high-quality bitmap scaling in the snapshot.

## Verification

- Core smoke covers the new line tool/shape.
- WPF UI smoke covers snapshot sizing, toolbar actions, line selection, and recording toolbar structure.
- Runtime evidence renders the borderless snapshot with its toolbar and the top recording toolbar.
