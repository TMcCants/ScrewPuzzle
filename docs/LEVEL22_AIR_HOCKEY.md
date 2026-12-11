# Level 22 — Air Hockey

User requested Air Hockey after approving Skee-Ball. This adds Level 22 to Vintage Arcade and preserves the opening screen and twenty-one approved boards.

## Design and planning

- Navy cabinet, coral rebound rails, chrome legs and a white perforated playing field. Painted circles/lines, two strikers, a puck and an electronic score display keep the table recognizable. Decorations do not create arbitrary locks.
- 138 screws across twelve assemblies; 27 red, 27 blue, 27 yellow, 30 green and 27 purple. Large assemblies mix all five colors; every assembly has at least four. Forty-six three-screw orders.
- Blue/purple opening orders. Only eight of each opening color are initially accessible. The near goal apron has four other-colored screws; removing it exposes the ninth matches inside the near puck return. Other initially free parts cannot bypass that opening with four waiting holes.
- Rails cover playing-field edge fasteners; the field covers the air chamber; the chamber covers return channels and blower. The far return, side cabinet and service floor also affect access to the power unit. These converging real layers add planning without a large increase in count from Skee-Ball's 132.
- Reference route peaks at four overflow holes with two free color trays and no bonuses. Physical, color and hint tests establish solvability; human testing establishes the difficulty.
- Fasteners sit against actual rendered meshes, with narrow collider-free dark/ivory head rims. The field markings, strikers and puck remain clear.

## Progress and preservation

Stable identity vintage-arcade-004; follows Skee-Ball without requiring earlier winners to replay. Six persisted palette variants relabel heads and orders together. Zero-move saves, rack/deep resume, retry and campaign/replay rewards follow the established system.

Existing model/recipe/art files are preserved. Shared registry, navigation, bootstrap and HUD eligibility gain Level 22; the normal Unity build list includes its scene. The shelf image is a transparent native render of the actual table. Internal test coins remain enabled.

This board delivery does not implement live rewarded ads, billing, paid bundles or the separately discussed persistent-tool/eight-hole policy. Those remain separate work.

## Verification and phone checks

All 31 distinct automated checks passed. Seven Air Hockey cases cover native rendered mounts/spacing, real blocking and opening proof, six-palette recipe balance, portrait direct taps and tablet hints (campaign/replay), zero-move/rack/deep resume, unlock/migration/PLAY, loss/retry/rewards and tool/extra-tray save/reset. Twenty-four regressions cover all published PLAY cards, opening flow, navigation, profiles, bonus recovery/quantities, approved Skee-Ball and welcoming Radio. Final source/build evidence is recorded in Logs/AirHockeyValidation.json. Desktop portrait/tablet simulations do not establish physical Android performance or Apple compatibility.

1. Install the updated test APK while retaining existing saves. Confirm the opening screen and approved boards.
2. Complete Skee-Ball and open Air Hockey through Next or the arcade PLAY card. Confirm Level 22 and 138 screws.
3. Rotate around both goals, sides, legs and underside. Check flush heads, readable colors and comfortable taps.
4. Play with two free color trays. Judge the goal/return opening and later rail/field/chamber/power planning. Hints should remain usable.
5. Check Home/resume with waiting screws, tools/extra-tray resume, retry/reset, completion and rewards.

Human approval and physical phone testing are pending. Never uninstall an existing game just to bypass a signature mismatch without preserving its local saves.

## Android test delivery

APK built with zero errors; actual APK size 65,987,631 bytes (about 66 MB). Verified minimum API 25, target API 36, ARM64, all 27 build scenes including Level 22, and the same Android debug certificate/package as the prior Skee-Ball download. This is an internal testing APK, not the production store artifact. Build warnings are recorded separately in Logs/AirHockeyBuildWarnings.json. Hardware playtesting and human difficulty approval remain pending.

The 13 build warnings were reviewed: twelve SDK repository-list/remote-manifest fetch messages and one existing OnMouse-handler performance warning. Build completed with the installed SDK; no new mouse handlers or advertising SDKs were introduced. Release warning cleanup and physical-device performance checks remain open.

User confirmed testing passed and approved Air Hockey; Claw Machine requested as Level 23 next.
