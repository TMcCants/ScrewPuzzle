# Polish pass — all 18 approved levels

The approved opening, models, colors, screw arrangements, physical blockers, difficulty profiles and collection music are preserved. The only player-facing change is clearer collection-card wording: **RACK + LAYERS** replaces **RACK + BRACES**.

## Phone and tablet acceptance

All 18 levels completed through pointer input at 540 × 960 and 1280 × 800. Across both layouts, 936 screws were collected, all 36 saved attempts resumed with the same attempt identity and restored parts/trays/rack, and every board completed with the two free trays. The complete progression ran from a fresh Radio save through the Soda Fountain without skipped unlocks or lost lives. All 36 PLAY cards also received pointer clicks and loaded the correct scene.

Initial board views for every level were captured and visually reviewed. The board designs remain unchanged. At default zoom, the smallest estimated rendered head span in the checked hint orientations was 14 pixels on the phone layout and 12 pixels on tablet. Screen-space tap assistance extended to a 44-pixel diameter on phone and 56 pixels on tablet; center taps with two-pixel release movement succeeded throughout. These are render pixels, not density-independent accessibility measurements.

## Difficulty review

The table records the peak waiting rack along the checked route, not a human difficulty score. Radio stays an introduction. Toy Shop climbs to four waiting screws, leaving one hole before the five-hole loss. The diner restarts at a gentler demand and the coffee machine provides a deliberate breather while introducing green; the register, jukebox and fountain build back up. Existing playtest approval supports keeping this curve unchanged.

| Level | Board | Screws | Phone peak rack | Tablet peak rack |
|---:|---|---:|---:|---:|
| 1 | Radio | 18 | 0 | 0 |
| 2 | Race Car | 15 | 2 | 2 |
| 3 | Toy Robot | 18 | 3 | 3 |
| 4 | Toy Train | 27 | 3 | 3 |
| 5 | Toy Airplane | 27 | 4 | 4 |
| 6 | Gumball Machine | 27 | 4 | 4 |
| 7 | Jack-in-the-Box | 24 | 4 | 4 |
| 8 | Toy Telephone | 27 | 4 | 4 |
| 9 | Wind-up Duck | 27 | 4 | 4 |
| 10 | Toy Ferris Wheel | 30 | 4 | 4 |
| 11 | Wind-up Rocket | 30 | 4 | 4 |
| 12 | Wind-up Carousel | 30 | 4 | 4 |
| 13 | Retro Toaster | 24 | 2 | 2 |
| 14 | Milkshake Mixer | 27 | 3 | 3 |
| 15 | Coffee Machine | 27 | 1 | 1 |
| 16 | Cash Register | 30 | 2 | 2 |
| 17 | Retro Jukebox | 30 | 3 | 3 |
| 18 | Soda Fountain | 30 | 3 | 3 |

## Regression and build verification

All 134 checks passed: 130 wider regression checks, two all-18 gameplay audits and two all-card routing audits. The regression run covers the approved opening timing/artwork, physical access, early and late boards, tray queues, hints, zoom, replay, per-level saves, music/SFX settings, life loss, offline recovery at 15-minute intervals and the five-life cap.

An outdated navigation test that stopped at the Ferris Wheel was changed to follow the full active catalog. Older fixtures that only cover the original boards remain useful alongside the new all-18 checks.

Hash audit: 333 protected files were recorded. Only ThreeDBoardSelectBootstrap.cs changed; reversing the single label replacement exactly restores its original hash. All other protected files, including board code, scenes, artwork, opening and music, match.

APK: `Logs/UnscrewWonders-18LevelPolish-20261027.apk`. It builds from the normal enabled Unity scene list and retains the regular installed app package and signing certificate. Device smoke testing remains pending; phone/tablet checks above ran in isolated Unity game views without using human player progress.

Evidence: `Logs/Polish18AllLevels.xml`, `Logs/Polish18Cards.xml`, `Logs/Polish18Regression.xml`, `Logs/Polish18/540x960.json`, `Logs/Polish18/1280x800.json`, `Logs/Polish18AndroidBuild.log`, and `Logs/Polish18Verification.json`.

Visual overviews: `docs/art/Polish18_Phone_Overview.png` and `docs/art/Polish18_Tablet_Overview.png`. Individual full-resolution captures and collection screenshots are retained under `Logs/Polish18/`.

## Final device smoke test

1. Install over the current app; confirm existing completions, any unfinished level, lives and audio settings remain.
2. Open one Toy Shop level and one diner level from their cards. Confirm rotate, zoom, taps and save/resume feel right.
3. Check the new RACK + LAYERS wording and return through Home and both collections.
4. If those pass, proceed to planning Vintage Arcade; no arcade boards were added during this pass.

The APK build succeeded with zero errors and 12 SDK warnings. Its package and signing certificate were verified, all 69 runtime/editor build source files match the workspace, and the normal Unity build list contains all 18 playable levels.
