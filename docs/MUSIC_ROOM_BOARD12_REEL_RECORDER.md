# Music Room board 12: Reel-to-Reel Recorder

December 4, 2026. User loves the Music Box and authorized Reel-to-Reel Recorder as the collection finale. The continuing direction is increasing difficulty with a verified two-free-tray route and no required bonuses.

## Design and progression

A portable recorder with two open-spoke reels, wound tape packs, threaded recording tape, VU meters, transport buttons and a carry handle. Twenty removable assemblies carry 180 screws. Both reel-drive chains lead through bearings, gears, brakes, clutches, motor brackets and motors. Their shared release mounts hold the transport cover until both drives are released. The head bridge, capstan/pinch-roller assembly and chassis form the final stages.

Stable ID music-room-012; board ID reel-to-reel-recorder; registry number 54. Visible label MUSIC BOARD 12. The compact title uses REEL-TO-REEL; the catalog card retains the full object name. Music Box completion opens Recorder. Music Box's Next button enters Recorder; Recorder returns to Music Room with twelve playable boards. Existing IDs, save formats, original Seaside entry and numeric cosmetic milestones are retained.

## Difficulty and fairness

Five colors occur in every assembly, with 36 screws per color and 60 matching trays. Supply-first and takeup-first routes obey the actual exported part and screw blockers. Both direct routes and hint-guided routes peak at four waiting screws with two free trays. There are 159 initially covered screws compared with Music Box's 144. The direct routes have 33 moves at four waiting screws compared with 31 on Music Box. Other metrics do not all increase; mechanical planning and the shared transport lock are the intended step up. Human feedback must confirm the overall feel.

See Logs/ReelRecorderRecipeProof.json and Logs/ReelRecorderDifficultyComparison.json. All-fastener reachability is checked independently of colors, preventing geometry cycles. Colored screw faces are checked against all owned rendered geometry, including decorative parts, retaining the Harp cap regression coverage.

## Verification

All 41 unique targeted checks passed in isolated copies. The original final suite passed 13 checks; its two live routes exceeded the six-minute test deadline. Both routes then passed with a fifteen-minute deadline and test acceleration restored after scene reloads, alongside 26 controls/progression checks (28/28 in ReelRecorderControlsProgressTests.xml). These timing changes affect tests only. Human phone approval is pending.

The Android build succeeded with zero errors and 61 included scenes. Its 13 warnings are existing Android SDK source-list/manifest fetch warnings and the Android exclusion of an iOS-only ads plugin. The signed APK uses the same certificate as the Music Box phone build, package com.lunyxinteractivestudios.screwpuzzle, version 0.9.0 (6), minimum Android API 25, target API 36 and arm64-v8a.

APK: Logs/UnscrewWonders-ReelRecorder.apk (85,492,518 bytes). Signature/package receipt: Logs/ReelRecorderApkVerification.json. Phone and tablet previews are in docs/art/MusicRoom_ReelRecorder_Phone.png and MusicRoom_ReelRecorder_Tablet.png. MusicRoom_ReelRecorder_Mechanism_Inspection.png is an authoring inspection with the outer reels and tape packs hidden, not a live playthrough checkpoint.


The phone direct route and tablet hint replay each removed all 180 screws, released all 20 assemblies, kept both paid trays closed, retained five lives, resumed with a full holding rack and after screw 96, and completed through the actual Next button to the Music Room selector showing 12 OF 12 LEVELS COMPLETE. Six palette mappings and both authored free-tray routes pass. Geometry checks include 1,440 colored-face samples, rendered mount/spacing audits and the Harp final-row regression. Controls checks cover framing, drag, zoom, Fit Toy, settings, hints and resume on phone and tablet.

Preservation: all pre-existing files remain present. Exactly 18 existing registry/HUD/progression/build-settings/test files changed; previous board models, recipes, scenes and thumbnails are byte-identical, including the Harp fix. Existing Music Box and Seaside runs and currency survive migration. Twelve runtime/scene/art files match across the main project, test copy and Android build copy. Receipts: Logs/ReelRecorderValidation.json, ReelRecorderPreservation.json and ReelRecorderCopyAudit.json. The main interactive Unity editor and its Library were left in place.

