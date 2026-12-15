#!/usr/bin/env bash
# Use ANDROID_SERIAL for a designated test device. Never uninstall or clear saves.
set -euo pipefail
app=ir.flyingslipper.urp.playtest
[[ $(adb shell getprop ro.product.cpu.abilist) == *arm64-v8a* ]]
(( $(adb shell getprop ro.build.version.sdk | tr -d '\r') >= 26 ))
apk=${1:?pass verified APK}
: "${ANDROID_SERIAL:?select an authorized test device}"
cert(){
    apksigner verify --print-certs "$1" | awk '/^Signer #1 certificate SHA-256 digest:/ {print $NF}'
}
signer=$(cert "$apk")
[[ $signer =~ ^[[:xdigit:]]{64}$ ]]
badging=$(aapt dump badging "$apk")
[[ $badging == "package: name='$app' "* && $badging == *"native-code: 'arm64-v8a'"* ]]
installed=$(adb shell pm path "$app" | tr -d '\r' | sed -n 's/^package:\(.*\/base.apk\)$/\1/p')
if [[ -n "$installed" ]]; then
    tmp=$(mktemp -d)
    trap 'rm -rf "$tmp"' EXIT
    adb pull "$installed" "$tmp/base.apk" >/dev/null
    [[ $(cert "$tmp/base.apk") == "$signer" ]] || { echo "Signer mismatch. Existing game left untouched."; exit 1; }
fi
adb install -r "$apk" | grep -F Success
since=$(adb shell date '+%m-%d\ %H:%M:%S.000' | tr -d '\r')
adb shell am force-stop "$app"
adb shell monkey -p "$app" -c android.intent.category.LAUNCHER 1
sleep 12
pid=$(adb shell pidof "$app" | tr -d '\r')
adb shell input keyevent HOME
sleep 3
adb shell monkey -p "$app" -c android.intent.category.LAUNCHER 1
sleep 10
[[ -n "$pid" && "$pid" == "$(adb shell pidof "$app" | tr -d '\r')" ]]
adb shell dumpsys meminfo "$app" | grep -E 'TOTAL|Native Heap'
log=$(adb logcat -b crash -d -T "$since")
if grep -Fq "$app" <<< "$log"; then echo 'Crash detected'; exit 1; fi
echo 'Launch and resume smoke check passed'
