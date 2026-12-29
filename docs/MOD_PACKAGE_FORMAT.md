# .grannymod package format

A `.grannymod` file is a ZIP archive. The extension is for clarity; the archive is not an executable.

## Required layout

```
example.grannymod
├── manifest.json
├── preview.png
└── assets/
    ├── textures/
    ├── audio/
    ├── models/
    └── ui/
```

Example `manifest.json`:

```json
{
  "id": "winter-bedroom",
  "name": "Winter Bedroom",
  "version": "1.0.0",
  "author": "Mod Author",
  "description": "A winter-themed bedroom resource pack.",
  "gameVersions": ["1.0"],
  "tags": ["visual", "environment"]
}
```

## Safety rules

- Mods are data-only. The manager does not load or execute C#, DLLs, JavaScript, shell scripts, APKs, or native libraries.
- Archive paths must be relative and may not contain parent-directory traversal.
- The first implementation limits archives to 2,000 entries, 512 MiB expanded total, and 128 MiB per file.
- The manifest must be at the archive root.
- Mod IDs use lowercase letters, digits, dots, underscores, and hyphens.
- Installing a replacement uses a staging directory and attempts to restore the previous version if replacement fails.

## Current implementation boundary

The package currently validates and installs data safely and stores enabled/disabled state. It does not yet replace game textures, models, audio, or UI at runtime. Those resource adapters must be connected to the actual Unity scene and asset structure after the base game project and its matching asset pack are added.
