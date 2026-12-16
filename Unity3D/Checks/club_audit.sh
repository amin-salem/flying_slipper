#!/usr/bin/env bash
# Capture only on an authorized, dedicated test phone with notifications disabled.
set -euo pipefail
: "${ANDROID_SERIAL:?select a test phone}"
app=ir.flyingslipper.urp.playtest
out=${1:?pass a new output directory outside the repo}
mkdir -m 700 "$out"
adb shell dumpsys package "$app" | grep -F 'versionName=0.80.0' > "$out/version.txt"
for view in home coach ranked ghost club stories intro daily album shop pass settings wardrobe fitting upgrades missions competition run pause results; do
    read -r -p "Open $view on the phone, then press Enter. " _
    adb shell dumpsys window | grep -E 'mCurrentFocus=.*ir\.flyingslipper\.urp\.playtest/' >/dev/null || {
        echo 'Game is not in front. Stopping.'; exit 1;
    }
    adb exec-out screencap -p > "$out/$view.png"
    python3 - "$out/$view.png" <<'PY'
import struct,sys,pathlib
raw=pathlib.Path(sys.argv[1]).read_bytes()
assert raw[:8]==b'\x89PNG\r\n\x1a\n' and raw[-8:-4]==b'IEND'
w,h=struct.unpack('>II',raw[16:24])
assert w<h, 'expected portrait'
print(sys.argv[1],w,h)
PY
done
