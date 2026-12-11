# Coffee Machine: 96-screw balance

Level 15, Retro Diner, stable ID `retro-diner-003`.

The user approved Coffee next after passing Mixer testing. Reduce 153 screws to 96 across the original nine assemblies, with staggered, surface-seated mounts instead of repeated dense rows.

| Assembly | Screws |
| --- | ---: |
| Water tank | 18 |
| Coffee basket | 9 |
| Brew housing | 18 |
| Coffee carafe | 12 |
| Warming plate | 6 |
| Pump cover | 9 |
| Water pump | 9 |
| Control circuit | 6 |
| Service base | 9 |

The water-level window remains clear. Mounts extend across front, rear, sides, top, basket, carafe handle and underside. All mounts project onto their own part's rendered mesh. Tank and basket fasteners stay exposed so neither depends on a layer beneath it. Pump mounts avoid the circuit that the pump blocks, preventing a circular dependency.

All five colors are mixed throughout the puzzle. Red and purple have 21 screws each; blue, yellow and green have 18 each, forming 32 complete tray orders. The opening red/purple pair differs from Mixer's green/purple and Toaster's blue/yellow. Only eight matches of either starting color are initially accessible. Opening the basket requires four waiting holes and reveals useful screws beneath it; removing tank or base first would exceed those four waiting holes. The authored solution uses two free trays and no bonuses, with peak overflow four.

New seeds -1500 through -1505 persist the layout and replay palette through resume, restart, retry and zero-move saves. Original seeds retain the exact 153-screw palette and unfinished progress.

The original coral/cream/chrome coffee machine, transparent carafe, diner background/music, opening screen, approved boards, layout, tools, prices, rewards and persistent test coins are preserved.

## User test

1. Start a fresh Coffee Machine attempt and confirm 96 screws. Existing unfinished attempts retain 153.
2. Rotate around the tank, basket, carafe, pump and underside. Check flush heads, readable colors, water window and comfortable taps.
3. Play with the two free trays and judge the pacing and planning after Mixer.
4. Leave and resume, then verify retry, completion and rewards.

## Verification

All 20 distinct automated checks passed: eight Coffee checks and twelve regressions. Coverage includes campaign/replay phone taps and tablet hints, rendered-surface/spacing/window audits, cycle guards and physical dependencies, four-hole planning proof, rack/deep resume, restart, zero-move saves, loss/retry, rewards, exact 153-screw legacy colors and completion, original Coffee/Cash Register routes, migration, Level 15 registry, approved Mixer and Radio. Native front/rear/underside/tablet renders were inspected. All 218 runtime source files match the tested cache. Of 454 baseline runtime/resource/scene/editor files, 453 remain identical; only the shared bootstrap changed among existing files. See Logs/Coffee96Validation.json. Delivery is the Unity project; no APK requested or built. User confirmed testing passed and approved the redesign on November 12, 2026.
