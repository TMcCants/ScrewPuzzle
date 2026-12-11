# Level 21 — Skee-Ball

Prepared November 13, 2026. User approved Skee-Ball first, then Air Hockey, Claw Machine and Tabletop Basketball for Vintage Arcade. This delivery adds only Skee-Ball.

## Board

- Stable ID: vintage-arcade-003, after Arcade Cabinet. Existing Level 20 winners unlock it without replaying earlier boards.
- Long maple rolling lane and continuous curved launch ramp, oak rails, cherry-red casing, teal scoring face, ivory/red scoring rings, chrome trim and wooden balls. Score lettering stays clear.
- 132 authored screws on twelve assemblies; five colors, mixed across surfaces. Counts: 27 red, 27 blue, 27 yellow, 27 green and 24 purple.
- Physical layers: front apron covers ball-return service screws; rails cover lane-edge fasteners; the lane covers the return lid; scoring cheeks cover target fasteners; the target covers sensors. Uprights connect the scoring cabinet to the base. No arbitrary locks or extra retaining shapes.
- Campaign opens green/yellow. Only eight opening matches of each are initially accessible; the ninth matches require the front apron to come off. Its four other-colored fasteners create a four-hole planning step.
- Forty-four three-screw orders. Reference and hint routes use two free color trays and no bonuses. Five starting overflow holes remain under the current runtime.
- Saved palette variants 0–5 relabel both heads and orders together. Zero-move saves, resume and retry keep the selected palette. Replay remains 3 coins; first clear 15.

## Preserved scope

Opening art/startup, twenty approved board models/recipes, music, controls, prices, rewards and internal test coins remain intact. New art is a native transparent shelf render of this model. Shared navigation gains the scene and registry entry; HUD status backing also applies to Level 21 without changing older levels.

The newly discussed persistent unused-tool inventory, eight-hole maximum, rewarded-ad SDK and paid bundles are separate pending work; they are not implemented by this board delivery. No real purchases or live ads are enabled.

## Verification

All 29 distinct automated checks passed, using the latest result per case. Six Skee-Ball checks cover independently audited rendered mounts and spacing, native physical dependencies and the opening bottleneck, balanced six-palette recipes, progression migration, campaign/replay direct portrait taps and tablet hints, UI clearance, zero-move/rack/deep resume, retry/loss/rewards and selector PLAY. Twenty-three targeted regressions cover approved Arcade Cabinet, opening flow, profile milestones, bonus recovery/quantities and all published PLAY cards. Final source and build evidence is recorded in Logs/SkeeBallValidation.json. Unity portrait/tablet simulations are desktop coverage, not physical Android or Apple-device testing. Geometry and retry fixtures were reorganized to run their Play-mode bodies in separate iterators; reruns passed without a gameplay change. Early spacing and framing issues were corrected before delivery.

## Short device check

1. Install the test APK as an update; keep the existing app/save. Confirm the opening screen and earlier approved boards.
2. After completing Arcade Cabinet, enter Level 21 directly from Next or its PLAY card. Confirm 132 screws.
3. Rotate above, behind and underneath. Check readable colors, flush heads and comfortable taps.
4. Try the opening with two free color trays; check the apron/return, rails/lane and scoring layers, including hints.
5. Leave/resume with waiting screws, retry after a loss, then finish and verify rewards and the end-of-content state.

Phone installation and manual approval remain pending. Do not uninstall an existing installation to bypass a signature mismatch without preserving its local saves.

## Android delivery

APK built successfully with zero errors; actual APK size 65,867,321 bytes (about 66 MB). Package and Android debug certificate match the prior downloadable Level 20 build. Verified ARM64, minimum API 25, target API 36 and all 26 build scenes including Level 21. This is an internal testing APK, not a signed store release.

Fifteen build warnings were reviewed: twelve SDK source-list/remote-manifest fetch messages, two legacy/round icon deprecations and one existing OnMouse handler performance warning. No new mouse handlers were added. Build completed with the installed SDK; release warning cleanup and hardware performance checks remain open. See Logs/SkeeBallBuildWarnings.json.

User subsequently confirmed testing passed and approved Skee-Ball, requesting Air Hockey as Level 22 next.
