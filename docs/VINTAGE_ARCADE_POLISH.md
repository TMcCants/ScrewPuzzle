# Vintage Arcade collection polish

November 14, 2026. User approved all six boards individually and requested a collection polish pass while preserving the opening screen and approved board designs.

## Scope and finding

Preserve the six models, meshes, materials, mounts, screw counts, recipes, saved-layout identities, backgrounds, music and opening art. Preserve two free color trays and the existing economy, tools and life rules. This pass does not implement persistent unused-tool inventory or live rewarded ads.

The first-view rotation hint crossed Skee-Ball's header and Claw Machine's marquee. Move only Vintage Arcade's hint from layout y=430 to y=610, in the existing gap between the color trays and overflow holes. It remains non-interactive and disappears after rotation. Other collections retain their existing placement. No board model or screw placement changes.

Skee-Ball and Tabletop Basketball also touched the overflow row or its transparent touch area at the initial fitted view. Add small camera-fit margins in portrait and landscape, preserving model proportions and the zoom control. Skee-Ball's minimum half-width is now max(3.25, 5.7 × aspect in landscape or 5.1 × aspect in portrait); Basketball uses max(3.2, 5.6 × aspect in landscape or 5.2 × aspect in portrait). The other four arcade fits stay unchanged.

Two old collection checks still expected the original two arcade levels. Update them to the current six. Add complete portrait/tablet collection runs and focused coaching/gesture/zoom/settings/resume checks.

## Existing difficulty and color progression

| Level | Board | Screws | Assemblies | Opening trays | Red / blue / yellow / green / purple |
| --- | --- | --- | --- | --- | --- |
| 19 | Pinball Machine | 120 | 10 | Yellow / green | 24 / 24 / 24 / 24 / 24 |
| 20 | Arcade Cabinet | 126 | 12 | Red / blue | 27 / 27 / 24 / 24 / 24 |
| 21 | Skee-Ball | 132 | 12 | Green / yellow | 27 / 27 / 27 / 27 / 24 |
| 22 | Air Hockey | 138 | 12 | Blue / purple | 27 / 27 / 27 / 30 / 27 |
| 23 | Claw Machine | 144 | 13 | Red / green | 27 / 30 / 30 / 27 / 30 |
| 24 | Tabletop Basketball | 150 | 13 | Blue / yellow | 30 / 30 / 30 / 30 / 30 |

These are authored campaign layouts; replays retain their persisted palette mapping. Each color has a complete set of matching orders. Counts increase by six per board, but count alone is not a difficulty measurement. Human collection play remains the check for pacing and enjoyment.

## Verification

All 55 distinct checks passed using the latest result per case. Final automated results and preservation hashes are recorded in Logs/ArcadePolishValidation.json. The collection runs use real pointer removal, zero-move and rack saves, exact attempt restoration, earned unlocks, completion-button raycasts and the final return to the arcade selector. They also record head sizes, assisted tap diameters and peak overflow at 540x960 and 1280x800.

The focused UI checks inspect hint separation from trays, overflow and the toy at the initial fitted view; verify that dragging rotates without removing screws; check zoom/fit and settings pointer clicks; and resume a removed screw on every arcade board. Shared regressions cover colors, music, navigation, opening/home, bonuses and original saved layouts.

Desktop simulations do not establish physical Android performance, real touch comfort or Apple compatibility. Live ads are not used by these tests.

## Phone check

1. Confirm the opening and the six approved toys still look the same.
2. Start Skee-Ball and Claw Machine: the rotation hint should sit above overflow, clear of the toys, then disappear when turning.
3. Try rotation, zoom/fit, settings and Home/resume on an arcade board.
4. Check a level completion, Next, and Basketball's return to Vintage Arcade.
5. Judge whether the six-board sequence feels steadily more demanding without becoming tiring.

## Delivery and evidence

Signed internal Android APK: Logs/UnscrewWonders-VintageArcadePolish.apk, 66,245,177 bytes (about 66 MB). Build succeeded with zero errors. Twelve SDK remote-source/manifest fetch warnings remain; the installed SDK built successfully. Package and debug signing certificate match the prior test download. ARM64, minimum API 25, target API 36, version 0.9.0/code 6; all 29 build scenes included. No Android device was connected, so no physical installation was performed.

Hash audit preserved 513 of 516 existing runtime/resource/scene files. Only the shared coaching HUD and Skee-Ball/Basketball camera-fit bootstrap files changed. All approved model, mount, recipe and art files and the opening remain identical. Root source/resources/scenes match the isolated test/build copies. Test coins stay enabled.

The two complete collection routes ran before presentation fixes; final all-six UI/gesture/zoom/settings/resume checks and complete campaign/replay tap-throughs for the adjusted Skee-Ball portrait and Basketball portrait/landscape fits cover the final changes. Earlier failures remain in XML evidence and are superseded by passing reruns. One settings fixture initially clicked freshly enabled graphics in the same frame; it now waits one frame. An older isolated cache had stale count expectations/preview art and duplicate obsolete branding assets; it was refreshed and only that cache's duplicates were removed, followed by registry, artwork, tool and opening/navigation reruns.

