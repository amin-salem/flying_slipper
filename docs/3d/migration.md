# Migration and performance plan

## Feature inventory at 9a9f8a6

The Flutter app draws its world in Dart. Keep the 2D game runnable and port behavior through tests. Existing art functions are references for shape and movement. They contain no skinned 3D meshes.

| Source under lib/ | Existing behavior | 3D destination |
|---|---|---|
| game/world.dart, game/game_painter.dart | Tutorial, room changes, anger ramp, parent swaps, ground and aerial timing, close calls, scoring | Fixed-step simulation with an independent Unity view. Replace side scrolling with forward motion, three lanes and slide. Preserve high, low, bounce, twin, Dad's high and low cues and remote. |
| game/characters.dart | Seven kids with individual abilities | Stable IDs, shared child rig, separate silhouettes and ability data |
| game/cosmetics.dart | Seven slipper and five belt skins | Retain IDs, ownership and equipped state. Use material variants. |
| game/house_decor.dart, room_decor.dart, screens/house_screen.dart | Staged repairs and home decor | Courtyard hub with interior repair views |
| screens/game_screen.dart | Pause, revive, double rewards, committed coins, mission deltas, sharing | Explicit run states and one settlement per run. Resume without double counting. |
| services/missions.dart | Best run, total distance, coins, near misses, slippers, belts, games, jumps | Feed all eight counters from one event stream. Preserve three daily slots. |
| services/save_data.dart, screens/rewards.dart | Coins, best distance and score, XP and rank, pillows, grandma clear, piggy bank, wheel, boxes, prize machine, seven-day login, weekly hunt, daily word, starter offer, VIP and upgrades | Versioned profile DTO, server clock offset, separate local settings. Preserve collected letters, claim flags, duplicates and upgrade levels. |
| screens/home_screen.dart, shop_screen.dart, services/share_card.dart | Menu, roster, cosmetics, store and results card | RTL menu, selection, inventory and native share flow |
| screens/account_screen.dart, online_screens.dart, services/api.dart | Guest, nickname, phone OTP, email and password, transfer, config, cloud sync, inbox, referrals, run sessions, rankings and analytics | Typed adapters against server/app/routers and schemas. Preserve offline play, reconnect, maintenance and feature flags. |
| services/store_service.dart, ad_service.dart | Simulated purchase tokens and offline test grants, simulated ads | Isolate test providers. Production needs verified billing, reward callbacks and duplicate prevention. |
| services/audio.dart, assets/ | chase.ogg, 16 effect clips, optional voice keys, Vazirmatn | Check redistribution rights and import settings. Voice folder only contains README.md. Record and approve dialogue before voiced build. |

### Catalog parity

| ID | Coins | Base ability |
|---|---:|---|
| ali | 0 | Standard |
| sara | 1200 | One extra air jump |
| omid | 1500 | Warning ×1.45 |
| pajama | 2500 | Speed ×0.85 |
| football | 3000 | Auto kick every 10 s |
| nowruz | 6000 | Coin value ×2 |
| hero | 10000 | Glide and starting shield |

Preserve magnet, doubleCoins, skate and balloon with levels 1–5, character levels 1–3 and all six ordered repairs. Vase costs 800 for +5% coins, window 2000 for 8% longer throw delay, TV 3500 for 10 s later Dad, carpet 5000 for +10% coins, shelf 7500 for starting pillow and wedding photo 10000 for 15% slower anger growth. Check stacking against HouseBonus. Keep machine cost 1000 and piggy cap 3000.

Keep starter_pack, coins_small, coins_medium, coins_large, remove_ads, piggy_bank and vip_monthly product IDs. Test expiry, refund handling, retries, restored ownership and offline launch with sandbox data.

## Technical sequence after visual approval

1. Provision Unity 6 LTS with URP, Android ARM64 support, SDK, NDK and JDK. Pin the editor and packages in a separate Unity3D/ project. Blender is present here. Unity, Flutter and adb were unavailable on PATH during planning. Verify an empty signed development build on hardware first. Use an isolated test application ID and staging services.
2. Build Ali's front, side and rear turnaround, then one reusable rig and one modular lit street. Archive Blender sources separately from runtime exports. Record creator, license and source for every mesh, texture, recording and font. Use the boards as references only.
3. Put run rules in plain C# with seeded segments, fixed simulation ticks and recorded inputs. Use ScriptableObjects for catalogs, pooled prefabs for scenery, and event listeners for animations, audio and HUD. Compare fixtures against Flutter and server/app/game_rules.py. Complete the [75-second slice](design.md) offline before connecting accounts.
4. Freeze example payloads from staging for guest creation, profile refresh, versioned cloud updates, run start/finish, leaderboards, gifts and purchase verification. Test expired sessions, interrupted requests and duplicate settlement. Do not send demo scores to production.
5. For an in-place Android update verify the original package name and signing key. Export a versioned snapshot through Flutter or read the verified native preference format. Unity PlayerPrefs cannot be assumed to share the same keys. Keep an untouched backup. Compare cloudVersion before writes, resolve conflicts through the server and never add two wallet balances. Mark imported only after reloading and validating the saved profile. Re-run import twice on offline, guest, linked, paid and partially upgraded test accounts. For a separate install use account transfer or cloud restore.
6. Match scoring fixtures for (10 × whole meters + 2 × run coins + 50 × near misses) × multiplier. Flutter converts 40 world units per meter and tops out at 14 m/s before modifiers. Server MAX_METERS_PER_SECOND is 16. A proposed 20 m/s run risks rejection. Use a separate ruleset and leaderboard for 3D until scoring, speed and coin rates are calibrated. Preserve historical bests. Check revive and end-of-run timing before enabling ranked mode.
7. Capture actual phone video and frames at menu, first gate, first warning, bounce and results. Compare with the approved board at the same display width. Validate muted play, RTL shaping, accessibility, pause during an incoming throw, background/resume and replay. Expand to other zones only after this review.

## Initial budgets to validate

| Budget | Mid-range target | Low tier fallback |
|---|---|---|
| Sustained frame time | 16.7 ms at 60 fps | 33.3 ms at 30 fps |
| URP linear rendering | 1.0 scale, 2× MSAA, one sun, 25 m shadows | 0.8 scale, blob shadows, disable bloom |
| Visible geometry and batches | 200k triangles, 100 draw calls | 110k triangles, 65 draw calls |
| Cast | Ali 10–20k triangles, each parent 8–16k, 1024 px atlases | Reduced LOD and 512 px textures |
| Memory and package | Under 500 MB resident, under 150 MB initial APK | Under 350 MB resident |

Use baked light and occlusion per reusable section, check seam continuity, share prop materials and instance repeated geometry. Warm pools before play. Profile 15 minutes on two physical Android tiers and report device model, resolution, thermal drift, median and 95th percentile frame times, memory, draw calls and package size. These are estimates. No runtime measurements exist yet.
