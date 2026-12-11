# Music Room board 8: Trumpet

December 3, 2026. Violin passed the user's phone review. The user authorized Trumpet next and explicitly requested increasing difficulty as the collection advances.

## Design and progression

The trumpet is a brass instrument with an open flared bell, rolled bell lip, silver mouthpiece, pearl valve buttons, upper and lower valve casings, leadpipe, main tuning slide, individual valve slides, return bow, piston bank, water key and bell stays. Twelve removable assemblies carry 126 screws. The casings reveal the silver pistons; slides and piping physically cover further mounts. All screw mounts sit on rendered surfaces.

Stable level ID: music-room-008. Board ID: trumpet. Registry number 50 remains internal; the player sees MUSIC BOARD 8. Violin completion opens Trumpet. Violin's Next button enters Trumpet; With Harp added, Trumpet's completion continues to Harp; Harp returns to Music Room, which now has nine playable boards. Existing IDs, saved run formats, original Seaside access and numeric cosmetic milestones remain unchanged.

## Difficulty progression

| Measure | Approved Violin | Trumpet |
| --- | --- | --- |
| Screws | 108 | 126 |
| Colors per removable assembly | 3 | 4–5 |
| Authored route peak waiting screws | 3 | 4 on both routes |
| Verified opening options | One authored route | Valve buttons or leadpipe |

Trumpet has 34 initially inaccessible screws. Both authored routes obey the exported physical part and screw blockers and retain two free trays with no bonuses. Color assignments are balanced across five colors (24/27/24/27/24), with 42 matching trays. All six replay palette permutations preserve the routes. Spatial color placement avoids long same-color clusters; the geometry neighbor audit has 6 matching pairs among 161 neighboring pairs.

These measures establish a deliberate difficulty increase; phone feedback still determines whether the overall feel is right. Future boards should add planning across assemblies and dependency depth once overflow already reaches four, keeping the fifth waiting screw avoidable and paid tools optional. See Logs/TrumpetDifficultyComparison.json and Logs/TrumpetRecipeProof.json.

## Verification

All 18 final targeted checks passed: Logs/TrumpetFullTests.xml (12) and Logs/TrumpetControlsProgressTests.xml (6). Both live full clears completed all 126 screws, including actual phone pointer taps and tablet replay hints. Both reached a peak of four waiting screws with two free trays, no bonuses and no lives lost. Saves resumed with a full safe rack and deeper into the puzzle, retaining the attempt ID and rack. Actual completion buttons returned to Music Room showing eight-of-eight in the isolated test saves.

Phone and tablet catalog tests verified the Violin gate, scrolled to the card and entered via the actual PLAY button. All six replay palettes matched live screw colors and route hints. Mount and spacing audits passed on every assembly, and both authored routes obeyed the exported part and screw blockers. Controls checks covered initial framing, coaching/overflow clearance, dragging without removing a screw, zoom, Fit Toy, settings, hint input and saved attempts.

Progression checks covered the original fresh player, the approved violin's route and updated successor, an unfinished violin remaining the Continue destination, existing 49-board winners receiving Trumpet, retained earned access, and repeated migration preserving Seaside runs and currency. Test copies used isolated PlayerPrefs.

Preservation audit: 1,405 of 1,415 baseline asset/settings files are byte-identical; the ten expected changes add the level, update navigation/progression and maintain test expectations. No baseline files are missing, and no unexpected changes were found. The approved violin model, recipe, bootstrap, scene and thumbnail are unchanged. All twelve affected runtime/scene/thumbnail files match both the test copy and Android builder. See Logs/TrumpetPreservation.json and Logs/TrumpetCopyAudit.json.

Android test APK: Logs/UnscrewWonders-Trumpet.apk, 84,997,014 bytes. Build succeeded with zero errors, 13 toolchain warnings (SDK manifest fetching and an iOS-only ads plugin excluded on Android), and 57 scenes including Trumpet. Package, ARM64, API 36 target and signature verification passed; the signing certificate matches the Violin test APK. SHA-256: 1A8E02AB22F75E5624D78283F9D1D5C38E8B8CBBC051EF7530007D635E7EE183. See Logs/TrumpetApkVerification.json and Logs/TrumpetValidation.json.

Screenshots: docs/art/MusicRoom_Trumpet_Phone.png and MusicRoom_Trumpet_Tablet.png. The shelf thumbnail is rendered from the in-game model. User phone testing passed: the trumpet plays well and feels like a step up from the violin. Trumpet is approved; Harp is authorized next.
