# Level 24 — Tabletop Basketball

User approved Claw Machine testing and requested Tabletop Basketball next, preserving the opening screen and approved boards. This completes the planned six-board Vintage Arcade lineup.

## Board and planning

- Hardwood court with white markings, blue cabinet, ivory backboard, orange hoop, open white net, three seamed basketballs and a spring-loaded front plunger. Low transparent side guards retain the balls without hiding the court.
- 150 screws across thirteen assemblies; exactly 30 of each of the five colors and 50 three-screw tray orders. Major assemblies mix four or five colors; the small hoop mount uses three distinct colors.
- The hoop has three bolts attached to its actual mounting plate, not to net cords. The larger cabinet underside carries 21 fasteners. Court markings, basketballs and hoop center remain clear.
- Campaign opens blue/yellow. Only eight matches of each are initially accessible; the ninth matches sit behind the launcher on the ball return. Four other-colored launcher fasteners require waiting space. The small hoop can come off early but does not expose a matching screw or bypass that opening.
- Guards cover the court edges; the court covers the return and spring drive. The backboard/hoop enclose the scoring sensor, and the cabinet floor/return/court affect access to the power board. These are actual objects blocking removal, without arbitrary locks or added retaining tabs.
- Reference route uses two free color trays, no bonuses and at most four occupied overflow holes. Human testing establishes the difficulty.

## Progress and preservation

Stable ID vintage-arcade-006, after Claw Machine. Existing Level 23 winners unlock it without repeating earlier boards. Six persisted palette variants relabel screws and orders together, retaining zero-move and unfinished attempts. First clear remains 15 coins; ordinary replay 3.

Opening art, twenty-three approved model/recipe/art sets, controls, music, prices and rewards remain intact. Shared registry/navigation/bootstrap and HUD eligibility gain Level 24; normal Build and Run includes its scene. The shelf image is a native transparent render of this model. Test coins remain enabled. Live ads, purchases, persistent unused-tool inventory and the separately discussed eight-hole policy are outside this board delivery.

## Verification and device checks

All 31 distinct automated checks passed, using the latest result per case. Seven Basketball cases cover native mounts/spacing, opening/dependency proof, open hoop and bracket-only bolts, balanced six-palette recipes, portrait direct taps and tablet hints (campaign/replay), zero-move/rack/deep resume, progression/PLAY, loss/retry/rewards and tool/extra-tray persistence/reset. Twenty-four regressions cover all published PLAY cards, opening/home flow, navigation, profiles, bonus recovery/quantities, approved Claw Machine and welcoming Radio. Final evidence is recorded in Logs/BasketballValidation.json. Geometry work verified flush mesh mounts, independent physical dependencies, an open hoop center and clear court markings. Early hoop mounts were refined to a realistic three-bolt bracket and the remaining count moved to the cabinet underside before final checks.

1. Install the updated test APK while retaining existing saves. Confirm the approved opening screen and boards.
2. Complete Claw Machine and open Level 24 through Next or its arcade PLAY card. Confirm 150 screws.
3. Rotate above, around the backboard and underneath. Check head contrast, flush mounts, guard/court layers and comfortable taps.
4. Try two free color trays; judge the launcher opening and later return/spring/scoring planning. Check hints.
5. Check Home/resume with waiting screws, tools and extra trays; then retry/reset, completion, rewards and the campaign end state.

Desktop portrait/tablet tests do not establish Android hardware performance or Apple compatibility. User confirmed phone testing passed and approved the board. Never uninstall an existing game merely to bypass a signature mismatch without preserving local saves.

The Home continuation fixture now selects the newest registered level dynamically. A Claw Machine preservation run encountered an unexpected Unity test viewport change after 540x960 captures (the later screen width was 321); the isolated rerun passed without an approved-model or gameplay change. Both result files remain available as evidence.

## Android test delivery

Built with zero errors; actual APK size 66,244,957 bytes (about 66 MB). Verified minimum API 25, target API 36, ARM64, all 29 build scenes including Level 24, and the same Android debug certificate/package as the prior Claw Machine download. This is an internal testing APK, not the production store artifact. No physical installation was performed; no Android device was connected. Twelve Android SDK remote-source/manifest fetch warnings are recorded in Logs/BasketballBuildWarnings.json; the installed SDK built successfully. The new recipe compiler warning was removed and its balance test rerun passed.



November 14, 2026: user testing passed; Tabletop Basketball is approved. Collection polish is tracked separately in docs/VINTAGE_ARCADE_POLISH.md.

