# Music Room board 10: Clarinet

December 4, 2026. The user authorized Clarinet as board 10, retaining the twelve-board collection goal and increasing-difficulty direction. Five colors are retained; no sixth color is added to approved content.

## Design and progression

The ebony clarinet has silver upper and lower key cups, removable bridges, linkage, springs and tone sleeves, a hollow bore with real tone holes, a mouthpiece and reed, an open flared bell, a shared register action and rear thumb rest. Fifteen assemblies carry 153 screws. Upper and lower key chains must both be explored to uncover the shared register action. Rear bore mounts require turning the instrument.

Stable ID music-room-010, board ID clarinet, internal registry number 52, visible label MUSIC BOARD 10. Harp completion unlocks Clarinet. Harp's Next button enters Clarinet; Clarinet returns to Music Room, which now has ten playable boards. Existing saves, identities, Seaside access and numeric cosmetic milestones stay stable. Music Box and Reel-to-Reel Recorder remain planned boards 11 and 12.

## Difficulty

| Measure | Harp | Clarinet |
| --- | --- | --- |
| Screws / assemblies | 135 / 12 | 153 / 15 |
| Initially blocked screws | 72 | 92 |
| Maximum covering assemblies on a fastener | 4 | 5 |
| Colors in every assembly | 5 | 5 |
| Authored route peak waiting screws | 4 | 4 |

Both upper-first and lower-first routes obey the measured geometry and stay within four waiting screws using two free trays and no bonuses. The intended increase comes from deeper, shared dependencies and turning to expose rear mounts. Time at four waiting screws is not consistently higher; phone feedback must confirm the overall difficulty feel. See Logs/ClarinetDifficultyComparison.json and Logs/ClarinetRecipeProof.json.

## Verification

All 28 final targeted checks passed: Logs/ClarinetFullTests.xml (12) and Logs/ClarinetControlsProgressTests.xml (16). Phone pointer taps and tablet replay hints each cleared all 153 screws using two free trays, no bonuses and no lives lost. Both resumed the same attempt and rack with four waiting screws and deeper into the puzzle. Actual completion buttons returned to Music Room showing ten-of-ten in isolated test saves.

Every assembly passed rendered-surface mounting and spacing audits. Both authored routes obeyed the measured part and screw blockers. Every tone-sleeve fastener was verified beneath five covering assemblies, including the shared register action. Phone and tablet catalog tests verified the Harp gate, real swipes, actual PLAY clicks and all six saved palettes. Controls covered framing, coaching/overflow clearance, drag without removal, zoom, Fit Toy, settings, hint input and resume.

Progression checks covered fresh players, prior Music Room successors, original palette routes, unfinished Harp attempts remaining the Continue destination, previous 51-board winners receiving Clarinet, retained earned access and migration preserving Seaside runs and currency. Tests used isolated PlayerPrefs.

Preservation: 1,441 of 1,455 baseline files are byte-identical. Fourteen expected changes add navigation/progression and update existing test expectations. No baseline files are missing and no unexpected changes were found. Violin, Trumpet and Harp bootstraps, models, recipes, scenes and thumbnails are unchanged. All twelve affected runtime, scene and thumbnail files match both tested and built copies. See Logs/ClarinetPreservation.json and Logs/ClarinetCopyAudit.json.

Android test APK: Logs/UnscrewWonders-Clarinet.apk, 85,227,814 bytes. Build succeeded with zero errors and 13 toolchain warnings. All 59 scenes include Clarinet. Package, ARM64, API 36 target and signature checks passed; the signing certificate matches the Harp test APK. SHA-256: 47C88E460FC215CDBAC381D3220B022F70FDA24E05C76CCBCAEC2079D51F5A69. See Logs/ClarinetApkVerification.json and Logs/ClarinetValidation.json.

Screenshots: docs/art/MusicRoom_Clarinet_Phone.png and MusicRoom_Clarinet_Tablet.png. The thumbnail is rendered from the live model. Human phone review is pending.


December 4, 2026: User confirmed the harp issue is fixed, likes the clarinet and authorized Music Box as board 11.
