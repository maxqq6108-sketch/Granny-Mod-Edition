# Unity Build Automation Android route

This route uses Unity's hosted Build Automation instead of starting the Unity Editor inside GitHub Actions.

## Build target

- Repository: `maxqq6108-sketch/Granny-Mod-Edition`
- Branch: `feature/mod-manager-foundation`
- Project subfolder path: `prepared`
- Unity version: `6000.5.5f1`
- Platform: Android
- Pre-build script: `.github/uba/pre-build.sh`

The `prepared` folder contains only a small bootstrap project in Git. The pre-build script replaces it with the full prepared project artifact from GitHub Actions, then integrates the mod-manager package and Android build entry point.

## Required environment variable

Create a fine-grained GitHub token restricted to this repository, with **Actions: Read-only** permission. Do not grant write permissions.

In Unity Build Automation, add the token as a secret environment variable named:

`GITHUB_ARTIFACT_TOKEN`

Never commit the token or paste it into chat.

## Artifact dependency

The script downloads GitHub Actions artifact ID `18136132224`, created by the successful project-preparation run `52501220203`. GitHub artifacts expire, so this route must be configured and run before that artifact expires (currently expected around 2027-01-12).

If the artifact expires, rerun the existing `Prepare Granny Legacy Unity Project` workflow in GitHub Actions and update `ARTIFACT_ID` in the pre-build script to the new artifact ID.

## Important

This is a cloud-build alternative, not a completed APK. Unity Build Automation supports Unity 6000.5 and Android, but the first build still needs to be run and may reveal project or package errors. Check the organization's free DevOps usage allowance before starting; do not enable paid usage or upgrade unless the account owner explicitly chooses to.

The existing GitHub Actions APK workflow still requires a Unity license secret and is not a substitute for this route.
