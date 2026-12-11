# Music Room board 9: Concert Harp

December 3, 2026. Trumpet passed user phone testing and was confirmed as a difficulty step up from Violin. The user authorized Harp next, explicitly requested increasing difficulty, and asked about a sixth color or another challenge.

## Design and progression

The harp has a maple pillar and curved neck, two independently removable string banks, a spruce soundboard, a soundbox shell, tuning gears and seven pedals. Twelve removable assemblies carry 135 screws. The pillar hides a staged action mechanism: face → sleeve → action rods → regulation links → pedal mechanism. The neck face hides the core, then tuning gears. Removing the string banks reveals further soundboard mounts. Back mounts require turning the harp.

Stable level ID: music-room-009. Board ID: harp. Internal registry number 51; visible label MUSIC BOARD 9. Completing Trumpet opens Harp. Trumpet's Next button enters Harp, and Harp returns to Music Room, which now has nine playable boards. Existing level identities, saved run formats, original Seaside access and numeric cosmetic milestones stay stable.

## Difficulty decision

Keep five colors for this board. Introducing a sixth color would also change unmatched-color pressure and phone readability; it should receive a separate controlled playtest, with old boards and saved palettes preserved. Harp instead introduces a deeper mechanical reveal chain and uses all five colors within every assembly.

| Measure | Approved Trumpet | Harp |
| --- | --- | --- |
| Screws | 126 | 135 |
| Initially inaccessible screws | 34 | 72 |
| Maximum covering parts on one fastener | 3 | 4 |
| Colors in each assembly | 4–5 | 5 |
| Peak waiting screws on either authored route | 4 | 4 |

Both pillar-first and neck-first routes obey the exported physical part and screw blockers and use two free trays without bonuses. All five colors occur 27 times; 45 trays clear them. The spatial neighbor audit has no same-color neighbor pairs among 183 measured pairs.

Overflow pressure is not the claimed increase: the Harp routes spend fewer moves at four waiting screws (51/39) than Trumpet (54/64). The new challenge is layered access and color mixing; human phone feedback is needed to judge whether the overall difficulty increase feels right. See Logs/HarpDifficultyComparison.json and Logs/HarpRecipeProof.json.

## Verification

All 23 final targeted checks passed: Logs/HarpFullTests.xml (12) and Logs/HarpControlsProgressTests.xml (11). Phone pointer taps and tablet replay hints each cleared all 135 screws, using two free trays and no bonuses with no lives lost. Both restored the same attempt and rack when resumed with four waiting screws and deeper in the puzzle. Actual completion buttons returned to Music Room showing nine-of-nine in the isolated test saves.

Rendered-surface mounts and spacing passed for every assembly. Both authored routes obeyed all measured part and screw blockers. The geometry audit verified that every pedal mechanism fastener remains beneath all four stages of the pillar mechanism. Catalog tests covered Trumpet gating, real swipes to the card, actual PLAY clicks and all six saved replay palettes. Control tests covered framing, coaching/overflow clearance, drag without removing screws, zoom, Fit Toy, settings, hint input and saved attempts on phone and tablet.

Progression checks verified the original fresh-player gate, Violin → Trumpet → Harp successors, the approved Trumpet palette route, unfinished Trumpet runs remaining the Continue destination, previous 50-board winners receiving Harp, persistent earned access, and migration preserving Seaside runs and currency. Test PlayerPrefs were isolated from the user's game.

Preservation: 1,423 of 1,435 baseline files are byte-identical. The twelve expected changes add navigation/progression and adjust existing test expectations. No baseline files are missing and no unexpected changes were found. Approved Violin and Trumpet bootstraps, models, recipes, scenes and thumbnail art are unchanged. All twelve affected runtime, scene and thumbnail files match both tested and built copies. See Logs/HarpPreservation.json and Logs/HarpCopyAudit.json.

Screenshots: docs/art/MusicRoom_Harp_Phone.png and MusicRoom_Harp_Tablet.png. The catalog thumbnail is rendered from the live model. Android build verification is recorded separately. Human phone review is pending.


Android test APK: Logs/UnscrewWonders-Harp.apk, 85,152,824 bytes. Build succeeded with zero errors and 13 toolchain warnings. All 58 scenes include Harp. Package, ARM64, API 36 target and signature checks passed; the signing certificate matches the approved Trumpet test APK. SHA-256: 054E737A1AF1AF48D0987100D79FD55714B1EF4C46138B2AD1FB17C96D43F802. See Logs/HarpApkVerification.json and Logs/HarpValidation.json.


December 4, 2026: User reported thoroughly testing all current boards and deferred small issues to actual-user testing. The user confirmed the goal of twelve boards per collection and authorized Clarinet as Music Room board 10. No specific new Harp difficulty comparison or itemized issue list was supplied. Existing approved content stays preserved.


December 4, 2026: User reported a cap hiding the final screws. Tuning-gear rings and pedal action caps now have wider center openings, preserving the screw mounts and saved-run signature. See [final-row visibility fix](HARP_FINAL_ROW_VISIBILITY_FIX.md).
