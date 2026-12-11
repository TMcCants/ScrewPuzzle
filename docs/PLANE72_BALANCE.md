# Airplane: 72-screw balance and staggered mounts

November 10, 2026. Following the approved Car, Robot and Train balancing passes, Airplane is reduced from 126 to 72 screws. User confirmed testing passed and approved the Airplane redesign.

The approved blue/gold toy, size, nine assemblies and compact controls remain. Counts are 12 per wing, six each on tail and nose, nine each on spring and gearbox service layers, and six each on cockpit, landing gear and chassis. Mounts are authored with uneven offsets across upper and lower wings, fuselage sides, tail, nose, canopy, wheel hubs and underside. They project onto their own rendered mesh and align with its surface normal. No mounting blocks or new toy geometry are added.

## Planning and colors

The default palette has 15 each of red, blue, yellow and green, and 12 purple screws. Wings and both service layers mix all five colors. The 24 orders complete every screw in groups of three. Replay RGB permutations retain balanced orders and the same physical route.

Opening orders alternate blue/yellow. Only eight of either can be reached before opening the near wing; a ninth match is underneath. Clearing the landing gear frees an underside wing screw. The near wing and landing gear together contain four waiting-color screws, so opening that path needs four overflow spaces. A reference solution uses the two free trays without tools. Difficulty comes from part dependencies and overflow choices rather than repeated rows of screws.

The gearbox must be removable before the cockpit interior. Geometry checks guard against either part blocking the other's release in a cycle.

## Save compatibility

New attempts use layout tags -500 through -505. Existing positive-seed attempts retain the original 126-screw layout, exact palette and progress. Zero-move saves, restart, loss and retry retain the selected 72-screw recipe for new attempts. First clear remains 15 coins; normal replay remains three.

The opening screen, Radio, Car, Robot, Train, Gumball and all other approved designs remain unchanged. Delivery is the Unity project; no APK was requested for this pass.

## Desktop testing

1. Start a fresh Airplane attempt; confirm 72 screws. Older unfinished attempts intentionally retain 126.
2. Rotate around the wings, nose, tail and underside; check spacing, flush mounts and accessible taps.
3. Play using the two free trays; check that planning feels satisfying rather than repetitive.
4. Leave and return during a run, then verify retry and completion.

## Verification

All 38 distinct automated checks passed (latest result per case). Coverage includes fresh and replay phone/tablet taps and hints, independent rendered-surface and spacing audits, real-blocking geometry and cycle regression, two-free-tray completion with four overflow spaces, save/resume, retry, zero-move saves, exact legacy palette and 126-screw completion, rewards and the approved Radio/Car/Robot/Train/Gumball regressions. Front, rear, underside and internal-layer native renders were inspected. Runtime sources match the test cache; 412 baseline files remain identical, with only the shared bootstrap and Airplane seed adapter changed among existing runtime/art/scene/editor files. See Logs/Plane72Validation.json. User confirmed testing passed and approved the redesign.
