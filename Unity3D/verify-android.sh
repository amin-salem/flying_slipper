#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
sdk="${ANDROID_SDK_ROOT:-${ANDROID_HOME:-}}"
tools=${BUILD_TOOLS:-$(find "$sdk/build-tools" -mindepth 1 -maxdepth 1 -type d | sort -V | tail -1)}
for tool in apksigner aapt zipalign; do
    [[ -x "$tools/$tool" ]] || { echo "Missing $tool in $tools" >&2; exit 2; }
done
cd Builds
apk=Flying-Slipper-0.59.0.apk
source ../sign-test.sh
bytes=$(stat -c %s "$apk")
echo "Signed APK bytes $bytes"
(( bytes <= 65*1024*1024 )) || { echo "APK exceeds 65 MiB playtest budget"; exit 1; }
python3 ../Checks/verify_native.py "$apk"
"$tools/zipalign" -c 4 "$apk"
"$tools/apksigner" verify --verbose --print-certs "$apk"
signer=$("$tools/apksigner" verify --print-certs "$apk" | awk '/^Signer #1 certificate SHA-256 digest:/ {print $NF}')
[[ $signer =~ ^[[:xdigit:]]{64}$ ]]
printf "Certificate SHA-256 %s\n" "$signer" >> signing.txt
"$tools/aapt" dump badging "$apk" > badging.txt
grep -F "package: name='ir.flyingslipper.urp.playtest' versionCode='5900' versionName='0.59.0'" badging.txt
sha256sum "$apk" | tee "$apk.sha256"
