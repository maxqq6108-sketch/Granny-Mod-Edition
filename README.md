# Granny Mod Edition

An Android-focused mod manager project for Granny: Legacy.

## Current development branch

The initial mod manager foundation is being developed in `feature/mod-manager-foundation`. The original `main` branch is kept unchanged while the work is reviewed.

## Mod manager foundation

Unity package: `Packages/com.grannymodedition.modmanager`

The first implementation provides:

- `.grannymod` ZIP package format with a root `manifest.json`.
- Manifest and archive validation.
- Protection against unsafe ZIP paths and duplicate archive paths.
- Archive size and file-count limits.
- Rejection of scripts, libraries, and executable file types.
- Staged installation with an attempt to restore the previous version if installation fails.
- Installed-mod registry with enabled/disabled state.

See [the package format](docs/MOD_PACKAGE_FORMAT.md) and [project status](docs/PROJECT_STATUS.md).

## Important

This is not yet a complete playable Android build. The upstream Granny: Legacy Unity project and its matching release asset pack still need to be brought into this repository. The upstream project specifies Unity `6000.5.5f1`; its asset pack must preserve the original GUIDs.

The in-game Mods button, Android file picker, runtime resource replacement, and APK build will be added only after the actual Unity project is present and can be tested.

## Upstream project

[Wave351/GrannyLegacy-Decompile](https://github.com/Wave351/GrannyLegacy-Decompile)
