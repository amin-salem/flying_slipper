#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")"
: "${TOOLS:?Set TOOLS to an Android SDK build-tools directory}" "${PLATFORM:?Set PLATFORM to android.jar}" "${KEYSTORE:?Set KEYSTORE to a test JKS}" "${PASS:?Set PASS for the test key and store}"
export PASS
mkdir -p out/{res/drawable-nodpi,assets,classes,dex}
cp ../../android/app/src/main/res/mipmap-xxxhdpi/ic_launcher.png out/res/drawable-nodpi/launcher.png
python3 prepare.py
"$TOOLS/aapt2" compile --dir out/res -o out/res.zip
"$TOOLS/aapt2" link -I "$PLATFORM" --manifest AndroidManifest.xml -A out/assets -o out/base.apk out/res.zip
if [[ -n "${ECJ:-}" ]];then
 java -jar "$ECJ" -1.8 -proc:none -bootclasspath "$PLATFORM:$TOOLS/core-lambda-stubs.jar" -d out/classes Game.java
else
 javac -source 8 -target 8 -bootclasspath "$PLATFORM:$TOOLS/core-lambda-stubs.jar" -d out/classes Game.java
fi
"$TOOLS/d8" --min-api 26 --lib "$PLATFORM" --output out/dex $(find out/classes -name '*.class')
(cd out/dex; zip -q ../base.apk classes.dex)
"$TOOLS/zipalign" -f 4 out/base.apk out/aligned.apk
apk=Flying-Slipper-0.7.0.apk
"$TOOLS/apksigner" sign --ks "$KEYSTORE" --ks-pass env:PASS --key-pass env:PASS --out "$apk" out/aligned.apk
"$TOOLS/apksigner" verify --verbose --print-certs "$apk"
"$TOOLS/zipalign" -c 4 "$apk"
"$TOOLS/aapt" dump badging "$apk" | head -15 || true
