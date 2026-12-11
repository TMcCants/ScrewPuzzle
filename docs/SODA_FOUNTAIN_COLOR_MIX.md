# Soda Fountain color distribution

November 16, 2026. User found large same-color clusters and requested a more varied distribution on the Soda Fountain.

Keep all 114 screw mounts, ten assemblies, cherry/ivory/chrome styling, physical blocking, contrast rims and five colors. Change the color assignments, corresponding tray orders and reference route for fresh attempts. Other boards and the opening are preserved.

The prior layout had 44 matching pairs in a 204-pair spatial-neighbor audit. The new layout has zero matching pairs in that same audit. The audit uses nearby heads on each face and adjacent exposed parts, not just total counts per assembly. It checks all six saved palette mappings. This is a spatial mixing rule; it does not claim that any two screws projected close together from every possible angle have different colors.

Counts stay red 24, blue 24, yellow 24, green 21 and purple 21, with 38 complete tray orders. Opening red/green orders, eight initially accessible matches of either starting color, and four waiting screws to release the taps are retained. All assemblies contain at least four colors. New phone and tablet campaign/replay routes complete using two free trays and at most four overflow holes. No bonuses are required.

Games opened without an unfinished save use seeds -1810 through -1815. Existing -1800 through -1805 games retain their exact original 114-screw colors, orders, route and progress. Original 198-screw saves also remain supported. Reloading an unfinished game does not reroll it. Soda Fountain's Settings → Restart explicitly replaces an older 114-screw attempt with the new mix; it resets that attempt's progress and expansion as Restart normally does, preserving unused inventory, coins and lives. Other boards retain the existing Restart behavior. Completing an old game and choosing Replay also starts the new mix.

## Verification

All 24 distinct checks passed. These include spatial mixing across six palettes; old/new color balance and opening proof; phone direct taps and tablet hints for new campaign/replay layouts; four-hole/deep resume, restart, rewards and loss/retry; old 114-screw campaign/replay completion; original 198-screw save completion; old colors staying stable on resume; the real Settings Restart transition; unchanged Car restart and inventory spending; opening/home, bonus purchases, navigation and Radio regressions.

Evidence: Logs/SodaColorRecipeProof.json, SodaColorAdjacency.json, SodaColorsValidation.json and the four SodaColors*.xml result reports. Native before/after previews are in Logs/SodaColorsBeforeFront.png and SodaColorsAfterFront.png, with rear/underside views. The initial compile caught and corrected a constructor-array initialization error before the passing validation. Final whitespace cleanup does not change behavior.

Only three existing runtime files change: the Soda recipe, its version selector and the shared bootstrap's Soda selection/restart branch. No model, mount, scene, artwork, opening, inventory, life or price files change. The reference route is authored and saved; this is not an unchecked random shuffle at runtime.

## Phone check

1. On an older Soda Fountain attempt, choose Settings → Restart to see the new mix immediately. Resume without Restart should keep the saved colors.
2. Rotate around the hood, taps, drip tray, rear and underside. Look for fewer color patches and clear red screws on the red body.
3. Try two free trays; check Home/resume and completion. Judge the visual variety and planning.

## Android test download

Logs/UnscrewWonders-SodaColors.apk is 66,254,461 bytes (about 66 MB). The build succeeded with zero errors; twelve existing Android SDK remote-source/manifest-fetch warnings remain. APK signing, existing package/debug certificate, ARM64, minimum API 25/target 36, version 0.9.0/code 6 and all 29 scenes are verified. No physical installation was performed; phone review remains pending.
