# دمپایی پرنده · Flying Slipper 3D

**Phase 1 · Visual decision** | Android portrait | Flutter 1.9.2+15 at `9a9f8a6`

Ali lines up a shot. The ball misses the goal, a flowerpot rattles, and a familiar blue slipper squeaks off screen. The camera swings behind his shoulder as he bolts through the courtyard gate. In the alley he has a choice. Jump the geranium or follow five gold coins to the right. Then Mum calls out. This time the slipper is high. The clever move is to keep both feet on the ground.

That last decision is the heart of this runner. A player who always jumps should have a reason to learn the family's cues.

[Play and art specification](design.md) · [Feature inventory and migration](migration.md)

## Choose a look

Each board shows a chase, the courtyard menu, then the family and pickups. All panels are generated concept art. They approximate phone framing. Production will use the actual 9:16 safe area, live Persian text, HUD and animated models. No engine output or benchmark is implied.

### A · Sunlit arcade

**Recommended for gameplay.** Use the large shapes and clear value separation to make a one-second decision easy on a small screen. Keep the pot rust red against pale paving. A small number of rounded hair clumps should read clearly from behind.

![A concept](A.png)

### B · Golden hour

The strongest family expressions and courtyard lighting. Borrow the warm edge light and Ali's sideways grin for A. Reduce leaf shadows on the route so the player can still see a low throw. This direction needs the most work to translate fine hair, fabric and light to mobile.

![B concept](B.png)

### C · Paper courtyard

Make the family's world look handmade. Stitch the coin emblem into the shield, sew the menu around a tile border and fold the skyline into overlapping cards. Bake stitching into textures and test for shimmer at speed. This has the most distinctive material identity.

![C concept](C.png)

## Approval test

View the left panels at phone size. Can you spot the pot, the free lane, the reward and the slipper within a second? Cover the title. Can you still recognize the family and place? Choose A, B, C or a specific combination. Production begins with a turnaround of Ali and a lighting test in the alley after approval.
