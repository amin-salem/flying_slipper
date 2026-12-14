#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
version=$(awk '/^m_EditorVersion:/{print $2}' ProjectSettings/ProjectVersion.txt)
editor=${UNITY:-"$HOME/Unity/Hub/Editor/$version/Editor/Unity"}
if [[ ! -x "$editor" ]]; then
    echo "Missing Unity $version. Set UNITY to its activated editor executable." >&2
    exit 2
fi
sdk="${ANDROID_SDK_ROOT:-$(dirname "$editor")/Data/PlaybackEngines/AndroidPlayer/SDK}"
tools=${BUILD_TOOLS:-$(find "$sdk/build-tools" -mindepth 1 -maxdepth 1 -type d | sort -V | tail -1)}
for tool in apksigner aapt; do
    [[ -x "$tools/$tool" ]] || { echo "Missing $tool in $tools" >&2; exit 2; }
done
mkdir -p Builds
apk=Builds/Flying-Slipper-0.11.0.apk
if [[ -f "$apk" ]]; then mv "$apk" "$apk.previous"; fi
"$editor" -batchmode -quit -projectPath "$PWD" -buildTarget Android -executeMethod ChaseSetup.Android -logFile Builds/android.log || {
    tail -80 Builds/android.log; exit 1;
}
python3 Checks/verify_native.py "$apk"
"$tools/apksigner" verify --verbose "$apk"
"$tools/aapt" dump badging "$apk" > Builds/badging.txt
grep -E "^package: name='ir.flyingslipper.urp.playtest' versionCode='1100' versionName='0.11.0'" Builds/badging.txt
sha256sum "$apk" | tee "$apk.sha256"
