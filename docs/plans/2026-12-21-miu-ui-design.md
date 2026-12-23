# Miu UI Refresh Design

## Goal

Refresh Miao Cap's floating toolbar and supporting windows to match the two supplied Miu references while preserving the existing compact product shape.

## Direction

- Use a deep navy glass background, pale ice-blue accents, soft cyan glow, white frost highlights, and a restrained red recording state.
- Create an original vector mascot inspired by the reference: a white frost spirit curled around a dark capture device, with a single dark eye, crescent horns, a ring charm, and snow-star motifs.
- Do not embed or redistribute the supplied reference images in the application.
- Keep Capture and Record as the two primary actions. Keep Record visibly incomplete until its existing region-recording implementation is verified.
- Add a visible settings entry on the floating toolbar and an explicit Exit button at the bottom of the settings window.
- Carry the same visual tokens through preview, annotation, and recording controls without changing capture or annotation behavior.

## Acceptance Criteria

- The floating toolbar uses the new Miu vector mascot and ice/navy theme.
- Settings uses the same theme and exposes a localized Exit button.
- Activating Exit from settings requests application shutdown through the existing exit path.
- Cancel and Save retain their current behavior.
- Existing smoke checks and a new WPF UI smoke check pass.
- Release build completes with zero warnings and zero errors.
- The real desktop app is launched, settings is opened, and the new UI is visually verified.
