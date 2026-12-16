# Flying Slipper · 0.80.0

Flying Slipper uses Unity 6 URP and native C# for Android. The release workflow builds only this project.

## 0.80.0 · practice and daily competition

- 77. Start a first free run and follow the four Persian swipe prompts. Wrong directions repeat the prompt. Skipping and completing save a separate local flag. Returning players can replay from Settings → Help without spending an attempt.
- 78. Open مسابقه آنلاین from Daily or امروز in the competition panel. Sign in, refresh, then choose a ranked start or unlimited practice. Each accepted ranked start spends one of three entries until midnight Tehran time and replaces any previous ticket. Network interruptions can cost a start. The backend accepts one finish within 30 minutes on the same day. It replays accepted inputs at 60 Hz with six gates per section, three misses, 10 m/s and a 3,840 m limit. The board keeps best distance with public code as the tiebreaker. Replay validation cannot prove a human supplied the inputs.
- 79. Select any visible daily record or paste FD-day-code to race a server-generated ghost. Share opens the Android chooser and copies only the invitation code to the clipboard. The results retry is free practice. Local FS codes and weekly races remain separate.
- 80. The first 30 m each day gives two extra threads. Runs pay one, two or three threads at 30, 120 or 300 m. After five runs below 60 m that earn threads, reach 60 m to earn more. Pass stars continue normally. The two starter colors cost 8 and 13 threads. These are playtest values. No billing is involved.

For an isolated backend playtest apply Alembic revision 0005 and run the matching FastAPI branch. The client uses its existing configured service URL. A server without these routes cannot host the new competition. Local play remains available. No save reset is needed. A differently signed Android package may prevent an in-place upgrade. Keep the existing installation until signing compatibility is confirmed.

## 0.76.0 · courtyard stories and evasive movement

- 70. Compare the approved courtyard header, runner chip, play button and four dock positions on compact and tall displays. Two extra dark shortcuts retain the club and daily modes. Tap نمای سه‌بعدی in the wardrobe to check the equipped preview from both sides. The automated bounds checks cover six screen geometries. Use Checks/club_audit.sh on an authorized phone to verify the final rendering.
- 71–72. Direction changes transfer weight through the hips and shoulders. Landing reach and sliding leg extension blend into the existing rig. Orange and cyan markers indicate the two parents. On locked throws the danger panel shows all three lanes, with a bar under the destination lane. A late lateral swipe qualifies after 40 percent travel toward a clear lane. Ordinary height checks remain for unmarked challenge runs.
- 73–74. Check facial reactions, seams on the cap, headphone cups, bag label and visor ties. Open each episode for a live scene. Verify back and immediate play, including on the steady camera preset.
- 75–76. Check façade contact darkening, runner separation at dusk, rain shadow softness, ambient stereo and the distinct remote and slipper sounds. Dialogue uses approved takes only. Unrecorded cues have Persian subtitles. See assets/voice/README.md for the recording list.

## 0.69.0 · neighborhood club playtest

The courtyard opens باشگاه and چالش روز. Five stories, challenge codes, local best, a family album, trail colors and season tiers work offline. The paid lane is an explicitly free preview. The optional reward is an in-app feature demo. Neither has a payment or ad provider. Club inventory is local to this install and excluded from account snapshots. Do not remove an existing install to replace a mismatched signer.

Use Checks/club_audit.sh on a dedicated Android phone for visual evidence. See CLUB.md for the experiment and remaining release gates.

## 0.59.2 · native menu redesign

ChaseSetup bakes the five runner portraits, gradients and sunburst into a 1536 × 512 atlas in the Unity editor. The player supplies the interactive controls, live prices and rewards. Check a fresh profile and an existing save on compact and tall Android screens before rollout.

## 0.59.1 · courtyard and family playtest

The native courtyard follows the equipped runner. The profile button opens progress, mastery, stamps, records and chests. Settings includes a Persian gesture guide. Preview locked runners in the live dressing room. Purchases require confirmation. Test returning from pause, cancelling purchases, local practice while offline, and a normal run after a wardrobe change.

In free runs the floor indicator commits before the jump or stay cue. A low throw can be jumped and a high one passes over a grounded runner. Step into an unmarked lane to dodge. Paired throws share their height. Practice, ranked and festival runs retain their original height checks. The right thumb activates the character skill outside the swipe area.

The five families share the three animation rigs. Alternate runners have baked silhouettes, expressions and individual movement accents. Each column of ParentsRoster.jpg is a family, with two pairs of expression rows. Verify wardrobe and chase on the device. These are playtest packages and use temporary signing unless private credentials are configured.

## 0.59.0 · phase 59

- The coin pool prewarms 24 views and grows on demand. Rigid street meshes release CPU buffers. Sustained frame pressure reduces shadows, rain density and render scale at either 30 or 60 FPS. Landing rebound fades during rolls and capture.
- Local statistics now respect the selected frame target. Enable them before running `bash Checks/performance.sh 1200` on a dedicated device with ANDROID_SERIAL set. Play continuously. Each complete five-second window reports the 95th percentile in milliseconds (rounded up, capped at 500). Compare sampled duration with session length because logcat can rotate. Battery temperature uses tenths of a degree Celsius. Test unplugged for drain. See BETA.md for the upgrade smoke test.
- The package and save keys are unchanged. Season saves now include a second copy to recover from malformed JSON in the primary entry. Both live in PlayerPrefs and are lost on uninstall. Invalid local ghost JSON falls back to practice.
- For persistent test signing provision the four secrets in BETA.md, then set the GitHub Actions variable REQUIRE_PINNED_SIGNER=true to block temporary signing. Compare the public certificate fingerprint in each prerelease before upgrading.

## 0.58.0 · phases 50–58

- **50–51.** Check face relief, hair highlights, cuffs, hands and shoes in the courtyard. During play look for shoulder anticipation, landings, stagger recovery and a windup through the parents’ hips. The family uses the original atlases and skeletons. A dedicated shadow pass replaces the borrowed Lit pass.
- **52–53.** Check the brass rooftop borders, convoy decks, classic roof rack, cart fruit, mirrors, flower pots, hazard lights and pickup motion. Geometry is decorative. Original hit volumes remain in use for lane hazards.
- **54–55.** Inspect the embossed menu panels, courtyard camera arrival, wardrobe closeup and mission progress. Settings offers shorter swipes and a steadier camera. The last 160 ms of a shortcut accept a buffered turn. Horizontal dodge clearance increases slightly at speed.
- **56.** Tar and tombak are synthesized instrumental layers. Action prompts lower the other layers. Recorded family lines still need approved performances. Drop mono 0.2–2.3 second OGG files under assets/voice with stems Wait, Remote, Quick, Close, Shoes, Pause, Dinner or Breath. A second take uses the suffix -2. Missing slots use prior synthetic audio. Dialogue defaults off until a complete set exists.
- **57.** Look for Kashan at 576 m and Yazd at 704 m. Both repeat every 768 m. Collect each large district coin for a weekly chest. New night lighting and rose petals accompany the tour.
- **58.** Pick up 36 regular coins (30 at mastery three) to charge the top-centre skill. Tap بزن after the starter power ends. Charge is separate from wallet spending and pickup upgrades. No signature ability in festival or ranked races. Win on three festival days in a Tehran week to earn two extra chests.

## 0.49.0 · phases 45–49

- **45.** In ordinary runs the parents predict lane changes and mark their aim 0.72 seconds before impact. Move away after lock, jump low shots or stay down for high ones. Coordinated throws share a height. Ranked replays keep their old simulation.
- **46.** In the marked outside lane, swipe outward again 4–12 m into a block. Jump the gap between platforms or moving vans. A clean crossing bypasses the middle hazard row and pays eight wallet coins and 250 points. The alternate path rejoins at 37 m.
- **47.** Original reed phrases, weather, passing throws and directional impacts use the existing independent audio switches. The optional human recordings are still missing. Existing synthetic lines remain opt-in.
- **48.** Check the collection tab with each runner. Gather 80 coins, cover 450 m, clear 20 hazards, chain 15 coins in one run or use three shortcuts respectively. Unlock a star jersey and gold sole per runner. Earn a chest every seventh consecutive claim. The existing weekly competition now grants local milestone boxes after server acceptance at 100, 250 and 500 m. Local rewards are for testing and are not authoritative currency.
- **49.** Settings switches between 60 and battery-saving 30 fps. Memory warnings lower graphics for the session and defer unloading to a pause or the menu. CI limits the signed APK to 65 MiB. For device checks, put adb, aapt and apksigner on PATH, set ANDROID_SERIAL and run `bash Checks/device.sh Builds/Flying-Slipper-0.49.0.apk`. Test saves across same-signer upgrades on a dedicated device. Measure sustained gameplay and battery separately. Temporary debug signing cannot guarantee updates. Keep signing material outside the repository.

## 0.44.0 · phases 40–44

- **40.** The editor derives four separate skinned mesh assets from Ali's original authored topology. All five share the existing bones and seven expression channels. Inspect hair, face and uniform from both sides in the wardrobe captures.
- **41.** Ground swipes roll over the shoulder. Diving out of a jump or wearing skates keeps the slide. Look for landing compression, reach and counter-swing during the first two blocks. These are visual changes only.
- **42.** Rain develops on the roofs, crosses the garden and clears on the avenue. Check the book stalls and walkers beyond the curb. Their meshes have no gameplay colliders.
- **43.** Tap the runner name for the portrait picker or the storefront for coin upgrades. Check the settings switches and XP bar after relaunch. Prizes.png is original generated icon art for the power, retry and home controls.
- **44.** Check jersey details and rain reflections on medium or high. High quality uses two shadow cascades. Low quality skips wet reflection samples and reduces particle and pedestrian counts.
- Build and verify with the existing Unity Android workflow. Compare real devices for control timing, frame pacing, portrait safe areas, memory after trying every runner, and menu clipping. The editor camera captures omit the immediate-mode UI.

## 0.39.2 · art and gameplay follow-up to phases 29–32

- Start from the illustrated courtyard. The level badge opens mastery. The shirt opens the roster. Select a runner and the original swatch for their signature look. All five share the original rig. Arash, Nima, Kian and Sam have separate faces and proportion shapes. Parent faces use a new expression overlay on the original turnarounds.
- Ordinary runs start with a five-second perk. Ali gets magnet, Arash skates, Nima cushion, Kian star, Sam football. Protection can be consumed early. These grants do not increase pickup counts. Ranked, ghost and festival challenges exclude them.
- Ordinary and festival speed starts at 9.6 m/s and approaches 15.5 m/s before boosts. Ghost races retain their recorded pace. Compare at 0, 100 and 400 m.
- Rising notes and upward chevrons signal jump. Two wooden taps and parallel lines mean stay on the ground. Falling notes and downward chevrons signal slide. Swipe as the badge pulses. Lane obstacles still require steering.
- Settings now separate guide, ambience, effects, synthetic speech (off by default), music and vibration. Check each after relaunch. Check the foyer, panel navigation, touch targets, first-launch cinematic and audio balance on a device. Editor review captures omit IMGUI.
- Original illustrated title, icons and expression sheet in Art/UI were generated for this game. The build stages them without changing Ali's original paint.

## 0.39.0 playtest

- باشگاه → نشان‌ها → مهارت و مجموعه محله ها shows five independent mastery tracks. Each finished run adds one point per four metres, one per coin and three per clear. Unlock a longer combo window at 120, a stronger magnet at 400 and earlier jump buffering at 900. These perks apply only to ordinary runs. Each tier and each of the four medals awards a chest once. Collect the pulsing coin at 50 m in each district for a stamp. The other medals require a 24-coin chain, a wall clear and two feints in one run.
- باشگاه → رقابت shows your personal weekly and all-time ranks when returned by the server. Select a weekly or friend score for a live gap to the recorded ghost. Rematches are unticketed practice. Manage followed codes under دوستان → فهرست. Two players following each other see a mutual indicator. Existing cloud snapshots can be restored without mastery fields.
- محله in competition shows the weekly totals of the five best eligible runners per team. Teams are Darband, Lalehzar and Bazaar, assigned by random public code without location access. Saturday rollover follows the weekly board. Deploy the matching server router for ranks, mutual follows, removal, truck validation and standings. No schema changes are required.
- باشگاه → جشنواره uses the device clock in Tehran time. Collect 50 coins during Farvardin 1–13, chain 36 coins during Azar 24–30, or clear nine obstacles in tabular Hijri month nine. Solar events take precedence on overlapping days. The tabular Ramadan window can differ from local observance. The daily prize is 40 coins and a chest during celebrations plus a permanent souvenir for each theme. Regular days retain the 25-coin prize and chest. Event progress stays local unless the player explicitly syncs a save.

## 0.36.0 playtest

- With the parents close, swipe right then left about a quarter second apart. Mum predicts the first lane, Dad overcommits longer. A successful feint shortens an active visit by 0.45 seconds and has a 2.6-second cooldown. Distance, hit rules and the three hearts stay unchanged.
- Watch the parents at the first flowerpots. They now read the street at their own positions. After 160 metres the chases gradually lengthen and the time between visits shortens. Late relays include a verbal handoff.
- Listen on stereo headphones for the two sets of footsteps, rubber skid, remote click, bazaar bell, the truck at 126 m and tiled walls at 151 m. The third synchronized 16-second music layer responds to chases, combos, focus and wall runs. Check each sound preference independently on Android.
- The eight parent calls are still synthetic until approved recordings are supplied. See Recording replacements below. Use the same casing for optional second takes such as Wait-2.ogg. The editor checks mono channels and duration.

## 0.34.1 playtest

- Chain two lane changes to carry speed, reverse mid-turn to brake, or draw an L to jump or dive without lifting your finger.
- At 126 m the blue truck occupies the middle lane. Swipe down around 123 m or switch lanes before the wheels. Stay in the chosen lane until the rear wheels clear.
- Jump the first roof gap at 149 m. From 151–157 m swipe outward again from an outer lane to run along the turquoise wall. Pass the obstacles on the wall for 100 points. Jump toward the middle at the gold diamonds around 160.5 m, let Ali land automatically, or swipe down for a rapid drop. The ordinary bridge route still works.
- Truck and wall opportunities repeat every 192 m. See BETA.md before upgrading a temporary-signed build.

## 0.28.0 playtest

- Tap باشگاه then جشنواره and شروع چالش for the power-free festival. A daily seed follows Tehran midnight. Darband opens with tea platforms, a canal and fruit crates. Lalehzar follows at 64 metres with cinema marquees and reflective drums. In regular play the two areas appear at 384 and 448 metres. The three-lane course keeps the same rooftop positions.
- Spring requires 35 coins, summer 140 metres, autumn six clears and winter a chain of 45 coins. Complete the objective during one run. On the result screen a successful attempt grants 25 coins and one chest once per Tehran day. Attempts ending on another day do not claim yesterday's reward.
- Tap the storefront for Kian with headphones and Sam with a visor. These share the original character rig. Kian is available immediately and Sam unlocks at level four. Sarv and Shab jerseys cost 150 and 180 gameplay coins. Existing purchases retain their original indices.
- Check the enamel title, responsive buttons, hearts, coin animation, club progress, chest reward and result panel on a phone. The off-screen camera replay excludes the IMGUI overlay. Signing and upgrade precautions are in BETA.md.

## 0.26.0 playtest

Tap شروع for the courtyard opening. Tap again to skip it. The scene plays once per session on an ordinary start. Retries and ghost races go straight to gameplay. Try reversing a long swipe with a short flick, jumping across a ramp and ducking straight out of a jump. Long presses no longer count as taps.

Family speech follows the speaker across the stereo field and picks up a short echo inside the bazaar. The included fallback calls are synthesized. To use authorized actors, add the Ogg takes listed under Phase 18. Optional second takes such as Wait-2.ogg alternate with the first recording. Recordings play at their original pitch. No voice service or microphone access is needed.

## 0.24.1 playtest

- Watch Ali accelerate, jump and switch lanes. The hips settle on the supporting foot, the opposite arm drives forward, and the fingers loosen during flight. Hair and fabric react separately to impacts. Mum and Dad use different arm flexion and head movement. Their throwing hands stay attached to the original props.
- Inspect the folded woven panels, striped market stalls, tiled parapets and rooftop cooler vents. Continue through the orchard and avenue to check fruit trees, window boxes, balconies and traffic reflections. Compare medium and low graphics to check the optional material effects.
- The editor replays a seeded route for the review artifact. These are off-screen renders without the Persian HUD. Confirm frame pacing, finger poses and lighting on a physical Android phone before release. See [beta instructions](BETA.md) for signing and install precautions.

## Phases 19 and 20 playtest

Tap باشگاه in the courtyard. Daily gifts follow Tehran midnight. Complete runs to accumulate XP, coins, distance and obstacle clears. Claim the three daily objectives and login gift for a box. A level or milestone also earns a box. The seasonal track rotates every quarter, starting around March 21. A box unlocks one missing slipper colour and five coins. After completing the collection each box gives 10–25 coins. Select a colour for the courtyard slipper and Mum’s throws. Nima unlocks at level three as a red-cap variant of the existing rig.

Under رقابت, select مسابقه با رکورد خودم twice, finishing a run each time. The second run replays the best trace on the same course. Ghosts fade out of the way when overlapping. The local race and all progression work without signing in.

### Optional online competition

The existing API host is https://flyingslippers.liara.run. The new /v1/chase routes require the matching server revision and migration 0004. A GitHub Android release does not deploy the API. Test on a staging database before rollout. Keep production credentials outside the repository. The server start script runs alembic upgrade head. To test offline from server, install requirements-dev.txt and use python -m pytest.

Choose a username starting with a Latin letter, 3–16 letters, numbers or underscores, and a 6–64 character password. Credentials are sent over HTTPS only on explicit sign-up or sign-in. Session tokens stay in memory. Signing out leaves on-device progress in place. Account saves and restores are explicit, confirmed snapshots with stale-write protection. These saves are separate from legacy game data. Local ghost recordings stay on the device.

Weekly runs use a common Saturday Tehran seed and disable boosts. Only starting a ranked run submits gameplay samples to the server. Other players can see the public player code, ranked distance and weekly ghost. Follow another code to compare weekly scores, then tap their row to challenge their recorded run. Global and weekly lists show the top ten. Traces sample five times per second, with a 40-minute limit. Distance uses the last sample, rounded down to metres. Server tickets are single-use. Time, speed and missed-gate checks are basic plausibility filters, not authoritative physics. Keep prizes non-monetary. Failed uploads require another ranked run.

## Phase 18 playtest

- In تنظیمات, toggle موسیقی, گفتگو and صداها independently. Teal means enabled. Restart to verify the choices persist.
- Koocheh is an original 16-second six-eight loop with plucked strings, an inflected second scale degree and a separate percussion part. Both parts start on the same DSP clock. Listen for the percussion rising during pursuit and dropping during a close call. Speech lowers the backing tracks.
- Compare the alley, bazaar, wooden roof crossings, garden and avenue. Check the step rhythm during a sprint and the absence of footfalls during jumps, slides and balloon flight. Test pause, resume, return home and retry.
- The editor renders the score and stylized effects to local WAV files at build time. The runner's laughter, effort and breathing are synthesized. All eight parent lines currently use offline synthetic Persian speech. The voice mix varies emphasis, pitch, volume and stereo position with the event. Arash avoids dialogue that calls Ali by name.

### Recording replacements

For a natural performance, the Unity build accepts individual authorized Ogg takes in assets/voice, from 0.2 to 2.3 seconds. Keep them mono, trim leading silence and aim for 1.5 seconds or less. Rebuild after replacing any subset. Unreplaced lines use the existing assets/sfx/family Ogg files.

| File | Actor | Line |
|---|---|---|
| Wait.ogg | Mum | علی! وایسا ببینم! |
| Remote.ogg | Dad | علی! کنترل کو؟ |
| Quick.ogg | Mum | ای شیطون! |
| Close.ogg | Dad | آخ! نزدیک بود! |
| Shoes.ogg | Mum | دمپاییم کو؟ |
| Pause.ogg | Dad | بزن رو توقف! |
| Dinner.ogg | Mum | علی! شام سرد شد! |
| Breath.ogg | Dad | وای! نفس ندارم! |

## Phase 17 playtest

- Tap the striped storefront to preview علی or آرش in the courtyard. Arash shares the base rig with Ali and adds a cap and darker hair. Both runners are free and have identical movement and collisions. Back discards a preview. Select or buy to apply it.
- The orange shirt is free. The four additional shirts cost 30, 60, 90 and 120 collected coins. Open ارتقا for all seven power-ups. Each next level costs 45 or 90 coins, or earn it through normal pickup progress. Purchases use only local gameplay coins.
- The trophy shows the best score and levels. Check the Persian numerals, new record result, coin count, pause controls and restart. Try cancelling purchases and restarting the app. Score bonuses do not multiply wallet deposits.
- Check on short and tall portrait displays. Settings and purchases use local PlayerPrefs. Uninstalling the playtest removes them.

## Phase 16 playtest

The six sections form a continuous 384 m loop. Check the first crossing of each boundary with and without skates. The skyline, sunlight, shadows and haze change with distance, reaching night at 192 m and daylight again at 384 m.

| Distance | Look for |
|---|---|
| 0–64 m | The original Tehran alley and tilework |
| 64–128 m | Grand Bazaar inspired vaults, spice stalls, woven patterns and lanterns |
| 128–192 m | Connected terraces and windcatchers at dusk |
| 192–256 m | Garden path between cypresses, roses, lamps and water channels |
| 256–320 m | Avenue with five approaching cars on separated side roads |
| 320–384 m | Footbridges on the return to the alley |

Only vehicles in the three running lanes are hazards. The side roads use separate copies of the Paykan and Pride meshes. The section pool reuses scenery without loading a new scene. Test the view from the balloon, especially approaching bazaar arches, and check performance on a phone.

## Phase 15 playtest

- Follow the first 64 m of coins. Base speed starts at 7.6 m/s and approaches 14.2 m/s. Skates ease in and out. Check the lens change during acceleration and the short rebound after landing.
- Swipe sideways in midair, change direction without lifting, or queue another jump in the final 170 ms. A held direction should move one lane. Try narrow passes around bikes and cars.
- The score value per coin increases at 6, 12 and 18 consecutive pickups. The timer under the multiplier gives 1.42 seconds to continue. Taking damage breaks the chain. The star doubles the resulting score while the wallet still counts individual coins.
- The first market sections teach single-lane changes. Later sections mix crossings with more repeated jumps. The route checks steer through 48 sections for each of 64 seeds with powers both on and off.

## Phase 14 playtest

- **14A** Run straight, then inspect the first roof ramps at 131–138 m and 174–182 m. The ankle targets use separate heel and toe offsets, and the knees solve toward a forward pole without scaling the bones.
- **14B** Watch the lead wrist, shoulder follow-through and staggered finger extension. The balloon hand stays closed on its line.
- **14C** Try an ordinary jump, a downward swipe in midair, a feet-first slide under the first clothesline, and a jump out of a slide. Ali chooses the lead leg at takeoff and compresses on landing.
- **14D** Reverse lane direction quickly. Pelvis, shoulders and head respond at different rates.
- **14E** Ali checks behind him near the start and after near misses. A hit interrupts the glance and blends impact into a recovery stride.
- **14F** Mum and Dad retain separate chase speeds, fatigue and gestures. Compare their footwork, torso bank and hand follow-through on throws. The slipper and remote keep the original hand attachments.

Motion is presentation-only. Existing scoring, timings, pursuit rules and hit detection are unchanged. The checks sample gait targets at five speeds and replay inputs at four frame rates. The Unity Android build additionally poses each rig 120 times and reports the maximum difference between requested and solved ankle reach. Check sole clearance and animation blending visually on a device.

## Phase 13 playtest

- **13A** Look at Ali on the courtyard screen, then at his hair, shirt hem and joggers in motion. The portrait uses the original PNG and seven mesh deformation channels. A close shave makes him glance towards the pursuit.
- **13B** Mum and Dad move their jaws to the audio level, gesture with their free arm and show exertion. Speech uses amplitude, without phoneme tracking.
- **13C** Inspect enamel gate panels, patterned brick lintels, lanterns, striped awnings and geraniums. The details move with each house when the street recycles.
- **13D** Compare Low with Medium or High. The two higher presets use soft shadows, animated foliage shade, skyline reflections and neutral tone mapping. Ambient occlusion uses analytic contact patches and wall shading. Reflections sample the Tehran skyline.
- **13E** Check the Paykan roof rack and rolled rug, Pride roof light, scales on the fruit cart, moving headlamps, warning lights and all seven pickup effects.
- **13F** Check lateral turns, landing dust, drifting leaves, boost streaks, roof transitions and camera response after a near miss. Pausing should freeze the chase effects.

The build validates the three skinned characters and original texture. On a device, check the courtyard and the first 192 metres including the roof block. Measure frame rate and thermal behavior separately on the target phone.

## First run

1. Clone the full feature/flying-slipper-3d branch. Keep Art, assets and Unity3D together.
2. Open Unity3D in Unity Hub with 6000.0.62f1 and allow package resolution. The manifest selects URP 17.0.4. Use the classic Input Manager or Both for Active Input Handling.
3. On a clean first launch, the editor setup creates Assets/Generated/Chase.unity and the URP assets. If the scene is absent, use Flying Slipper → Prepare Phase 44. Running that command regenerates the scene and stages assets again. Make scene edits in a copy.
4. Choose portrait 9:19.5 in Game view, press Play and select شروع. Use arrows, Space, taps or swipes. P pauses. Change the vibration toggle at the menu or during pause.

The startup script loads the existing GLBs, including the compressed model exports, from this checkout. The editor stages the original Art/Ali/AliPaint.png as AliAtlas.bytes. The native loader decodes the original 1774 × 887 PNG directly and binds it to the character material. The Android build checks both material binding and packed asset inclusion. The editor stages meshes, sound effects, music, font and skyline as local Resources. The static Persian labels use pre-shaped presentation forms for IMGUI. The original AlleyTrial component is retained separately and is not placed in the generated chase scene.

## Native Android playtest

Install Android Build Support with the Android SDK, NDK and OpenJDK modules in Unity Hub. Switch the active build profile to Android. Use Flying Slipper → Build Android playtest. This targets ARM64 with IL2CPP, minimum API 26 and package ir.flyingslipper.urp.playtest. The previous Android and Flutter apps have separate identities. For an activated editor in batch mode, run from Unity3D with UNITY pointing to its executable.

```sh
"$UNITY" -batchmode -quit -projectPath "$PWD" -buildTarget Android -executeMethod ChaseSetup.Android -logFile -
```

The expected output is Builds/Flying-Slipper-0.80.0.apk. The project does not include signing credentials.

On Linux, run `bash build-android.sh` from Unity3D with UNITY set as above. The wrapper checks the APK archive, ARM64 Unity and IL2CPP libraries, signature, package and version before recording a SHA-256 checksum. Set ANDROID_SDK_ROOT or BUILD_TOOLS if the SDK is installed separately. The script keeps a prior local build with the .previous suffix. Keep the same Android debug keystore across builds for in-place updates.

## Phase 9A and 9B

The Android player targets 60 FPS. Change quality at the menu or while paused. An explicit choice overrides the memory-based default on subsequent starts. The editor generates these URP assets during Prepare Phase 44.

| Preset | Render scale | MSAA | Main shadow map | Distance |
|---|---|---|---|---|
| Low | 72% | Off | 512 hard | 13 m |
| Medium | 90% | 2× | 1024 soft | 22 m |
| High | 100% | 4× | 2048 soft | 32 m |

CharacterMotion uses the original face UVs to build eyelid, brow, smile and secondary motion blend shapes at load time. Ali's finger joints ease toward the bind pose in jumps and reactions. Hair and fabric masks drive the Street shader. Recheck the coordinate masks if the source atlases change. The original source GLBs are unchanged.

For device acceptance, check the family in the menu and capture close-up, check grip through throws, change presets during pause and restart the app. Profile frame times during the opening pursuit, a clear stretch, and capture on each preset. Keep the Phase 8 playtest available for comparison.

## Phases 9C, 9D and 9E

Prepare Phase 44 stages the football, creates the camera and saves the warm afternoon volume. Regenerate an earlier scene before using it. In the courtyard, شروع starts the chase, تنظیمات changes graphics and vibration, and رکورد shows the local best score. خانه returns from pause or the results screen. The warm transition covers the switch between the courtyard pose and the first running frame.

The three pooled 64 m sections rearrange the original eight house fronts per side. The first stretch keeps its approved order. Different arrangements reuse the same brickwork, turquoise doors, window boxes, coolers, cables and skyline. Trees and hanging fabric move on separate pivots. Low quality shortens the drawing distance, shows one laundry line per block and skips the HDR volume. Medium and High add bloom, grading and a soft vignette. The shader adds ground contact shading, sprint edge shading, tile highlights and rippling water.

For visual QA, compare the football contact, animated goldfish, title and buttons on 9:16 and 9:20 screens. Test settings, best score, start, pause, home and replay. Check the first block boundary at 64 m, the two side lanes and changes between presets.

## Motion and balance

The runner uses a 130 ms single-lane transition, steerable jumps with an 800 ms flight, a 120 ms landing input window, a fast downward drop and a 780 ms feet-first slide. A two-bone solver follows each foot through heel contact, push-off and recovery. The camera smooths lateral movement and follows part of the jump height. Speed grows from 7.6 to 12.7 m/s. Each near miss adds 15 points. Vibration uses Android system touch feedback and respects device settings.

## Phase 10 market and rooftops

Follow the coins through the familiar first 64 m. The market introduces parked Paykan and Pride cars, approaching motorcycles and bicycles, vendors, fruit carts and construction barriers. Change lanes around traffic and slide under laundry and carpets. Every third section takes all three lanes up a ramp. Jump before the first roof edge at 148 m and clear the two-metre gap. A missed crossing costs a hit and the run can continue on the far side if Ali has hearts left.

Use `new Run(seed)` to reproduce a layout. The route checks steer through 18 sections per seed across 64 seeds and test failures separately. For a device playtest, check moving wheel alignment, visibility of the far roof edge and camera motion on both slopes. [Market prop preview](Phase10-Market.jpg) shows the generated geometry rendered separately in Blender with studio lighting.

## Phase 11 power-ups

Follow the opening coin lane through the first pair of obstacles. A pickup appears 13.6 m into each 64 m section. Its type rotates through all seven powers from a seeded starting point. Steer into it to activate. Active powers can overlap and have separate Persian countdowns and bars. Pause freezes them. New runs start without active effects.

| Pickup | Base duration | Effect |
| --- | --- | --- |
| Magnet | 8 s | Pull coins from all lanes within 5 m, increasing to 7 m |
| Balloon | 4 s | Steer over hazards, collect coins in your lane and land with 0.95 s protection |
| Persian cushion | 12 s | Absorb one unprotected hit |
| Roller skates | 5 s | Increase speed by 18%, rising to 22% |
| Golden slipper | 6 s | Prevent damage without spending a cushion |
| Star | 9 s | Double newly earned points, keeping the coin count unchanged |
| Football | 6 s | Automatically kick to clear pots, carts, barriers and parked cars for 40 points each |

The رکورد panel shows progress for each power. The third and eighth collections unlock levels two and three, extending base duration by 25% and 50% respectively. Counts are local to the device. Check persistence after a restart, HUD legibility with overlapping powers, skate alignment, balloon clearance and camera movement on a device.

## Phase 12 family chase

Mum follows lane changes quickly and sprints with the slipper. Dad carries the remote and keeps up longer. Each has a separate stride, energy reserve and recovery period. Run cleanly for five seconds to leave both behind. After the opening block, occasional solo visits and relay chases can bring them back. A stumble also draws them closer. Encounters leave the lane layout and collision rules intact.

An unprotected close call briefly slows simulation to 45% over a 380 ms effect with a three-second cooldown. Pause freezes this clock. On capture, look for the misplaced slipper, Dad freezing Ali with the remote or the family's dinner celebration.

The eight Iranian Persian reactions in `assets/sfx/family` are offline neural speech. Piper fa_IR-amir-medium and fa_IR-ganji-medium were used with custom phonemes, prosody, Praat pitch and formant changes and loudness normalization. The voices remain synthetic. Source model cards are at https://huggingface.co/rhasspy/piper-voices/tree/main/fa/fa_IR. Put approved mono Ogg takes under the same names in assets/voice and rerun Flying Slipper → Prepare Phase 44. Check the mix with music, captions, arm poses, slipper placement and chase camera on Android. The رکورد screen and upgrade progress remain available.

## Checks and limitations

Run `dotnet run --project Checks` from Unity3D with the .NET 8 SDK. These checks cover gameplay and asset decoding independently of the editor. They verify 30 sections at four update rates, landing input, drop, midair steering, pause, loss, near misses, mesh indices, animation data and rig inputs.

The editor import, URP shader, Android build, on-device performance, haptics and visual quality still require a Unity pass. Compare running contact in the side lanes, shoulder and knee poses, parent grip and throw timing, rug clearance, skyline alignment and camera comfort on a phone. The scene uses a first-pass HUD, reordered alley sections and parents who chase Ali, fall behind after a clean start and return after a stumble. The earlier picture-in-picture warning is currently a text cue. Review the initial loading time and memory use of the runtime mesh reader before production.

## GitHub playtests

Push changes under Unity3D, Art, assets or the Android workflow to the feature/flying-slipper-3d branch. The workflow runs gameplay and model checks, then invokes ChaseSetup.Android. Configure UNITY_EMAIL, UNITY_PASSWORD and either UNITY_LICENSE (the activated Personal .ulf contents) or UNITY_SERIAL (Pro) under repository Actions secrets. Never commit credentials. After fixing secrets, re-run the failed jobs on the latest commit.

The build job checks ARM64 Unity and IL2CPP libraries, APK signature, alignment, package and version. A separate release job publishes the APK and SHA-256 as a GitHub prerelease tagged with the run ID and attempt. See BETA.md for signing requirements and safe upgrades.

## Native set dressing

Market0 through Market2 contain gzip-compressed batches of six models each. Each batch starts with a byte count. Each model starts with a BinaryReader string and byte part count. Each part stores a rolling flag, XYZ float pivot, byte material index, int32 vertex count, packed vertices, int32 index count and uint16 triangle indices, all little endian. Each vertex stores XYZ and UV as signed fixed point with 4096 units per metre or UV unit, signed normal bytes scaled by 127 and linear RGB bytes, in position, normal, UV, RGB order. Materials 0 and 1 are matte and glossy. Materials 2 through 6 use the Weave PNGs. Run python3 Checks/check_market.py after asset changes.
