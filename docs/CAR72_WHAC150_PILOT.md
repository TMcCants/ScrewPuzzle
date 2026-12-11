# Car 72 / Whac-A-Mole 150 pacing pilot

November 21, 2026. Device testing passed; user approved both updated boards.

## Behavior

New Car attempts have 72 screws (previously 54), five colors, 24 complete three-screw orders and thirteen removable assemblies. Eighteen extra screws use the larger body, inner panel, underside, hood and rear deck surfaces. Small bumpers, wheels and top service assembly retain their counts. Four independently authored recipes cover the introductory attempt and three replay variations. Real car surfaces provide blocking; no artificial lock panels or peek feature.

New Whac-A-Mole attempts have 150 screws (previously 120), thirty of each color, fifty orders and twelve assemblies. Additional screws use both service doors, the play deck, cabinet shell and base. Small mole mechanisms, marquee and hammer rack retain their counts. Front-first and rear-first routes can finish using the two free color trays and the five default overflow holes. Six stable palette permutations retain those routes.

Both layouts keep the toy designs, size, surrounding UI and opening screen. Added heads are seated against rendered surfaces and spaced to avoid overlap. Neighbor-color optimization spreads matching colors instead of forming large clusters. Automatic proof traces are accelerated validation, not estimates of human clear time.

## Unfinished attempts and rewards

Car seeds 0–5, 101–103 and 200–203 retain their existing geometry, recipes, names, colors and action indices; the spatial-colors-v1 catalog is unchanged. New Car seeds are 400–403 with the car72-v1/ signature prefix. Both old original-color and old spatial-color saves remain available.

Whac seeds 0–5 retain the original 120-screw board. New seeds -4300 through -4305 use whac150-v1/. Saved attempts select their exact profile before construction. A new attempt is saved before the first move, so a zero-move interruption also preserves its profile. An in-place retry retains the loaded profile. Explicit replay (including the existing legacy-color upgrade restart) ends that attempt and selects a new profile through the existing navigation flow.

Ordinary level rewards, tool stock, coins, lives, level IDs and collection order remain unchanged. Car replay discoveries use the existing car-v1 reward keys: completing a previously claimed variation pays the ordinary replay reward, not a second discovery reward. The opening, Radio and the other 45 boards are untouched. There are still 48 campaign boards.

## Verification

Final result: 79 distinct selected Unity checks passed, with no unresolved failures. Full phone/tablet clears cover all four Car recipes and both Whac opening routes. Eighteen pre-update saves restore exactly; all 48 campaign counts and the other boards’ palettes/progression match the baseline. The mapping regression found during verification is fixed and all six new Whac palettes now assert the complete tray queue as well as screw colors.

Android build succeeded with zero errors. Thirteen inherited SDK/source-list/iOS-plugin-on-Android warnings remain; no new game-script compile warnings. The signed APK is 84685886 bytes; SHA-256 796BDBAEFE20ACC4DCC58253D5E8550D2592AF7365558C674B33886F059C7D11. Evidence receipt: Logs/CarWhacPilot/Verification.json.

Evidence is under Logs/CarWhacPilot. Before editing, eighteen real published mid-run saves were exported from the original code. The upgraded code restores their total/removal/cleared counts, exact JSON, colors and local positions without awarding coins or consuming lives. Original and spatial 54-screw Car saves, older 84-screw Car saves and all six 120-screw Whac palettes are covered.

Geometry checks include real rendered mounting surfaces, head spacing, own-part obstruction, dependency cycles and rotation. New recipe proofs cover both opening routes with no purchased trays or tools. Full phone and tablet tests exercise tapping, framing, hints, mid-run resume, restart, rewards and completion. The full campaign count audit compares all 48 fresh layouts against the pre-change inventory. Radio remains 30 screws. Source preservation compares 1,277 original asset/config files; scenes, artwork, opening, old model builders, old recipes, the v1 spatial catalog and save/economy code retain their hashes.

Signed test APK: Logs/UnscrewWonders-CarWhacPilot.apk. Signature and package identity match the prior test builds, allowing installation over the existing app without clearing data. Google ads and shop remain in their existing test configuration.

## Device review

1. Install over the current app without uninstalling. Resume an unfinished Car or Whac attempt: its old count and progress should remain.
2. Start a new Car and Whac attempt: expect 72 and 150 respectively. Check all sides, especially the hood, rear deck, play deck and cabinet base. Screws should remain flush, distinct and tappable.
3. Finish each without bonuses if possible. Record rough clear time and whether the added actions remain enjoyable. Try both service-door openings on Whac.
4. Leave mid-board and reopen; count, colors, overflow and removed screws should restore. Verify the finish screen, rewards and next-board handoff.
5. Spot-check Radio, the opening and a different approved board. Their appearance and behavior should match the prior build.

Treat these two boards as pacing pilots before extending increases across the remaining collections.

