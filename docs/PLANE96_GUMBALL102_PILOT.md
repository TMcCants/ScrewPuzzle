# Airplane 96 / Gumball 102 screw-count update

November 21, 2026. New Airplane attempts increase from 72 to 96 screws; new Gumball attempts increase from 78 to 102, following the approved surface-led count review. Device testing passed; user approved both updated boards.

## Layouts and puzzle planning

Airplane retains nine assemblies: Near Wing 18, Far Wing 18, Tail 6, Nose 6, Spring 12, Gearbox 12, Cockpit 9, Landing Gear 6 and Chassis 9. Additional screws use staggered upper/lower wing positions, service panels, upper fuselage around the canopy and the underside. Propeller and tail counts remain unchanged. Landing-gear-first and tail-first routes both finish with the two free color trays and no tools, peaking at four of the five default overflow holes. The added gearbox points were checked against the cockpit to prevent a circular dependency.

Gumball retains nine assemblies: Coin Door 12, Crank 12, Globe 12, three gumballs at 9 each, Body 18, Dispenser 9 and Base 12. Door and crank screws follow their frames, keeping the coin slot, delivery opening and handle readable. Additional body screws use the rear and both sides; additional base screws use the underside. The clear globe, candy, toy size and artwork remain unchanged. Coin-door-first and globe-first routes both finish without bonuses, peaking at four overflow holes.

Both boards use five mixed screw colors. Airplane has 32 complete three-screw orders; Gumball has 34. Color totals match the entire order queue and are divisible by three. Spatial neighbor optimization avoids large same-color clusters. Six stable palette permutations per board map both screws and all tray orders together, with alternate route hints on odd variants. Physical parts and screws remain the only blockers.

## Saved attempts

Airplane uses new seeds -5100 through -5105 with plane96-v1/ signatures. Gumball uses -6100 through -6105 with gumball102-v1/. Selectors read an unfinished save before choosing a new profile. New zero-move attempts are persisted immediately. In-place retry retains the loaded version; explicit replay or the existing legacy-color upgrade restart begins a new attempt.

Frozen Airplane -500 through -505 profiles retain their 72-screw layouts; original positive-seed layouts retain 126. Frozen Gumball -600 through -605 profiles retain 78 screws; original layouts retain 114. Original-color and spatial-colors-v1 variants remain available. Old builders, old recipes, the spatial color catalog and save format are unchanged.

Before editing, 28 real mid-run saves were captured from the published code: two original legacy samples per board, all six compact original-color variants and all six compact spatial-color variants per board. Upgraded code compares raw JSON, seed, attempt, actions, remaining screw names/colors/positions, counts and coin/life preservation. Legacy Airplane default/zero selection generates a positive random seed; the actual seed stored in its JSON is preserved. Infinite random legacy seeds cannot all be sampled, so the unchanged legacy generator remains responsible for those saved layouts.

## Verification and preservation

Final result: 25 distinct selected Unity checks passed with no unresolved failures. Full phone/tablet clears covered both opening routes per board, including mid-run resume and visible finish/Next controls. All 28 published saved attempts restored exactly; all twelve palette/queue combinations and zero-move saves passed, as did bonuses, eight-hole cap, existing completion/crash recovery and all 48 campaign counts/colors/progression positions.

Android build succeeded with zero errors and thirteen inherited SDK/source-list/iOS-plugin-on-Android warnings. APK: 84709474 bytes; SHA-256 7B86FC2646D024227C911FB5D26615E42095F381F6732EB89BABB502193A4018. Existing package/version and signing certificate are preserved. Source checks cover 1,329 original asset/config files: only two existing runtime files and six test files changed; no deletions. All 238 runtime files match the build cache, as do all 114 resources and 62 scene files. See Logs/PlaneGumballPilot/Verification.json, Preservation.json and BuildSourceMatch.json.

Evidence is under Logs/PlaneGumballPilot. Checks include visible surface mounts, spacing, self-blocking, physical dependency cycles and rotation; full phone/tablet taps, hints and both opening routes; zero-move and mid-run resume; finish screen and Next button; ordinary rewards; broom, magnet, three drills/eight holes, extra tray resume and retry reset; and existing completion/crash-recovery behavior.

The 48-board comparison checks counts, colors, stable IDs, scenes and collection positions. Radio stays at 30, Car at 72, Robot at 84, Train at 96 and Whac-A-Mole at 150. The opening, art and all other approved designs are preserved. No economy, inventory, ad, shop, life or reward policy changes. Accelerated test durations are not estimates of human clear time.

Signed test APK: Logs/UnscrewWonders-PlaneGumballPilot.apk. Install over the existing app without uninstalling to preserve progress. Ads and shop retain the existing test configuration.

## Device checklist

1. Resume an unfinished Airplane or Gumball attempt and confirm its existing count and progress remain.
2. Start new attempts and check 96 / 102. Rotate fully and inspect wing undersides, service layers, cabinet sides/rear and base for flush, distinct taps.
3. Finish without bonuses if possible and note rough time and whether the extra removals remain enjoyable. Try a different opening on replay.
4. Leave/reopen mid-board, try bonuses, retry, and confirm finish screen, coin reward and Next.
5. Spot-check Radio, Car, Robot, Train, Whac and the opening screen.
