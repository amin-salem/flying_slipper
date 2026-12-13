# Flying Slipper · 60 m Tehran alley

Run `python3 restore.py` in this directory to extract Tehran.glb and join the two parts of Tehran-Run.mp4. The script verifies both SHA-256 checksums. The offline viewer works directly.
Open Tehran-Alley.html in a WebGL 2 browser. It works offline and starts paused at the comparison view. If the file viewer blocks scripts, download the file and open it directly in Chrome.

## Explore

- Press ▶ to run or pause. Use the bottom bar to scrub the full 60 m. Reset returns to the first shot.
- Click Chase to switch to Explore, which hides Ali and the reward trail. Drag horizontally to inspect a wall. A vertical drag moves along the alley. Press Explore for a three-quarter view and Angle to return to Chase.
- Use the left and right arrow keys to shift sideways. HD switches to Lite, which reduces render and shadow resolution.
- The run follows a prearranged path. Coins and geraniums are visual markers only. The path steers around the pots in its default position. There is no collision, currency, attack or scoring logic in this environment study.

## What's in the scene

Ali v2 runs at 1.8 m/s with one stride per 1.2 m. The preview uses a 48° vertical camera, warm directional light, shadow mapping, sky and ground fill, and depth fog. Shading at the base of walls and below Ali approximates contact darkening. Small leaf motion is implemented in the browser vertex shader.

The two sides have 18 architectural sections with inset gates, window grilles, raised trims, utility pipes, lamps, cables, coolers, balustrades, terracotta planters and trees. Extra paving outside the playable interval supports the camera. The distant city, Milad Tower and Alborz are one painted horizon. Door and window ornament is mostly texture detail. The surface sheet and horizon were generated for this scene. The supplied Ali v2 GLB contains the earlier character texture. Three.js is distributed under the MIT license included alongside Ali.

## Editing

Tehran.blend is the editable assembly with packed textures, lights, the skyline, Ali and a straight camera track. Use material preview or rendered view. The camera travels 60 m in 2,000 frames at 60 fps. Ali's run loops over that range. The WebGL study is the visual reference. Blender uses its own light and color management and omits the browser-only path offsets, markers, vertex wind and contact shading.

Tehran.glb contains the street only, grouped by section and material. Use it for import into a DCC tool. Ali.glb is separate in Art/Ali. The browser builds the geometry directly from alley.js. When making structural changes, edit the generator before exporting again. The packed Blender project can also be edited independently.

## Reproduction

From Art/Alley install three@0.160.0 and esbuild with npm. Make the local esbuild binary available on PATH. Use Python 3, Playwright with Chromium, Blender 4.3.2 and FFmpeg. Set CHROMIUM to the browser executable if needed.

1. Run `PATH="$PWD/node_modules/.bin:$PATH" python build.py` to embed the assets in Tehran-Alley.html.
2. Run `python export_scene.py` then `blender -b --python-exit-code 1 -P pack_scene.py` to regenerate the street GLB and Blender assembly.
3. Run `python compare.py` for the capture and side-by-side comparison. The center panel is a WebGL frame with viewer controls hidden. The side panels use the approved A and B concepts.
4. Run `python capture.py` then `ffmpeg -framerate 24 -i frames/%03d.jpg -c:v libx264 -crf 16 -pix_fmt yuv420p -movflags faststart Tehran-Run.mp4` to record the six-second silent preview. It cuts between samples starting at 0, 16 and 36 m. The clip is rendered frame by frame. Its playback rate does not measure phone performance.

No Unity build, device benchmark or APK is included.
