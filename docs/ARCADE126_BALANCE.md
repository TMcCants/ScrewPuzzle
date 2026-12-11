# Arcade Cabinet: 126-screw balance

Level 20, Vintage Arcade, stable ID `vintage-arcade-002`.

The user approved Arcade Cabinet next after passing Pinball testing. Reduce 234 screws to 126 across the original twelve assemblies, with staggered mesh-seated mounts and clear screen, marquee and controls.

| Assembly | Screws |
| --- | ---: |
| Control deck | 6 |
| Marquee | 9 |
| Screen bezel | 12 |
| Coin door | 12 |
| Speaker panel | 6 |
| Monitor | 12 |
| Control electronics | 9 |
| Rear cover | 15 |
| Power supply | 9 |
| Game board | 9 |
| Cabinet shell | 18 |
| Lower service panel | 9 |

Mounts surround the CRT, cross the control apron and front edge, frame the marquee and coin door, and extend around the rear, sides, internal layers and underside. The joystick, buttons, screen artwork, ARCADE lettering and side planet badge remain clear. Every head seats on its own rendered part. Contrast rims remain collider-free. The control deck retains its upward release direction.

Five colors form 42 complete tray orders: red and blue have 27 screws each, the others have 24 each. Opening red/blue orders differ from Pinball's yellow/green. Only eight of either starting color are initially accessible. Removing the control deck requires four waiting holes and exposes the next matches. Other branches cannot bypass this with four waiting holes. The bezel, rear and shell mix all five colors. The authored route finishes with two free trays and no bonuses, peaking at four waiting screws.

New tags -2000 through -2005 persist the layout and replay palette across resume, restart, retry and zero-move saves. Original seeds retain the exact 234-screw colors and unfinished progress. Current hints use the reduced recipe; legacy saves retain the original hint route.

The approved plum/turquoise cabinet, screen, marquee, controls, arcade backdrop/music, opening screen, approved boards, layout, prices, rewards, tools and persistent test coins are preserved.

## User test

1. Start a fresh Arcade Cabinet attempt and confirm 126 screws. Existing unfinished attempts retain 234.
2. Rotate around the cabinet, rear and underside. Check flush heads, comfortable taps and clear screen, marquee, controls and side artwork.
3. Play with two free trays and judge the pacing and planning after Pinball.
4. Leave and resume, then check retry, completion, rewards and PLAY from the arcade selector.

## Verification

All 17 distinct automated checks passed, using the latest result per case: eight new Arcade checks and nine targeted regressions. Coverage includes campaign/replay phone taps and tablet hints, independent rendered-surface/spacing audits, clear screen/controls/marquee/side badge, collider-free contrast rims, physical dependencies and four-hole planning proof, rack/deep resume, restart, zero-move saves, loss/retry, rewards, exact 234-screw legacy colors and completion, original cabinet phone route and every-screw portrait/tablet views, cross-level save preservation, Level 20 registry, actual selector PLAY, approved Pinball and Radio. The legacy compatibility case needed a 420-second limit matching the existing dense-cabinet test; its isolated rerun passed with no gameplay changes. Native front/rear/underside/tablet renders were inspected. All 238 runtime files match the tested cache; 473 of 474 baseline runtime/resource/scene/editor files remain identical, with only shared bootstrap additions among existing files. The original cabinet model and thumbnail are unchanged. See Logs/Arcade126Validation.json. Delivery is the Unity project; no APK requested or built. User confirmed all testing passed and approved the full twenty-level difficulty curve on November 13, 2026. Launch-readiness review follows.
