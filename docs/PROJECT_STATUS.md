# Project status

## Repository

- Base branch: `main`
- Mod manager work: `feature/mod-manager-foundation`
- Unity package: `Packages/com.grannymodedition.modmanager`

## Implemented in this branch

- Data-only `.grannymod` ZIP package format.
- Manifest parsing and validation.
- ZIP path traversal and duplicate-path checks.
- Limits for archive entry count and expanded file sizes.
- Rejection of executable and script file types.
- Staged installation with rollback attempt.
- Installed-mod registry and enabled/disabled state.

## Not yet integrated

- The decompiled Granny: Legacy Unity project is not yet present in this repository.
- The original project's matching release asset pack is not present.
- No in-game Mods button or visual menu has been wired into the original menu scene.
- Android document picker integration is not yet implemented.
- Runtime adapters for replacing game resources are not yet implemented.
- No APK has been built or tested.

## Required base project

The upstream project README specifies Unity `6000.5.5f1` and a matching release asset pack. The asset pack must be extracted into the Unity project while preserving GUIDs. A fresh AssetRipper export is not a compatible substitute.

## Next integration sequence

1. Bring the upstream Unity project into this repository.
2. Add the matching asset pack and verify the original menu scene opens.
3. Add an Android-compatible document picker.
4. Wire the Mods button and manager screen into the actual menu.
5. Connect supported resource types to game loading.
6. Build and test on Android before calling the APK ready.
