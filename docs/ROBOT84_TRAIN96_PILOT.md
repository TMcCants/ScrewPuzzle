# Robot 84 / Train 96 pacing update

November 21, 2026. User approved increasing new Robot attempts from 60 to 84 screws and new Train attempts from 66 to 96. Device testing passed; user approved both updated boards.

## New layouts

Robot keeps its eight assemblies, toy size, face and artwork. Each assembly gains three screws: 12 each on chest, back, inner panel and core, and 9 each across both limbs, head and sole assembly. The existing staggered panel pattern is retained and extended; the chest display remains readable. Added mounts use real rendered surfaces around the toy rather than floating lock panels.

Train retains its nine assemblies and approved locomotive design. Counts are Engine 15, Far 12, Tender 9, Nose 9, Boiler 12, Drive 12, Cab 9, Wheels 9 and Chassis 9. Extra screws use the boiler roof, side panels, rear of the cab, tender, wheel carrier and chassis. More colors become available as real components are removed. Both puzzles retain five mixed colors, two free trays and five starting overflow holes. Authored routes use at most four overflow holes without bonuses. Each board has six stable palette permutations with alternate opening routes.

Robot has 28 complete three-screw tray orders; Train has 32. Every color total is divisible by three and matches its tray orders. Neighbor-color optimization avoids large matching clusters. A palette regression test checks both the entire queue and every screw for all twelve board/variant combinations.

## Save compatibility

Robot's new seeds are 500–505, prefixed robot84-v1/. Earlier 300–305 saves retain 60 screws; original 0–5 saves retain 90. Both original and spatial-colors-v1 recipes remain unchanged.

Train's new seeds are -500 through -505, prefixed train96-v1/. Earlier -400 through -405 saves retain 66 screws. Positive legacy seeds retain their original 108-screw layout and original numeric identity; Train's original zero/default selector generated a positive seed, which is preserved from the saved JSON. New tags cannot collide with that positive seed range.

The saved profile is selected before building the model. New zero-move attempts are persisted immediately. Ordinary resume, drill/sweep/magnet actions and extra tray unlocks retain the attempt's version. In-place retry resets the attempt's expansion while retaining its loaded profile. Explicit replay or the existing legacy-color upgrade restart begins a new attempt and selects a new profile.

Before changing production code, 32 real mid-run saves were captured from the published implementation. Compatibility tests compare exact serialized run data, remaining head names, colors and positions, total/removed/cleared counts and seeds after upgrade, and check that no coins or lives are consumed. The captured sample covers original 90/108 layouts, all six compact palettes on each board, and all six compact spatial-color palettes on each board. Infinite legacy Train seeds cannot all be sampled; the unchanged legacy generator remains the source for those saved positive seeds.

## Preservation and verification

Final result: 25 distinct selected Unity checks passed, with no unresolved failures. Both boards completed both phone and tablet routes using two free trays and no bonuses, with the finish screen and Next button visible. All 32 published saved attempts restored exactly, all twelve palette/queue combinations passed, and the 48-board preservation audit passed.

Android build succeeded with zero errors and thirteen inherited SDK/source-list/iOS-plugin-on-Android warnings. APK: 84697650 bytes; SHA-256 F9B04411F14C0F7A985A7A7516771D14AF305202C89174575CA2288EA58FF0DB. Existing package/version and signing certificate are preserved. Source checks cover 1,305 original asset/config files (only three existing runtime files and five test files changed), all 234 runtime source files match the build cache, and all 114 resource files / 62 scene files match. See Logs/RobotTrainPilot/Verification.json, Preservation.json and BuildSourceMatch.json.

Radio remains welcoming at 30. The opening screen, Car 72, Whac-A-Mole 150 and all other approved boards retain their art, scenes, counts, color recipes and progression positions. No economy, inventory, ad, shop, save-format, life or reward policy changed. There are still 48 campaign boards.

Evidence: Logs/RobotTrainPilot. Automated checks cover rendered-surface mounting, spacing, own-part blocking, physical dependency cycles, rotation, phone/tablet tapping, hints, two opening routes, mid-run resume, zero-move resume, restart, completion UI, next-button availability, rewards, bonuses and the eight-hole cap. A full 48-board audit compares against the state approved after Car/Whac. Original asset/config hashes and build-source matches are recorded separately.

Signed test APK: Logs/UnscrewWonders-RobotTrainPilot.apk. Install over the existing test app without uninstalling to retain saves. Test ads/shop remain in their prior test configuration. Accelerated automated timings are not estimates of player clear time.

## Device checklist

1. Resume an unfinished Robot or Train attempt: its old count, colors and removed screws should remain.
2. Start fresh attempts and verify 84 and 96. Rotate fully and check the head/limbs, cab rear, roof and underside mounts for clear taps and flush seating.
3. Complete both without bonuses if possible, noting rough duration and whether the added actions stay enjoyable. Try a different opening when replaying.
4. Leave and reopen mid-board; confirm progress and overflow. Try bonuses, then retry and check that expansion resets to five holes while unused inventory remains.
5. Confirm the finish screen, coin reward and Next button, and spot-check Radio, Car, Whac and the opening.
