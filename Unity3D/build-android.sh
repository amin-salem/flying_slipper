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
mkdir -p Builds
apk=Builds/Flying-Slipper-0.23.0.apk
if [[ -f "$apk" ]]; then mv "$apk" "$apk.previous"; fi
"$editor" -batchmode -quit -projectPath "$PWD" -buildTarget Android -executeMethod ChaseSetup.Android -logFile Builds/android.log || {
    tail -80 Builds/android.log; exit 1;
}
ANDROID_SDK_ROOT="$sdk" bash verify-android.sh
