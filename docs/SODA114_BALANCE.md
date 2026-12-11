# Soda Fountain: 114-screw balance

Level 18, Retro Diner, stable ID `retro-diner-006`.

Latest color update, November 16: fresh games now use the spatially mixed -1810 through -1815 recipe. Existing saves keep their original recipe; Settings → Restart upgrades an older 114-screw game. See [Soda Fountain color distribution](SODA_FOUNTAIN_COLOR_MIX.md). The original balance below remains historical evidence.

The user approved Soda Fountain next after passing Jukebox testing. Reduce 198 screws to 114 across the original ten assemblies, with staggered mesh-seated mounts and more space around the taps and drip tray.

| Assembly | Screws |
| --- | ---: |
| Tap handles | 6 |
| Cherry hood | 18 |
| Ivory fascia | 15 |
| Syrup manifold | 12 |
| Cooling coil | 9 |
| Drip grate | 15 |
| Drain basin | 9 |
| Rear service cover | 12 |
| Carbonator pump | 9 |
| Service base | 9 |

Mounts use the tap rail and outer valve bodies, hood front/top/rear/sides, staggered fascia and internal plates, grate face/shelf/sides, rear and underside. Every head projects onto its own part's rendered surface. Only actual parts and rendered heads block access. Ivory contrast rims remain attached to the moving heads and add no colliders, keeping red screws readable on cherry paint.

All five colors form 38 complete tray orders: red, blue and yellow have 24 screws each; green and purple have 21 each. Opening red/green orders differ from Jukebox's yellow/purple. Only eight matches of either starting color are initially accessible. Opening the tap assembly requires four waiting holes and reveals the next matches. Hood/base branches cannot bypass it with four waiting holes. An authored route finishes with two free trays and no bonuses, peaking at four waiting screws.

New seeds -1800 through -1805 persist the layout and replay palette across resume, restart, retry and zero-move saves. Original seeds retain exact 198-screw colors and unfinished progress.

The approved cherry-red/ivory/chrome design, cabinet geometry, diner backdrop/music, opening screen, approved boards, layout, tools, prices, rewards and persistent test coins are preserved.

## User test

1. Start a fresh Soda Fountain attempt and confirm 114 screws. Existing unfinished attempts retain 198.
2. Rotate around the taps, hood, drip shelf, rear and underside. Check flush mounts, clear taps and red-screw visibility.
3. Play with two free trays and judge the pacing and planning after Jukebox.
4. Leave and resume, then check retry, completion and rewards. Check PLAY from the diner selector.

## Verification

All 17 distinct automated checks passed: eight new Soda checks and nine targeted regressions, with no failures. Coverage includes campaign/replay phone taps and tablet hints, independent rendered-surface/spacing audits, red-screw contrast and collider-free rims, physical dependencies and four-hole planning proof, rack/deep resume, restart, zero-move saves, loss/retry, rewards, exact 198-screw legacy colors and completion, original Soda phone taps/contrast, every original Jukebox/Soda touch view, migration, Level 18 registry, actual diner PLAY click, approved Jukebox and Radio. Native front/rear/underside/tablet renders were inspected. All 230 runtime files match the tested cache; 465 of 466 baseline runtime/resource/scene/editor files remain identical, with only shared bootstrap additions among existing files. See Logs/Soda114Validation.json. Delivery is the Unity project; no APK requested or built. User confirmed testing passed and approved the redesign on November 13, 2026.
