# Duck 114 / Ferris Wheel 120 screw-count update

November 22, 2026. New Duck attempts increase from 84 to 114 screws; new Ferris Wheel attempts increase from 84 to 120. Device testing pending. The user approved the prior Jack/Phone increases before authorizing this pair.

## New layouts

Duck retains nine assemblies: Left Wing 12, Right Wing 12, Duck Body 30, Tail 9, Winding Key 3, Gear Cover 6, Clockwork 12, Belly Panel 12 and Duck Feet 18. Added screws use the under-wing curves, torso sides/rear, tail, underside service panels and feet. The face, bill, eyes and small winding key remain clear. Left-wing-first and right-wing-first routes finish with two free trays and no tools, peaking at four of the five default overflow holes.

Ferris Wheel retains ten assemblies. Sun and Rose cars have 12 screws each; Mint, Sky, Violet and Peach have 9 each. Front Wheel has 24, Axle Cover 9, Wheel Motor 9 and Service Base 18. Added screws use real gondola front/rear panels, canopy fascia, front hub, rear axle cap and underside hatch. Narrow spokes receive no added heads. Gondola-first and service-base-first routes finish without bonuses and peak at four overflow holes. The service assembly retains its existing ownership of the rear support/rim structure, making base-first a real alternative opening. Gondola mount directions were checked to prevent circular dependencies with neighboring cars and the wheel.

Both toys keep their approved silhouettes, size, materials, art and UI. Duck's curved under-wing mounts were moved away from a mesh-pole seam so they sit flush. Five mixed colors are spatially optimized against nearby heads. Duck has 38 complete three-screw orders and Ferris has 40; every color total matches the entire queue and is divisible by three. Six stable palette permutations map both heads and tray orders together, with alternate route hints on odd variants. Parts and other screws remain the only blockers.

## Saved attempts

New Duck seeds are -9100 through -9105, prefixed duck114-v1/. New Ferris seeds are -10100 through -10105, prefixed ferris120-v1/. An unfinished save selects its exact profile before construction. New zero-move attempts persist immediately; in-place retry retains the loaded version, while explicit replay or the existing legacy-color upgrade restart begins a new attempt.

Duck -900 through -905 saves retain 84 screws and original layouts retain 120. Ferris -1000 through -1005 saves retain 84 and original layouts retain 132. Original-color and spatial-colors-v1 variants remain available. Old builders, recipes, the spatial catalog and save format are unchanged.

Before editing, 28 real mid-run saves were captured: two original samples plus all six compact original-color and all six compact spatial-color variants per board. Compatibility checks compare exact JSON, seed, attempt/actions, remaining head names/colors/positions, counts and coin/life preservation. Samples cannot cover every possible saved state; unchanged legacy code remains available for the original profiles.

## Verification and preservation

Final result: 25 distinct selected Unity checks passed with no unresolved failures. Full phone/tablet clears covered both opening routes per board, mid-run resume and visible finish/Next controls. All 28 published saved attempts restored exactly; all twelve palette/queue combinations and zero-move saves passed, as did bonuses, eight-hole cap, shared completion/crash recovery and the 48-board preservation audit. Final editor tests used DirectX 11 after the host DirectX 12 device crash noted below.

Android build succeeded with zero errors and thirteen inherited SDK/source-list/iOS-plugin-on-Android warnings. APK: 84736042 bytes; SHA-256 F8F48C6D258A7F60C47C306432EAA89FF708A30C7EC14E08CDAE1C9614D0E7FA. Existing package/version and signing certificate are preserved. Source checks cover 1,377 original asset/config files: only one existing runtime file and seven test files changed, with no deletions. All 246 runtime files match the build cache, as do all 114 resources and 62 scenes. See Logs/DuckFerrisPilot/Verification.json, Preservation.json and BuildSourceMatch.json.

Evidence: Logs/DuckFerrisPilot. Geometry checks cover visible rendered-surface mounting, spacing, self-blocking, physical dependency cycles and rotation. Full phone/tablet checks cover actual taps, hints, both opening routes, resume, retry, complete clearance, finish screen, Next button and rewards. All twelve palette/queue combinations and zero-move saves are checked. Bonus tests include sweep, magnet, three drills/eight-hole cap, extra tray resume and retry reset, alongside shared completion/crash-recovery checks.

One isolated test editor crashed with an unrecoverable DirectX 12 GPU-device error in D3D12SwapChain.Present. Tests were restarted using -force-d3d11 for isolated editor processes only; project graphics settings and Android player settings were not changed. Geometry and compatibility reruns passed on DirectX 11.

The 48-board comparison checks counts, colors, IDs, scenes and collection positions. Radio remains welcoming at 30. Car 72, Robot 84, Train 96, Airplane 96, Gumball 102, Jack 108, Phone 114 and Whac-A-Mole 150 stay approved and unchanged. No opening, other-board design, art, economy, inventory, life, ad, shop or reward-rule changes. Accelerated test timings do not estimate player clear time.

Signed test APK: Logs/UnscrewWonders-DuckFerrisPilot.apk. Install over the current app without uninstalling to preserve progress. Existing test ads/shop settings remain in place.

## Device checklist

1. Resume unfinished Duck/Ferris attempts and confirm their old counts and progress remain.
2. Start new attempts and confirm 114 / 120. Rotate fully and inspect under-wing, rear torso, gondola rear, hub and underside mounts for flush, clear taps.
3. Complete without bonuses if possible. Record rough duration and whether the extra removals remain enjoyable; try the alternate opening on replay.
4. Leave/reopen mid-board, try bonuses, retry and confirm the eight-hole cap, reset to five, finish screen, reward and Next.
5. Spot-check Radio, the opening and another approved board.
