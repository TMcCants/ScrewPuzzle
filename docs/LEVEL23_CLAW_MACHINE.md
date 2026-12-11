# Level 23 — Claw Machine

User approved Air Hockey testing and requested Claw Machine next, preserving the opening screen and all approved boards.

## Board and planning

- Raspberry cabinet with cream window trim, mint details, clear glass, chrome gantry/claw, a joystick/button console, prize flap and three plush bears. The marquee reads PRIZE TIME.
- 144 fasteners across thirteen assemblies and 48 three-screw orders. Counts: 27 red, 30 blue, 30 yellow, 27 green and 30 purple. Every assembly mixes at least four colors; major assemblies mix all five.
- Campaign opens red/green. Only eight matches of each are initially accessible. Four other-colored control-console fasteners must wait in overflow before the console can expose the ninth matches at the prize-chute guide. Other initially free parts cannot bypass that four-hole step.
- Console and chute overlap the bottom window frame; marquee and base cover side-frame screws. The front glass and rear panel enclose the gantry, the gantry/canopy cover the carriage, and the lower cabinet shields the power supply. The prize platform also depends on actual surrounding parts.
- Transparent glass has its own lightly tinted/reflection shader and real mesh colliders. A visible interior screw behind closed glass is physically blocked. Removing the window frame removes its glass. No arbitrary locks, added retaining tabs or peeking.
- Frame fasteners stay on the borders; plush faces, claw fingers, joystick, button and lettering stay clear. Collider-free dark/ivory head rims preserve contrast.
- The reference route uses two free color trays, four overflow holes at its peak and no bonuses. Human testing establishes the difficulty; counts and native solves establish solvability.

## Progress and preservation

Stable ID vintage-arcade-005, after Air Hockey. Existing Level 22 winners unlock it without replaying previous boards. Saved palette variants 0–5 relabel both fasteners and orders together; zero-move and unfinished attempts retain their variant. First clear earns 15 coins, ordinary replay 3.

The opening screen and twenty-two approved model/recipe/art files are preserved. Shared registry, navigation, bootstrap and HUD eligibility gain Level 23; normal Build and Run includes the new scene. The shelf image is a transparent native render of this model. Test coins remain enabled.

Live ads, real-money bundles and the separately discussed persistent-tool/eight-hole policy are not implemented by this board delivery. Current bonus behavior is preserved.

## Verification and device checks

All 31 distinct automated checks passed, using the latest result per case. Seven Claw Machine checks cover native mounts/spacing and real glass blocking, opening/dependency proof, six-palette balance, portrait direct taps and tablet hints (campaign/replay), zero-move/rack/deep resume, unlocks/PLAY, loss/retry/rewards and tool/extra-tray persistence/reset. Twenty-four regressions cover opening flow, all published PLAY cards, navigation, profiles, bonus recovery/quantities, approved Air Hockey and welcoming Radio. Evidence is recorded in Logs/ClawMachineValidation.json. Initial geometry checks caught upward console mounts behind the cabinet and a chute guide behind the window; mounts/guide were moved to real exposed front surfaces so the physical dependency graph clears. The framing was reduced before final tests to clear the overflow rack and status strip.

1. Install the test APK while retaining existing saves; verify the approved opening screen and boards.
2. Finish Air Hockey and enter Level 23 through Next or its arcade PLAY card. Confirm 144 screws.
3. Rotate around the cabinet, canopy, rear and underside. Check clear glass, readable heads, flush mounting and comfortable taps.
4. Try two free color trays; judge the console/chute opening and the window/gantry/carriage planning. Confirm interior screws remain blocked until the real covering parts come off.
5. Check Home/resume with waiting screws, tool and extra-tray persistence, retry/reset, completion and rewards.

Desktop portrait/tablet simulations do not establish physical Android performance or Apple compatibility. Hardware testing and human approval remain pending. Never uninstall an existing game merely to bypass a signature mismatch without preserving local saves.

A home-screen regression initially failed because the old fixture cleared unfinished saves only for the original six boards. Continue correctly found the new Claw Machine save. The fixture now captures/clears/restores every campaign level and the optional lab, explicitly verifies continuing Claw Machine, and passed all three home checks on rerun. No home-screen runtime workaround was made.

## Android test delivery

Built with zero errors; actual APK size 66,143,127 bytes (about 66 MB). Verified minimum API 25, target API 36, ARM64, all 28 build scenes including Level 23, and the same Android debug certificate/package as the prior Air Hockey download. This is an internal test APK, not the production store artifact. Physical installation was not performed; no Android device was connected. Build warnings are recorded in Logs/ClawMachineBuildWarnings.json.

All 13 build warnings were reviewed: twelve SDK repository/manifest fetch messages and one pre-existing OnMouse-handler performance warning. No new mouse handlers or ad SDKs were introduced. Build completed using the installed SDK; release build-warning cleanup and physical-device performance verification remain open.

User confirmed testing passed and approved Claw Machine; Tabletop Basketball requested as Level 24 next.
