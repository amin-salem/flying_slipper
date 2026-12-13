# Flying Slipper · Phase 7

This Unity 6 URP prototype ports the endless chase to native C#. The earlier offline APK remains under Chase/android-test at the repository root. It runs the WebView version.

## First run

1. Clone the full feature/flying-slipper-3d branch. Keep Art, assets and Unity3D together.
2. Open Unity3D in Unity Hub with 6000.0.62f1 and allow package resolution. The manifest selects URP 17.0.4. Use the classic Input Manager or Both for Active Input Handling.
3. On a clean first launch, the editor setup creates Assets/Generated/Chase.unity and the URP assets. If the scene is absent, use Flying Slipper → Prepare Phase 7. Running that command regenerates the scene and stages assets again. Make scene edits in a copy.
4. Choose portrait 9:19.5 in Game view, press Play and select شروع. Use arrows, Space, taps or swipes. P pauses. Change the vibration toggle at the menu or during pause.

The startup script loads the existing GLBs, including the compressed model exports, from this checkout. AliPaint.png is a PNG encoding of the approved WebP turnaround for the native texture loader. The editor stages meshes, sound effects, music, font and skyline as local Resources. The static Persian labels use pre-shaped presentation forms for IMGUI. The original AlleyTrial component is retained separately and is not placed in the generated chase scene.

## Development APK

Install Android Build Support with the Android SDK, NDK and OpenJDK modules in Unity Hub. Switch the active build profile to Android. Use Flying Slipper → Build Android playtest. This targets ARM64 with IL2CPP, minimum API 26 and package ir.flyingslipper.urp.playtest. The previous Android and Flutter apps have separate identities. For an activated editor in batch mode, run from Unity3D with UNITY pointing to its executable.

```sh
"$UNITY" -batchmode -quit -projectPath "$PWD" -buildTarget Android -executeMethod ChaseSetup.Android -logFile -
```

The expected output is Builds/Slipper-Phase7.apk. The project does not include signing credentials.

## Motion and balance

The runner uses a 160 ms lane transition, steerable jumps with an 800 ms flight, a 120 ms landing input window, a fast downward drop and a 780 ms slide. A bounded two-bone correction shortens foot drift during stance. The camera smooths lateral movement and follows part of the jump height. Speed grows from 7.6 to 11.5 m/s. Each near miss adds 15 points. Vibration uses Android system touch feedback and respects device settings.

## Checks and limitations

Run `dotnet run --project Checks` from Unity3D with the .NET 8 SDK. These checks cover gameplay and asset decoding independently of the editor. They verify 30 sections at four update rates, landing input, drop, midair steering, pause, loss, near misses, mesh indices, animation data and rig inputs.

The editor import, URP shader, Android build, on-device performance, haptics and visual quality still require a Unity pass. Compare running contact in the side lanes, shoulder and knee poses, parent grip and throw timing, rug clearance, skyline alignment and camera comfort on a phone. The scene uses a first-pass HUD, one repeated alley and parents who chase Ali, fall behind after a clean start and return after a stumble. The earlier picture-in-picture warning is currently a text cue. Review the initial loading time and memory use of the runtime mesh reader before production.
