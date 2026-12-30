#!/usr/bin/env bash
set -euo pipefail

task_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
task_rid="${1:-}"
case "$task_rid" in
  osx-arm64|osx-x64) ;;
  *)
    echo "Usage: scripts/publish-macos.sh osx-arm64|osx-x64" >&2
    exit 2
    ;;
esac

task_output="$task_root/.artifacts/$task_rid/TicTacToe.app"
task_staging="$task_root/.artifacts/$task_rid-staging/TicTacToe.app"
task_artifacts="$task_root/.artifacts"
task_version="$(sed -n 's/.*<Version>\([^<]*\)<\/Version>.*/\1/p' "$task_root/src/TicTacToe.Desktop/TicTacToe.Desktop.csproj" | head -n 1)"
if [[ ! "$task_version" =~ ^[0-9]+\.[0-9]+\.[0-9]+([.-][0-9A-Za-z.-]+)?$ ]]; then
  echo "Could not read a valid app version from the desktop project." >&2
  exit 1
fi
if [[ -L "$task_artifacts" ]]; then
  echo "Refusing to publish through linked directory: $task_artifacts" >&2
  exit 1
fi
mkdir -p "$task_artifacts"
mkdir -p "$task_artifacts/$task_rid" "$task_artifacts/$task_rid-staging"
for task_path in "$task_output" "$task_staging"; do
  task_parent_path="$(dirname "$task_path")"
  if [[ -L "$task_parent_path" ]]; then
    echo "Refusing to replace output through linked directory: $task_parent_path" >&2
    exit 1
  fi
  task_parent="$(cd "$task_parent_path" && pwd)"
  task_expected_parent="$task_artifacts/$task_rid"
  if [[ "$task_path" == "$task_staging" ]]; then
    task_expected_parent="$task_artifacts/$task_rid-staging"
  fi
  if [[ "$task_parent" != "$task_expected_parent" ]]; then
    echo "Refusing to replace output outside $task_artifacts" >&2
    exit 1
  fi
  if [[ -L "$task_path" ]]; then
    echo "Refusing to replace linked output: $task_path" >&2
    exit 1
  fi
done

rm -rf "$task_staging"
mkdir -p "$task_staging/Contents/MacOS" "$task_staging/Contents/Resources"
dotnet publish "$task_root/src/TicTacToe.Desktop" \
  --configuration Release --runtime "$task_rid" --self-contained true \
  --output "$task_staging/Contents/MacOS" --disable-build-servers -m:1 \
  -p:UseSharedCompilation=false -p:RestoreLockedMode=true \
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true \
  -p:DebugType=embedded -p:CopyOutputSymbolsToPublishDirectory=false
find "$task_staging/Contents/MacOS" -maxdepth 1 -type f -name '*.pdb' -delete
if [[ ! -x "$task_staging/Contents/MacOS/TicTacToe.Desktop" ]]; then
  echo "Expected the self-contained app executable in staging." >&2
  exit 1
fi
cat > "$task_staging/Contents/Info.plist" <<'PLIST'
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
  <key>CFBundleName</key><string>Tic Tac Toe</string>
  <key>CFBundleDisplayName</key><string>Tic Tac Toe</string>
  <key>CFBundleIdentifier</key><string>com.mzipper.tictactoe</string>
  <key>CFBundlePackageType</key><string>APPL</string>
  <key>CFBundleExecutable</key><string>TicTacToe.Desktop</string>
  <key>CFBundleVersion</key><string>$task_version</string>
  <key>CFBundleShortVersionString</key><string>$task_version</string>
  <key>LSMinimumSystemVersion</key><string>12.0</string>
</dict>
</plist>
PLIST
rm -rf "$task_output"
mv "$task_staging" "$task_output"
echo "Built unsigned app bundle: $task_output"
echo "Open it on a Mac with the matching architecture. Signing and notarization are not included."
