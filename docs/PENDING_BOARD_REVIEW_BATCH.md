# Combined board-review release tracking

**December 11: the user requested the next release. Internal-testing version 14 (0.9.8) is built, verified and ready for upload.** Earlier hold instructions below are historical; the consolidated build is now authorized. No Play Console upload or publishing has occurred yet.

## Current checklist (December 11)

- Guided first-board Radio tutorial; Skip and replay through Settings > How to Play.
- Stronger tutorial contrast: dark teal panel, cream/gold text and clearer controls.
- Phone and Countertop Scale numbers: front-facing only and hidden behind solid model parts.
- Whac-A-Mole: accessible deck screws above the retained mesh. The purple Cabinet Shell rail intentionally blocks its covered front-row screws until that shell is removed; focused before/after verification passed.
- Dance Arcade: platform screws on top of arrow tiles, with clearance from arrows and neighboring trim; platforms release with their owned fasteners.
- Grand Piano: exposed interior tuning-rail mounts and corrected frame/action/case-edge overlaps.
- All-board decorative-overlap corrections: all 60 boards / 7,443 screws checked; visibility and original physical-dependency checks passed, plus 120 native solution/save-resume replays. Screw IDs, colors, counts, tray orders and save format are preserved.
- Still unresolved: the earlier Clock-number report needs a board/level identification or screenshot; no Clock model has been guessed or changed.
- Deferred by the user: automatic ads incorrectly granting bonuses. This has not been fixed or silently included. Repeat rewarded ads were confirmed working.

Keep the existing version-10 Store/purchases and optional reward ads in place. Hold all Android builds and publishing until the user finishes the board review and requests the consolidated release. Existing version 11–13 bundles are not the final combined update.

The user is reviewing all boards on version 10 and wants one consolidated update after that review. Hold further Android release builds until they finish/request the consolidated build. Existing combined version 13 AAB predates the Whac-a-Mole deck change and is not the final review batch.

Pending changes already in source:
- Guided first Radio tutorial, replay through Settings > How to Play.
- Dark teal tutorial card, cream/gold text and clearer buttons.
- Front-only/occlusion visibility for Phone and Countertop Scale labels.
- Whac-a-Mole: retain the mesh/five-hole deck and expose its accessible fasteners on the upper surface. Its cell triangles were inward-facing, causing top-down mount rays to land on the lower surface. Reverse winding so upper-surface fastener mounting is correct. Keep names, palette, counts, five wells, and recipe identity intact.

Repeat rewarded ads were confirmed working by the user. Automatic bonus grants are deferred by user instruction and remain unchanged.

- Dance Arcade: keep the arrow blocks on their platform assemblies and move each platform's 12 fasteners onto the tile tops (3 per tile), away from the raised arrow centers. Preserve screw IDs, colors, counts and recipes. Existing removed-screw actions should still map to the same screws; pad assemblies release after their own fasteners are cleared.

Whac-a-Mole verification: both full 150-screw completion tests passed (phone taps and tablet hints, original and alternate palette routes), including resume at removed counts 4, 68 and 111. The legacy snapshot fixture was updated only for Play Deck heads deliberately moving upward by 0.16 local units; all other saved positions and actions remain strict. No release bundle was rebuilt.

Dance Arcade verification: both 120-screw original/alternate palette routes passed real tap, surface-mount, resume and completion checks. Legacy Car/Whac snapshot compatibility passed for all 18 snapshots, allowing only the intended Whac deck height correction. Results: Logs/ExposedScrewFinalTests.xml (the separate long preview fixture reached its 180-second runner timeout and was replaced with a focused mount-detail fixture).

Final visual check: the focused Dance tile mounting test passed (Logs/DanceMountPreviewTests.xml), verifying 12 exposed accessible heads per platform and 120 total screws. Detail render: Logs/Dance-PadMounting-Detail.png. Actual late-board Whac render at 111 cleared: Logs/Whac-ExposedHeads-LateBoard.png. No Android bundle has been generated for these board-placement changes; wait until the review is finished.

Grand Piano (level 30): move inner string-bank fasteners onto supported exposed bronze tuning rails, clear the harp/frame/lid and lower action mounts from incidental decorative obstructions, and align curved case mounts with their actual surface normals. Preserve all 144 screw identities/colors, 15 assemblies, recipes and saved-action mapping. Added rendered-mesh visibility checks covering both solution routes, including decorative meshes without gameplay colliders. Final gameplay and geometry validation is in progress; no Android release build generated.

Final Grand Piano verification passed: both-route rendered-head visibility audit, geometry/surface/spacing checks, full normal-tap phone completion with resume, and alternate-route completion with mid-game resume and correct first-clear wallet reward. Results: Logs/GrandPianoInteriorFinalTests.xml (three passing checks; superseded alternate wallet expectation) and Logs/GrandPianoAlternateFinalTests.xml (corrected alternate check passed). All four targeted checks are now green. Interior preview: Logs/GrandPiano-ExposedInterior-Detail.png. No Android release built.

Cross-board visibility review: all 60 current boards (7,443 screws) were inspected. Source includes guarded supported mount corrections and localized trim clearances, retaining IDs, colors, counts, assemblies, tray orders and save format. All 120 native saved-action solution replays (fresh/replay variation per board), with a halfway leave-and-resume checkpoint in each, passed (Logs/AllBoardsFastenerRegressionTests.xml; Logs/AllBoardsFastenerSaveReplays.json). The six refined boards also passed exact physical dependency and reset-pose checks. A final maximal-exposure visibility check is running with only each screw's mandatory prerequisites removed. No Android bundle or release generated. See docs/ACCESSIBLE_FASTENER_VISIBILITY_REVIEW.md.

Final cross-board validation passed: all 60 boards / 7,443 screws have zero findings in the rendered-geometry head checks, including each head's maximal-decoration/minimal-prerequisite state. Exact physical cover dependencies, save identities and corrected reset poses are unchanged (Logs/AllBoardsFinalVisibilityTests.xml; Logs/AllBoardsExposedFastenerAudit.json). All 120 native solution/save-resume replays passed separately. Source includes 436 guarded mount adjustments and localized decorative clearances around 76 heads. Keep these with the combined review update; no Android build or release was created.

December 11 release preparation complete: version 14 (0.9.8), signed with the existing upload key, verified and ready for internal-testing upload. Canonical file and instructions: docs/COMBINED_RELEASE_14.md. No Play Console upload or publishing has been performed.
