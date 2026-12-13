# Flying Slipper · Tehran chase

Download [Flying-Slipper-Chase.html](Flying-Slipper-Chase.html) and open it locally with WebGL 2 enabled. The browser build runs offline. It uses the detailed 60 m alley, Ali’s finger and leg rig, the family slipper mesh and the game's own audio and Persian font.

Tap شروع or press Enter. Swipe left or right to move one lane. Swipe up, tap the street or press Space to jump. Swipe down to land early. Arrow keys also work. P or Escape pauses. The pause panel has sound, graphics and home controls.

Collect 40 coins, steer around the red geraniums, jump over low passes and stay on the ground for high passes. The warning changes colour for the jump window. Reach the turquoise gate before losing all three hearts. Every metre scores 10, each coin 25 and each avoided throw 40. The maximum is 1,800. The best score and settings are local to the browser when storage is available.

## Build and verification

Run inside Chase with Node, npm and Python 3 installed.

```sh
npm install --no-save three@0.160.0 esbuild@0.28.2
PATH="$PWD/node_modules/.bin:$PATH" python3 build.py
node test.mjs
# For the browser test install Python Playwright and specify the Chromium executable.
CHROMIUM=/usr/bin/chromium python3 verify.py
```

The build pulls the scene generator up to the preview markers from Art/Alley and embeds its textures and the GLBs. The simulation tests check the course at four different tick rates. Browser tests use a controlled clock and a 390 by 844 viewport. They do not measure performance on physical devices.

This is a short, finite browser course. The jump uses the running rig with added lift and tilt. The earlier longer gameplay prototype and Unity trial remain separate. The Android game and live rankings are unchanged.
