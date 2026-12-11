# Pinball: 120-screw balance

Level 19, Vintage Arcade, stable ID `vintage-arcade-001`.

The user approved Pinball next after passing Soda Fountain testing. Reduce 204 screws to 120 across the original ten assemblies, with staggered mesh-seated mounts and room around the playfield hardware.

| Assembly | Screws |
| --- | ---: |
| Front lockbar | 6 |
| Score hood | 18 |
| Coin door | 12 |
| Ball return | 9 |
| Flipper drive | 9 |
| Playfield | 18 |
| Bumper bank | 15 |
| Score rear cover | 12 |
| Score circuit | 9 |
| Service base | 12 |

The long rectangular cabinet, seven-degree playfield slope, round hardware and cobalt/gold/chrome styling remain unchanged. Playfield heads surround the bumpers, flippers and ball. Hood heads stay above the display; coin entries remain readable. Mounts extend across the front, roof, rear, sides, playfield, internal decks and underside. Each projects onto its own rendered part. Ivory contrast rims remain collider-free.

Rear drive mounts sit below the bumper deck to prevent a drive/deck dependency loop. Playfield and bumper-bank assemblies retain upward release directions.

All five colors have 24 screws each, forming 40 complete orders. The hood and playfield use all five colors, with no color exceeding six heads on either assembly. Opening yellow/green orders differ from Soda's red/green. Only eight matching screws of either starting color are initially accessible. Removing the lockbar requires four waiting holes and exposes the next match. Hood, playfield and base branches cannot bypass it with four waiting holes. The authored route uses two free trays and no bonuses, peaking at four waiting screws.

New tags -1900 through -1905 retain layout and replay palette across resume, restart, retry and zero-move saves. Original seeds keep the exact 204-screw colors and unfinished progress.

The opening screen, approved boards, arcade backdrop/music, layout, prices, rewards, tools and persistent test coins are preserved.

## User test

1. Start a fresh Pinball attempt and confirm 120 screws. Existing unfinished attempts retain 204.
2. Rotate across the long playfield, hood, cabinet sides, rear and underside. Check flush mounts, readable score/coin slots and clear bumper/flipper/ball details.
3. Play with two free trays and judge the planning and pacing after Soda Fountain.
4. Leave and resume, then check retry, completion, rewards and PLAY from the arcade selector.

## Verification

All 17 distinct automated checks passed: eight new Pinball checks and nine targeted regressions. Coverage includes campaign/replay phone taps and tablet hints, independent rendered-surface/spacing audits, long rectangular cabinet and round bumper guards, clear bumpers/flippers/ball/display, collider-free contrast rims, drive/deck cycle guard, four-hole planning proof, rack/deep resume, restart, zero-move saves, loss/retry, rewards, exact 204-screw legacy colors and completion, original Pinball phone route and every-screw portrait/tablet views, migration, Level 19 registry, actual arcade PLAY click, approved Soda Fountain and Radio. Native front/rear/underside/tablet renders were inspected. All 234 runtime files match the tested cache; 469 of 470 baseline runtime/resource/scene/editor files remain identical, with only shared bootstrap additions among existing files. See Logs/Pinball120Validation.json. Delivery is the Unity project; no APK requested or built. User confirmed all testing passed and approved the redesign on November 13, 2026.
