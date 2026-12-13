# Flying Slipper · A+B trial

Open Flying-Slipper-3D-Play.html in a WebGL 2 browser. The file runs offline. On phones, download and open in a browser if the attachment viewer blocks scripts. Tap شروع. Swipe or press arrows to steer, jump or slide. Tap the street to jump. P or Escape pauses.

The course ends at 780 m. The geranium, books, tea, ball and laundry introduce movement. Stay grounded for high throws, jump over low throws and delay your jump for a bounce. Three hearts, a spare pillow and a timed magnet are available. Only a local best score is retained. The demo has no connection to live rankings or purchases.

## Code and assets

- From Preview run `python build.py` to rebuild the offline HTML two folders above this directory. The web preview uses Three.js r160 (MIT), existing Vazirmatn (OFL), game music and effects. No recorded voices were present. Use the original repository's rights for game content.
- For the browser smoke test install Playwright Python and Chromium. Run `CHROMIUM=/path/to/chromium python verify.py`. It drives inputs and simulates win and loss states. Timing is simulated and cannot establish device frame rate.
- Original mesh construction and joint movement are in game.js. Sixteen editable static GLB snapshots are in Unity3D/Assets/Resources. Vertex color carries the palette and the browser shader adds grain. The sky is drawn in the browser. The GLBs exclude browser lighting, text, animations, sky and effects.
- From Preview run `blender -b --python-exit-code 1 -P validate_models.py` to import and validate each mesh, then `blender -b -P animation.py` to regenerate the animated Blender cast scene at the top level. Select material preview and play the timeline. These are rigid joint animations, with no skin weights or facial rig.
- The MP4 uses a sequence of browser frames with cuts to two warnings, sampled at 12 fps, plus the original chase music. The offline HTML has subsequent adjustments to street recycling and tall displays.

## Unity handoff

Unity3D contains the assets and a trial C# component. It requires an editor setup. Create a Unity 6 URP project with glTFast prefab import, copy the Assets contents into it, enable legacy input or Both, add AlleyTrial to an empty scene object, keep a directional light, and use portrait Game view. Verify the GLB import mode produces GameObjects retaining vertex colors and named pivots. Check facing and joint axes before device testing.

The Unity code is an uncompiled experiment covering course movement, obstacle timing and pickups. Its HUD is diagnostic. The Persian UI, music, animated Mum, warning inset, effects, local best, pause and final visual pass currently live in the browser preview. No Android build, billing, account migration, character roster, Dad encounters, endless generator or performance validation is included. The Phase 1 plan describes future work.
