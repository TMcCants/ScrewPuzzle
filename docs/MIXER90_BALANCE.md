# Milkshake Mixer: 90-screw balance

Level 14, Retro Diner, stable ID `retro-diner-002`.

The user approved Mixer next after passing Toaster testing. This revision reduces 144 screws to 90 across the original nine assemblies. The count follows the usable mounting surfaces, rather than increasing just to make the board longer.

| Assembly | Screws |
| --- | ---: |
| Mixing cup | 18 |
| Cup cradle | 9 |
| Front motor shell | 18 |
| Rear motor cover | 9 |
| Motor rotor | 9 |
| Speed switch | 6 |
| Drive shaft | 6 |
| Drip tray | 6 |
| Service base | 9 |

Mounts wrap the cup and extend across the motor face, sides, top, rear and underside. Each is projected onto its own rendered part surface. Cradle fasteners face exposed surfaces to avoid a cup/cradle dependency cycle. Motor rows and cup heights are staggered.

All five colors have eighteen screws each, forming thirty orders. The campaign starts green/purple, unlike Toaster's blue/yellow. The first six orders require opening a real layer: only eight matching screws of each starting color are initially available, while the cradle needs four waiting holes before it releases more matches. Other exposed assemblies require more than four waiting holes to remove, preventing a simple bypass. An authored route completes with two free trays, five default overflow holes and no bonuses, peaking at four waiting screws.

New layout tags are -1400 through -1405. Campaign and replay palettes retain the same physical puzzle and persist across save/resume and retry, including zero-move attempts. Existing seeds retain the original 144-screw model, exact palette and progress.

The original mint, chrome and coral design, diner backdrop/music, opening screen, approved boards, layout, tools, prices, rewards and persistent test-coin settings are preserved. Only Mixer-specific adapters were added to the shared bootstrap.

## User test

1. Start a fresh Mixer attempt and confirm 90 screws. Existing unfinished attempts intentionally retain 144.
2. Rotate around the cup, cradle, housing and underside; check flush mounts, clear controls and comfortable taps.
3. Play with two free trays and judge the planning and pacing against Toaster.
4. Leave and resume mid-run, then check retry, completion and rewards.

## Verification

All 20 distinct automated checks passed: eight Mixer checks and twelve regression checks. Coverage includes campaign/replay phone taps and tablet hints, rendered-surface and spacing audits, physical dependencies and four-hole planning proof, rack/deep resume, restart, zero-move saves, loss/retry, rewards, exact 144-screw legacy completion, original Toaster/Mixer routes, migration, Level 14 registry, approved Toaster and Radio. The first playthrough exposed a rotor screw that was accessible but hard to tap; its row was raised and the final full fixture passed. Native front/rear/underside/tablet renders were inspected. All 214 runtime source files match the tested cache. Of 450 baseline runtime/resource/scene/editor files, 449 remain identical; only the shared bootstrap changed among existing files. See Logs/Mixer90Validation.json. Delivery is the Unity project; no APK requested or built. User confirmed testing passed and approved the redesign on November 12, 2026.
