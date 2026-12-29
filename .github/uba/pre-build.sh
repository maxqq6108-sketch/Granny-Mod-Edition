#!/usr/bin/env bash
set -euo pipefail

REPO_ROOT="$(git rev-parse --show-toplevel)"
PROJECT_DIR="$REPO_ROOT/prepared"
ARTIFACT_ID="18136132224"
ARTIFACT_URL="https://api.github.com/repos/maxqq6108-sketch/Granny-Mod-Edition/actions/artifacts/$ARTIFACT_ID/zip"

if [[ -z "${GITHUB_ARTIFACT_TOKEN:-}" ]]; then
  echo "::error::Missing GITHUB_ARTIFACT_TOKEN. Add a GitHub fine-grained token with Actions: Read to Unity Build Automation environment variables."
  exit 1
fi

TMP_DIR="$(mktemp -d)"
trap 'rm -rf "$TMP_DIR"' EXIT

echo "Downloading prepared Granny Legacy Unity project artifact..."
HTTP_CODE="$(curl -L --silent --show-error --output "$TMP_DIR/project.zip" --write-out "%{http_code}" \
  -H "Accept: application/vnd.github+json" \
  -H "Authorization: Bearer $GITHUB_ARTIFACT_TOKEN" \
  -H "X-GitHub-Api-Version: 2026-03-10" \
  "$ARTIFACT_URL")"

if [[ "$HTTP_CODE" != "200" ]]; then
  echo "::error::GitHub artifact download returned HTTP $HTTP_CODE. The prepared artifact may have expired."
  exit 1
fi

mkdir -p "$TMP_DIR/extracted"
unzip -q "$TMP_DIR/project.zip" -d "$TMP_DIR/extracted"

if [[ ! -d "$TMP_DIR/extracted/Assets" || ! -d "$TMP_DIR/extracted/ProjectSettings" || ! -f "$TMP_DIR/extracted/Packages/manifest.json" ]]; then
  echo "::error::Downloaded artifact does not contain a complete Unity project at its root."
  exit 1
fi

rm -rf "$PROJECT_DIR/Assets" "$PROJECT_DIR/ProjectSettings" "$PROJECT_DIR/Packages"
mkdir -p "$PROJECT_DIR"
cp -a "$TMP_DIR/extracted/Assets" "$TMP_DIR/extracted/ProjectSettings" "$TMP_DIR/extracted/Packages" "$PROJECT_DIR/"

mkdir -p "$PROJECT_DIR/Assets/Editor"
rm -rf "$PROJECT_DIR/Packages/com.grannymodedition.modmanager"
cp -a "$REPO_ROOT/Packages/com.grannymodedition.modmanager" "$PROJECT_DIR/Packages/"
cp "$REPO_ROOT/build-tools/GrannyAndroidBuild.cs" "$PROJECT_DIR/Assets/Editor/"

echo "Unity project restored and Granny Mod Edition Android build files integrated."
echo "Unity version: $(sed -n 's/^m_EditorVersion: //p' "$PROJECT_DIR/ProjectSettings/ProjectVersion.txt")"
