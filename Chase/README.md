# Flying Slipper · Endless Tehran

Download [Flying-Slipper-Chase.html](Flying-Slipper-Chase.html) and open it locally in a WebGL 2 browser. Game assets, Persian font, music and effects are included. Choose کیفیت سبک to reduce pixel count and shadow resolution.

Press شروع or Enter. Swipe horizontally to move one lane. Swipe up, tap the street or press Space to jump. Swipe down to roll under rugs or drop from a jump. Arrow keys work too. Use P or Escape to pause. Sound, graphics and home controls are also available while paused.

Ali starts at 7.6 m/s and reaches 11.5 m/s near 280 m and builds to 12.7 m/s by 900 m. Follow the coin lines, change lanes around the pots and look for the parent's close-up. Jump over a low throw and stay grounded for a high one. Mum throws the blue slipper and Dad throws the remote. Each item stays attached to its hand until release. A hit briefly slows Ali and brings both parents back into view. On the third miss the score freezes and the family catches up before the results appear. Metres earn 10 points each, coins 25 and clean passes under rugs or past throws 40. Near misses add 15 points. The best score is local when browser storage is available.

## Building and testing

Run inside Chase with Node, npm, ImageMagick (convert), Python 3 and the sibling Art and assets directories.

```sh
npm install --no-save three@0.160.0 esbuild@0.28.2
PATH="$PWD/node_modules/.bin:$PATH" python3 build.py
node test.mjs
# For the browser test install Python Playwright and specify the Chromium executable.
CHROMIUM=/usr/bin/chromium python3 verify.py
```

The build reuses the alley generator and approved character meshes. JPEG texture compression applies to the browser build only. Ali uses the existing stride with stance correction, buffered jumps, fast drops, slide poses and a speed-dependent cadence. Three recycled street sections use the same architecture with varying coin lines and attack patterns. The previous 60 m trial is available at Git commit ef16ec1. The Android app, Unity trial and live rankings are separate.

The simulation follows a 1,920 m route at four tick rates, checks all 900 coins and verifies a loss without inputs. The browser test uses a controlled clock, a 390 by 844 viewport and synthetic inputs. It does not measure phone frame rates.
