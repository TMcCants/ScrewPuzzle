# Music Room board 11: Music Box

December 4, 2026. User confirmed the Harp cap issue was fixed, liked the Clarinet, and authorized Music Box next with increasing difficulty.

## Design and progression

A walnut music box with a removable carved lid, brass latch, inlaid musical notes, butterfly winding key, pinned cylinder, steel comb and clockwork train. Eighteen removable assemblies carry 162 screws. Both the top mechanism and front winding train must be explored: the stop lever holds the clockwork bed until the winding mechanism is released. The cabinet base is the finale.

Stable ID music-room-011, board ID music-box, internal registry number 53, visible label MUSIC BOARD 11. Clarinet completion unlocks Music Box. Clarinet's Next button opens Music Box; Music Box returns to Music Room with eleven playable boards. Reel-to-Reel Recorder remains planned for board 12. Existing level IDs, saved-run formats, Seaside access and numeric cosmetic milestones are retained.

## Difficulty and fairness

Five colors are used in every assembly. Both lid-first and front-first routes obey the measured physical blockers and finish using two free trays without bonuses. Each direct route and hint route stays within four waiting screws. The intended difficulty step comes from deeper, interlocked mechanisms and fewer initially exposed fasteners, with 144 of 162 initially covered compared with 92 of 153 on Clarinet. All-fastener geometric reachability is checked before authoring colors; there are no dependency cycles.

There are 54 matching trays, with color totals 33/33/33/30/33. Spatial assignment has 2 matching-color pairs among 159 measured neighboring pairs. Route pressure and dependency measures are recorded in Logs/MusicBoxDifficultyComparison.json and Logs/MusicBoxRecipeProof.json. Human phone feedback must confirm the perceived difficulty.

## Visibility and verification

The fitted initial view includes the whole box and winding key. Colored screw faces are sampled against all rendered geometry belonging to each assembly, including decorative geometry. This extends the regression coverage introduced by the Harp cap defect. Harp's corrected geometry and saved-attempt regression remain in the test selection.

All 36 final targeted checks passed: Logs/MusicBoxFinalTests.xml (15) and Logs/MusicBoxControlsProgressTests.xml (21). The phone tap route and tablet hint route each cleared all 162 screws with two free trays, no bonuses and no lives lost. Both resumed the same attempt and rack with four waiting screws and later in the puzzle. Actual completion buttons returned to Music Room showing eleven-of-eleven in isolated test saves.

All eighteen assemblies passed rendered-surface mount and spacing audits plus 1,296 colored-face samples against owned rendered geometry, including decorative parts. Both authored routes obeyed all measured blockers. The shared stop lever was verified to cover the clockwork bed. The preserved Harp final-row visibility tests and 86-removal pre-fix saved-attempt fixture passed.

Phone and tablet catalogs verified the Clarinet gate, real scrolling and PLAY clicks, and six saved palette/hint permutations. Controls checks covered the complete fitted model including winding key, coaching and overflow clearance, dragging without removal, zoom, Fit Toy, settings, hint input and saves. Progression checks covered the original fresh player, previous Music Room successors and palette route, an unfinished Clarinet remaining the Continue destination, previous 52-board winners receiving Music Box, retained earned access and migration preserving Seaside runs/currency.

Preservation: 1,463 of 1,479 baseline files remain byte-identical. The sixteen expected pre-existing file changes add navigation/progression and update test expectations. No files are missing and no unexpected changes were found. Violin, Trumpet, Harp (including its cap fix) and Clarinet model, recipe, bootstrap, scene and thumbnail assets are unchanged. All twelve affected runtime/scene/thumbnail files match tested and built copies. See Logs/MusicBoxPreservation.json and Logs/MusicBoxCopyAudit.json.

Android test APK: Logs/UnscrewWonders-MusicBox.apk, 85,343,956 bytes. Build succeeded with zero errors and 13 existing toolchain warnings. All 60 scenes include Music Box. Package, ARM64, API 36 target and signing-certificate checks passed against the Harp visibility-fix APK. SHA-256: 4D6D84FEC6385811A72D3F65CD43192C37E2E302D9CEA65FB20A8705B7072B1D. See Logs/MusicBoxValidation.json.

Screenshots: docs/art/MusicRoom_MusicBox_Phone.png and MusicRoom_MusicBox_Tablet.png. MusicRoom_MusicBox_Mechanism_Inspection.png is an authoring inspection with selected covers hidden, not a saved gameplay checkpoint. The catalog thumbnail comes from the live model. Human phone approval is pending.


December 4, 2026: User loves Music Box and authorized Reel-to-Reel Recorder. Music Box is phone-approved and now continues to board 12.
