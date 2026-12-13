# Play and art specification

## A 75-second first run

| Time | What happens | What the player learns |
|---|---|---|
| 0–5 s | Tap شروع. Ali nudges the ball into a pot. Mum reacts. The camera settles before input begins. | A short skippable setup explains the chase. |
| 5–15 s | Leave the pool behind. Five coins curve right past the pot. Left is also clear. | One sideways swipe changes lanes. |
| 15–25 s | Mum calls «صد بار گفتم تو خونه توپ‌بازی نکن!» A low blue slipper approaches across all lanes. | An upward chevron and rising sound teach jumping. |
| 25–36 s | A high pass follows on an empty stretch. Ali ducks his head automatically if grounded. | Resist the urge to jump. Sliding also works. |
| 36–47 s | Pick up a magnet. Pass a stack of books and a tea tray, then slide under laundry. | Coins bend toward Ali. A low clothesline has a different cue from a high slipper. |
| 47–60 s | A pillow absorbs one mistake. A bounce marker lands ahead of a second pulse. | Time the jump to the second beat. |
| 60–75 s | A football rolls across one path. Offer a coin detour and a final familiar throw, separated in time. | Finish the demo with a score card and immediate replay. |

The full game continues endlessly. The demo ends at a gate for timed comparison. Hold Dad for a later run in this tutorial. In regular play restore the existing first swap around 20 seconds plus the TV repair delay. A stumble spills cartoon feathers, followed by a family reaction and retry. Keep contact off screen.

## Input and readability

- Start at 8 m/s. Tune toward 14 m/s for parity trials. Reserve 20 m/s for isolated experiments. Use three 2.6 m lanes, 180 ms sideways ease, 120 ms input buffer, 850 ms jump with a 2.1 m apex, 700 ms slide. Down in air triggers fast fall. A fresh lateral swipe works in air. Pause clears pending gestures.
- Keep the original jump versus stay-low distinction. Show the parent's face in a small corner inset during windup. A low cue rises from the paving, a high cue draws a horizontal overhead band, and a bounce shows two numbered pulses. Pair shape with sound. Keep the chase camera facing forward.
- Begin with 1.25 s of warning and extend it for Omid. At 14 m/s ensure at least 17.5 m of readable approach plus obstacle depth. For a lane-specific throw, freeze the target lane at warning time. Award a near miss once per resolved hazard. Keep time dilation cosmetic in ranked runs.
- Author each segment with entry and exit lanes, hazard times and safe intervals. Simulate reachable states across adjacent segments at each speed, including lane transition, jump recovery, slide and a 250 ms response allowance. Reject a sequence if no ordinary Ali route survives without a pickup. Fall back to a clear stretch. Test high throws against forced jumps and double throws against landing recovery.

## Camera and composition

Start at 62° vertical FOV, 5 m back, 3 m high, pitched down 13°, lateral smoothing 140 ms. Tune against Ali's measured height. Put his feet near 87% screen height, his head near 62%. Keep all lanes visible at the first actionable obstacle. Limit sprint widening to 4°. Damp vertical motion and never rotate backward during input. Test 9:16 and 9:20 with display cutouts.

## Art and asset list

| Set | First playable build | Later production |
|---|---|---|
| Cast | Ali, Mum, rigged faces and hands, football, blue slide with red strap | Dad, six alternate kids, selectable cosmetics |
| Courtyard | Tiled pool, water, fish, fountain, brick arch, rug, laundry, tree, pots | Repairable interior with six visible changes |
| Alley | Gate transition, four interchangeable street sections, two end caps, three facades, metal gates, coolers, cables, plane trees, mountain skyline | Bazaar stalls, roofs, house rooms, park and neighborhood traffic |
| Obstacles | Pot, books, tea tray, football, hanging laundry | Vase, samovar, cat and variations |
| Chase | Low, high, bounce with warning decals | Twin, lane lock, parent swap and Dad patterns |
| Pickups | Rosette coin, magnet, shield pillow | Double coins, balloon, skate, word tiles, gifts and hunt tokens |
| Feedback | Dust, coin arc, shield feathers, swoosh, near miss | Repair reveal, rank, prize and character effects |

Ali wears #FF8A3D, #2E3A73 and #FF4D4D. Preserve his spiky dark hair. Use a single broad red strap #E53935 over a blue #3F70C8 sole. Mum wears a rose-pattern dress, apron and headscarf. Dad has a broad moustache and striped pajamas. Use the same materials on lineup, menu and gameplay models. Start with a 3.5–4 head silhouette for A. Keep turquoise doors and cream paving quiet behind reward gold #FFC928. Decorative plants sit above the curb. Only pots on paving collide.

Animate Ali's ball idle, glance, run, sprint, lean, takeoff, airborne pose, landing, slide, stumble and celebration. Match stride distance to speed. Mum's anticipation, spin, release and recovery share event markers with the warning system. Add blinking, cloth follow-through and a separate Dad gait later.

## Persian interface and audio

Use Vazirmatn with RTL shaping, Persian numerals and at least 48 dp controls. Keep the central 70% of the route free of overlays. Place pause at upper left, coins and score at upper right, active pickup timers just below. Show a short silent-mode caption above the runner without hiding the next decision. Never mirror physical swipe directions.

Home → شروع → chase → result → retry or home. Pause offers resume, audio and exit. Production adds profile, character and cosmetic selection, house, shop, daily tasks, word, leaderboard, rewards, revive and sharing. Persist independent music and sound toggles. Duck chase music under calls and restore it smoothly. Use the existing voice keys with subtitles until recordings are approved. Avoid consecutive repeated lines.
