# Spatial screw-color mix across the campaign

November 16, 2026. Following the approved Soda Fountain change, fresh attempts on the other 23 campaign boards use versioned spatial color assignments. Object models, screw counts, mounts, surface normals, blocking, opening artwork and layout are preserved. Radio retains three colors; the later boards retain five.

Assignments are authored against nearby heads on the same face and adjacent exposed parts. Across the 26 layouts (23 boards plus three Car replay variations), matching spatial neighbors fall from 543 to 180 across 2,901 audited pairs. Some matching neighbors remain where retaining physical dependencies and the approved planning route constrains placement. This does not promise different colors for every pair that happens to overlap in a rotated view.

For most levels 2–24, colors are exchanged only between physically equivalent heads: same assembly and part-cover dependencies, with screw-to-screw dependencies held fixed. Gumball additionally reorders heads within an assembly, accepting a swap only when the complete reference route still respects every actual part/head dependency. The corresponding reference route selects the same color on each move and releases every part at the same point. Existing tray orders, color totals, overflow trace and challenge are preserved exactly. Radio has a separate welcoming three-color mix and a zero-overflow reference route. Soda Fountain retains its separately approved mix unchanged.

The resource WorkshopSpatialColors.v1 is immutable save data. New runs include a version prefix in their signature, including zero-move saves. Legacy runs retain their exact old recipes, colors, orders and progress; they are not recolored during resume. Settings → Restart on a supported older layout starts the new mix, as does a fresh replay. Restart resets attempt effects and progress normally, without consuming unused inventory or lives. Older, denser legacy geometry is not forcibly replaced on resume.

Evidence: Logs/SpatialColorExport.json records the prior colors, poses, routes and exact save signatures. Logs/SpatialColorProof.json records neighbor comparisons, geometry and original/new rack peaks. Authoring uses a deterministic build-time search, not random runtime shuffling. Replay palette relabelings preserve color equality and tray counts.

## Validation

All 36 distinct Unity checks passed in the final result reports. Coverage includes 52 complete layout playthroughs across phone/tablet view sizes (23 boards plus three Car replay variations per size), mid-board resume on each route, 26 exact legacy save/color restores, six palette mappings, zero-move resume and explicit legacy Restart transitions. Shared Home/navigation, inventory, eight-hole/tool/recovery behavior and approved Soda mix regressions passed. Cash Register actual hint routes also passed on both view sizes.

The initial test collection was corrected to inspect detached screws through puzzle storage. A new removal order exposed a deep Cash Register fastener beyond the existing hint-view search angles. The hint helper now searches additional player-accessible rotations before giving up; manual pointer and actual hint routes pass without moving the screw. A local variable naming compile error was corrected before the final passing runs. Early successful board routes and the final late-board reruns together provide complete coverage; the final Gumball runs supersede the first mix.

Logs/SpatialColorsValidation.json records all reports and route coverage. Logs/SpatialColorHintProof.json independently checks all 26 preferred hint routes against real part/head dependencies. Logs/SpatialColorsCopyAudit.json confirms all 254 runtime/resource/scene content files match both tested copies and the APK builder. Of 516 pre-task runtime/resource/scene files, 513 remain byte-identical; only the bootstrap, save-signature property and hint framing change among existing files. Models, mounts, recipes, artwork and scenes are preserved.

The signed internal APK is Logs/UnscrewWonders-SpatialColors.apk, 66,270,395 bytes. Build succeeded with zero errors and twelve existing Android SDK source/manifest-fetch warnings. Package/signing certificate match the previous internal build; ARM64, minimum API 25/target 36, version 0.9.0/code 6 and all 29 scenes are verified. Physical phone installation/testing remains for the user.

## Device check

1. Start a fresh board, or use Settings → Restart on an unfinished current layout to see the new mix.
2. Rotate around the toy and compare nearby colors; screws and parts should remain in their approved positions.
3. Play with two free trays, use bonuses if desired, then leave and resume. Colors and progress should remain stable.
