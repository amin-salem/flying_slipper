# Flying Slipper · Family motion study

Run `python3 restore.py` in this directory to extract Slipper.glb from its compressed archive before rebuilding or importing the separate mesh.
Download Family.html and open it directly in a modern browser with WebGL enabled. The file embeds all four models and the rendering code. Choose Family, Mum, Dad or Slipper. Drag horizontally to turn the model or use Rotate. Pause freezes the gestures so you can inspect the hands. In the lineup Ali stands in his reference pose for scale.

## Contents and scope

Mum and Dad each have a 15-bone skeleton with a three-second gesture sampled at 30 fps. The closing key at frame 90 repeats frame 0. For a continuous Blender loop play frames 0 through 89. The parents' PNGs are the turnaround sheets and texture sources. Expressions are painted. Fingers have individual shapes and follow the hand bone. Cloth details can stretch around profile seams.

Slipper.glb is a separate mesh with a layered sole, grip dots and a red strap. The toss, catch and Dad's remote are staged in viewer.js using the two hand positions. Props are separate from the parent animation clips. Contact is approximate during rotation. The viewer has no gameplay, chase AI or Android integration. Reduce the grip detail and texture sizes before mobile deployment.

## Rebuild from Art/Family

The editable .blend files include packed materials. Use Material Preview to inspect them. Running the following commands overwrites the generated models and viewer. Blender 4.3.2 and Node with npm were used. The existing Ali.glb and Three.js license must stay in the sibling Ali directory.

```sh
bash build_models.sh
blender -b --python-exit-code 1 -P validate.py
npm install --no-save three@0.160.0 esbuild@0.28.2
PATH="$PWD/node_modules/.bin:$PATH" python3 build.py
```

The check reimports the GLBs, verifies skins and textures, samples the poses and compares start and end vertices. Family-Motion.mp4 and Family-Render.png were captured from the viewer in Chromium. To inspect a precise frame, open Family.html#still and call window.pose(view, seconds, yawRadians) in the console. View indices 0 through 3 follow the tab order.
