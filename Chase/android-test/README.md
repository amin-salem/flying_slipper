# Flying Slipper · Android playtest 0.7.0

This Phase 7 movement preview uses the existing Three.js renderer in WebView. The Unity URP project is separate. This package can coexist with 0.6.1 and has its own local score. Android system haptics are optional.
This separate test package loads the endless chase locally in Android System WebView. It requires Android 8 or later, WebGL 2 and a current WebView. It requests no Android permissions and sends no telemetry. During pause or after losing, tap کپی برای بازخورد to copy a short summary. You decide where to paste it.

The included APK is signed with a test certificate. It installs alongside the original game. A later build signed with a different key will require uninstalling this preview, clearing its local best score.

## Rebuild

Set TOOLS to the Android SDK build-tools directory, PLATFORM to the SDK android.jar, KEYSTORE to a single-key test JKS and PASS to the store and key password. Use a JDK with javac or set ECJ to an Eclipse compiler jar. Run `bash build.sh` with zip and Python 3 available. Never commit signing keys. The included build used build-tools 34, platform 35 and ECJ 3.38.

The build checks signing and alignment. Run `CHROMIUM=/path/to/chromium python3 verify_apk.py` with Playwright installed for a browser smoke test of the embedded page. Physical Android testing is still needed.

APK SHA-256 `a4f4aa99de9eea799a23e48d51f9ff951d435d75121ebf947cf833220abe5c18`
