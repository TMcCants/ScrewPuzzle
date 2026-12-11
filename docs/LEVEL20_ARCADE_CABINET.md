# Level 20 — Arcade Cabinet

October 30, 2026. Implemented and automated verification complete; device approval pending.

Stable ID: `vintage-arcade-002`. The classic upright cabinet follows Pinball in Vintage Arcade. Existing Pinball winners unlock it automatically without replaying earlier boards. It has its own completion and saved attempt. Challenge Lab remains a separate optional prototype.

The plum cabinet has turquoise trim, a recessed CRT, illuminated-style marquee, projecting joystick deck, coin mechanism, rear access door and service panel. The screen's fictional Pixel Quest artwork is part of the toy. The shelf image is a transparent native Unity render of this exact model, not a substitute image or another toy.

234 screws span twelve real assemblies. Every assembly contains all five colors; totals are 48 red, 48 blue, 48 yellow, 45 green and 45 purple. Starting trays are red and green; early orders include all five colors. Authored, deterministic layouts preserve colors on resume. Actual parts and rendered screw heads supply blocking; no arbitrary locks, retaining blocks or peeking.

The bezel covers monitor fasteners; monitor/deck layers cover controls and logic. Cabinet, marquee, rear access and service layers create further access paths to speakers and power components. Verified phone/direct and tablet/hint routes use two free trays and no bonuses, reaching four overflow spaces. This is a verified route peak, not a claim that every solution must use exactly four.

All 42 distinct automated checks passed: full playthroughs, rack/deep resume, full dismantling, reset, overflow failure/retry, Pinball-save isolation, existing-winner unlock, real selector clicks, every-screw touch access/UI clearance/screen bounds in portrait and landscape, progression/migration, approved Pinball behavior, Challenge Lab, Home/opening, coins, quantities, controls, music and crash recovery. Old collection-count tests were updated for two Arcade levels; the hidden-runner music test explicitly simulates app focus and also verifies focus-loss muting. Production music is unchanged.

Final APK built with zero errors; runtime source, shelf image, scene packing and previous signing certificate verified. Opening artwork, existing scenes and approved board model/recipe sources are unchanged. Internal test coins remain enabled for normal Build and Run.

## Device checks

1. Confirm Level 20 is unlocked after the approved Pinball win, and its PLAY button opens the upright cabinet.
2. Explore front, sides, rear and underside. Check color variety, contrast, rotation, zoom and physical blocking.
3. Try completing with the two free trays and no bonuses. Review planning, pacing and difficulty against Pinball.
4. Return Home with four waiting screws and again in a deep layer; Continue should restore the same colors and state.
5. Check overflow rescue/loss, retry and replay. Only the current attempt should reset; Pinball progress stays saved.
6. If testing bonuses, use Home → Settings → Refill Test Coins. Normal prices, immediate effects, drill cap and per-attempt reset rules are unchanged.

APK: [Level 20 test build](../Logs/UnscrewWonders-Level20ArcadeCabinet.apk). Evidence: [validation](../Logs/ArcadeCabinetValidation.json). Previews: [portrait](../Logs/ArcadeCabinetPortraitFinal.png), [landscape](../Logs/ArcadeCabinetLandscapeFinal.png).
