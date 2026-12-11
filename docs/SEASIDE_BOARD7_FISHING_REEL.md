# Seaside Workshop board 7: Fishing Reel

December 5, 2026. The user approved the Seaside expansion plan and requested Fishing Reel first, with increasing difficulty. Reel-to-Reel Recorder remains under human phone review.

## Design

A sea-green and polished-metal spinning reel with an open spool face, wound line, bail wire, drag adjuster, rubber crank grip, gears, body shell, stem and mounting foot. Sixteen assemblies carry 144 screws; the stem has six fasteners and the foot has twelve. The other assemblies have nine each. The spool and crank housing provide alternative openings. Their gear stacks lead into a shared body shell and gearbox, then the stem and foot.

Stable ID seaside-workshop-007; board ID fishing-reel; internal registry number 55; visible SEASIDE BOARD 7. Treasure Chest's Next button opens Fishing Reel. Existing Treasure Chest winners receive access on migration without replay. Fishing Reel returns to Seaside, which now has seven playable boards. The other five proposed additions remain unregistered.

## Difficulty and fairness

Compared with Treasure Chest, screw count rises from 135 to 144 and assembly count from 15 to 16. Initially blocked fasteners increase from 45 to 116; the deepest fastener has nine covering parts instead of three. Five colors occur in every assembly. There are 48 matching trays and authored routes for either opening, plus validated hint routes and all six palette mappings. Both free trays suffice without bonuses.

Difficulty does not rise on every metric: the direct authored routes have 29 moves at four waiting screws, compared with Treasure Chest's 59/58. Hint routes have four such moves instead of one. The intended step up is deeper mechanical planning with occasional storage pressure, not continuously forced near-full-rack moves. Human phone testing must confirm the overall feel. See Logs/FishingReelDifficultyComparison.json and FishingReelRecipeProof.json.

## Verification status

All 23 targeted checks passed in Logs/FishingReelFinalTests.xml. Geometry checks cover rendered mounts, spacing, self-obstruction, both authored dependency routes and 1,152 colored-face samples. Two full live routes removed 288 screws in total, released all 16 assemblies per run, kept paid trays closed and retained five lives. Both resumed with four waiting screws and after screw 96, retaining the attempt and rack, then returned through the actual Next button to Seaside showing 7 OF 7 LEVELS COMPLETE. Phone/tablet checks cover catalog lock/unlock, swipe and Play, all six palettes, drag, zoom, Fit Toy, hints, settings and resume. Progress checks preserve active Recorder, Music Box and Treasure Chest runs, currency and existing access. Fresh-player progression and the Harp visibility/save regression also passed. Human phone approval was received December 5, 2026.


The Android build succeeded with zero errors and 62 scenes. Its 13 warnings are existing SDK source-list/manifest fetch warnings and exclusion of an iOS-only ads plugin. Logs/UnscrewWonders-FishingReel.apk is 85,612,728 bytes; package com.lunyxinteractivestudios.screwpuzzle, version 0.9.0 (6), minimum API 25, target API 36, arm64-v8a. Signature verification passed and matches the Recorder test build for an in-place update. See Logs/FishingReelApkVerification.json and FishingReelAndroidBuild.json.

Preservation: no pre-existing file is missing, and earlier board models, recipes, scenes and thumbnails are byte-identical. Thirteen runtime/scene/art files match between the working project, isolated test project and Android builder. Receipts: Logs/FishingReelValidation.json, FishingReelPreservation.json and FishingReelCopyAudit.json. Previews are docs/art/Seaside_FishingReel_Phone.png and Seaside_FishingReel_Tablet.png. Seaside_FishingReel_Mechanism_Inspection.png hides the outer assemblies for authoring inspection; it is not a gameplay checkpoint.



December 5 phone review: the user confirmed Fishing Reel plays well and feels like a step up from Treasure Chest. Fishing Reel is phone-approved; development proceeds to Ship’s Wheel.
