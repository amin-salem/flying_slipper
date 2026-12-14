#!/usr/bin/env bash
# Use ANDROID_SERIAL for a designated test device. Never uninstall or clear saves.
set -euo pipefail
app=ir.flyingslipper.urp.playtest
[[ $(adb shell getprop ro.product.cpu.abilist) == *arm64-v8a* ]]
(( $(adb shell getprop ro.build.version.sdk | tr -d '\r') >= 26 ))
adb install -r "${1:?pass verified APK}" | grep -F Success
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
