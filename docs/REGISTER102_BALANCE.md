# Cash Register: 102-screw balance

Level 16, Retro Diner, stable ID `retro-diner-004`.

The user approved Cash Register next after passing Coffee testing. Reduce 162 screws to 102 across the original ten assemblies, with staggered mesh-seated mounts and more space around the keys, drawer and receipt mechanism.

| Assembly | Screws |
| --- | ---: |
| Drawer latch | 6 |
| Key panel | 18 |
| Drawer front | 12 |
| Cash drawer | 12 |
| Coin tray | 9 |
| Receipt hood | 6 |
| Receipt mechanism | 6 |
| Rear casing | 15 |
| Register gears | 9 |
| Service base | 9 |

Keyboard mounts surround the keys, with upper rear mounts on the exposed return to avoid a keyboard/casing dependency loop. Drawer and gear mounts are staggered; rear, side and underside targets encourage rotation. Number keys, printed receipt and total display remain clear. Every mount projects onto its own part's rendered surface.

Five colors form 34 complete orders: red, blue, yellow and green have 21 screws each, purple has 18. Opening blue/green orders differ from Coffee's red/purple. Only eight of either starting color are initially accessible. The latch requires four waiting holes to uncover the next matches. Other branches cannot bypass it with four waiting holes. An authored route finishes with two free trays, five default overflow holes and no bonuses, peaking at four waiting screws.

New layout tags -1600 through -1605 persist the layout and replay palette across resume, restart, retry and zero-move saves. Original seeds keep their exact 162-screw palette and unfinished progress.

The original teal/cream/coral/chrome register, diner backdrop/music, opening screen, approved boards, layout, tools, rewards, prices and persistent test coins are preserved.

## User test

1. Start a fresh Cash Register attempt and confirm 102 screws. Existing unfinished attempts retain 162.
2. Rotate around the keyboard, drawer, receipt hood, rear and underside; check flush mounts, clear labels and comfortable taps.
3. Play with two free trays and judge the pacing and planning after Coffee.
4. Leave and resume, then check retry, completion and rewards.

## Verification

All 20 distinct automated checks passed, using the latest result per case after targeted fixes. Coverage includes campaign/replay phone taps and tablet hints, independent rendered-surface/spacing audits, number-key and receipt clearance, keyboard/casing cycle guard, four-hole planning proof, rack/deep resume, restart, zero-move saves, loss/retry, rewards, exact 162-screw legacy colors and completion, original Coffee/Cash Register routes, migration, Level 16 registry, approved Coffee and Radio. Tap checks caught a low drawer mount; the row was raised and two heads moved onto side edges. Rotation exposed a receipt mount grazing the casing; it was raised, and a five-angle behavioral regression now checks clearance. Final affected playthroughs and geometry passed. Native front/rear/underside/tablet renders were inspected. All 222 runtime source files match the tested cache; 457 of 458 baseline runtime/resource/scene/editor files remain identical, with only the shared bootstrap changed among existing files. See Logs/Register102Validation.json. Delivery is the Unity project; no APK requested or built. User confirmed testing passed and approved the redesign on November 12, 2026.
