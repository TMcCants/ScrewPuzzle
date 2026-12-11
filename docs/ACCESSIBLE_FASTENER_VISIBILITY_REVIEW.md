# Accessible fastener visibility review

All 60 current boards (7,443 screws) were inspected through their physical removal layers. Small supported mount corrections clear overlaps from trim, spokes and other decorations. Where moving a head would change a removal dependency, a localized decorative clearance relief exposes it instead.

Changes are held in source for the combined board-review update. No Android build or publishing action was performed.

## Scope

- Screw names, colors, counts, assembly membership, tray orders and save-signature format remain unchanged.
- Corrections are guarded by level ID, screw count, owning assembly and the original mount pose so old layouts with reused names are not blindly remounted.
- Corrected mounts are remembered for restart and saved-action replay.
- Clearance reliefs affect only the named decorative renderer. Existing physical cover rules and assembly release ownership remain intact.

## Board coverage

| Level | Board | Mount adjustments | Heads with trim clearance |
| --- | --- | ---: | ---: |
| 1 | Radio | 0 | 0 |
| 2 | Race Car | 10 | 0 |
| 3 | Toy Robot | 4 | 0 |
| 4 | Toy Train | 5 | 1 |
| 5 | Toy Airplane | 15 | 3 |
| 6 | Gumball Machine | 0 | 0 |
| 7 | Jack-in-the-Box | 5 | 0 |
| 8 | Toy Telephone | 4 | 0 |
| 9 | Wind-up Duck | 7 | 0 |
| 10 | Toy Ferris Wheel | 10 | 1 |
| 11 | Wind-up Rocket | 5 | 3 |
| 12 | Wind-up Carousel | 14 | 0 |
| 13 | Retro Toaster | 15 | 0 |
| 14 | Milkshake Mixer | 8 | 2 |
| 15 | Coffee Machine | 7 | 4 |
| 16 | Cash Register | 9 | 1 |
| 17 | Retro Jukebox | 9 | 0 |
| 18 | Soda Fountain | 12 | 1 |
| 19 | Pinball Machine | 2 | 4 |
| 20 | Arcade Cabinet | 0 | 8 |
| 21 | Skee-Ball | 7 | 0 |
| 22 | Air Hockey | 0 | 0 |
| 23 | Claw Machine | 0 | 0 |
| 24 | Tabletop Basketball | 0 | 1 |
| 25 | Record Player | 4 | 2 |
| 26 | Electric Guitar | 13 | 2 |
| 27 | Drum Kit | 4 | 0 |
| 28 | Accordion | 15 | 3 |
| 29 | Saxophone | 11 | 1 |
| 30 | Grand Piano | 0 | 0 |
| 31 | Sailboat | 11 | 4 |
| 32 | Lighthouse | 8 | 0 |
| 33 | Submarine | 17 | 0 |
| 34 | Diving Helmet | 7 | 2 |
| 35 | Tugboat | 14 | 0 |
| 36 | Treasure Chest | 9 | 1 |
| 37 | Waffle Iron | 12 | 0 |
| 38 | Countertop Scale | 4 | 3 |
| 39 | Tabletop Fan | 7 | 3 |
| 40 | Pie Display Case | 2 | 0 |
| 41 | Ice Cream Cart | 8 | 3 |
| 42 | Diner Booth | 0 | 0 |
| 43 | Whac-A-Mole | 14 | 3 |
| 44 | Dance Arcade Machine | 9 | 1 |
| 45 | Motorcycle Racing Cabinet | 19 | 2 |
| 46 | Foosball Table | 6 | 1 |
| 47 | Prize Wheel | 0 | 0 |
| 48 | Ticket Redemption Counter | 10 | 0 |
| 49 | Violin | 25 | 6 |
| 50 | Trumpet | 21 | 6 |
| 51 | Concert Harp | 27 | 1 |
| 52 | Clarinet | 11 | 3 |
| 53 | Music Box | 0 | 0 |
| 54 | Reel-to-Reel | 0 | 0 |
| 55 | Fishing Reel | 0 | 0 |
| 56 | Ship’s Wheel | 0 | 0 |
| 57 | Anchor Winch | 0 | 0 |
| 58 | Compass | 0 | 0 |
| 59 | Motor | 0 | 0 |
| 60 | Crane | 0 | 0 |

## Validation

- All 120 native saved-action solution replays passed: fresh/replay variation per board, each with a halfway leave-and-resume checkpoint. Actual tray rules, physical access, assembly release, save identity and victory were exercised (`Logs/AllBoardsFastenerRegressionTests.xml`, `Logs/AllBoardsFastenerSaveReplays.json`). This uses the game’s synchronous save-replay path, not simulated UI taps.
- The final visibility audit checks the head center plus four surrounding points against rendered mesh geometry, including decoration without colliders. Each head is also checked with only its mandatory prerequisite removals made and all unrelated decoration retained.
- Physical collider dependencies are compared against original mounts, and corrected restart poses and save identities are checked.
- Final visibility audit passed for all 60 boards / 7,443 screws: zero rendered-geometry overlap findings, zero blocked dependency traversals, and zero physical dependency changes (`Logs/AllBoardsFinalVisibilityTests.xml`, `Logs/AllBoardsExposedFastenerAudit.json`).
- Final source contains 436 guarded mount adjustments and localized trim reliefs around 76 heads. New render meshes are owned and cleaned up with the board; no frame-by-frame mesh cutting is performed.

Native detail renders are saved as `Logs/FastenerAudit-<level-id>.png`. Device playtesting remains part of the combined update review.

Whac purple-rail screenshot clarification: a focused before/after runtime check confirmed front-row Play Deck 1–5 are inaccessible while the Cabinet Shell is present, with the explicit cabinet-shell lock reason, and all five become accessible when that assembly is removed. End heads 0 and 6 are accessible in both states. This is intended cover layering, not a remaining decorative-overlap defect. Test passed: Logs/WhacPurpleRailVerificationTests.xml; before/after native detail captures: Logs/FastenerAudit-Whac-Purple-Rail-Before.png and Logs/FastenerAudit-Whac-Purple-Rail-After.png. No production geometry changes or release build were needed.
