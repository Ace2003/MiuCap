# Miao Cap — Project Instructions

Miao Cap is a lightweight Windows 10/11 x64 desktop app for capture, recording, and contextual annotation. Slogan: **Capture your little wins.**

## Product constraints

- Default UI is one small transparent floating toolbar with an original blue caterpillar-cat named Miao above `Capture` and `Record`.
- Do not build a traditional large main window, account system, cloud sync, OCR, long screenshot, AI, plugin system, or professional video editor.
- Annotation is contextual: after a screenshot or during a recording. There is no standalone annotation entry button.
- Record must be visibly marked as incomplete until real region recording works.
- Never claim a feature is complete without a successful build and observed runtime verification.

## Technical direction

- C# / .NET 10 LTS / WPF on Windows.
- Portable SDK is stored in `.tools/dotnet`; do not assume `dotnet` is on PATH.
- Phase 3 recording uses GDI `BitBlt` plus Media Foundation sink-writer encoding through Vortice.MediaFoundation. Windows Graphics Capture is not implemented yet.
- Screenshot capture includes layered windows with `CAPTUREBLT`; recording omits it and keeps control/annotation toolbars outside the selected region.
- Keep character assets under `src/MiaoCap/Assets/Miao`.
- Keep state, settings, geometry, capture, recording, annotation, export, and configuration separated.

## Commands

```powershell
.\.tools\dotnet\dotnet.exe build MiaoCap.sln -c Release
.\.tools\dotnet\dotnet.exe run --project tests/MiaoCap.Smoke/MiaoCap.Smoke.csproj -c Release
.\.tools\dotnet\dotnet.exe run --project src/MiaoCap/MiaoCap.csproj -c Release
```

## Required project docs

Maintain `README.md`, `docs/PROGRESS.md`, `docs/DESIGN_SYSTEM.md`, and `docs/BUILD_IN_PUBLIC.md`. Record actual build/runtime results only. Do not fabricate performance numbers, users, revenue, or development milestones.

## Delivery rules

- Build and fix errors before reporting completion.
- Preserve cancel paths, repeated-trigger safety, and resource cleanup.
- Keep the app offline at runtime and avoid unnecessary dependencies.
- Do not commit unless the user explicitly asks.
