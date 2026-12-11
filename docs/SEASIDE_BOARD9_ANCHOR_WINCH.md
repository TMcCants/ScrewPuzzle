# Seaside Workshop board 9: Anchor Winch

December 6, 2026. The user phone-approved Ship’s Wheel, confirming a step up from Fishing Reel, and requested Anchor Winch with increasing difficulty. Recorder phone approval remains pending.

## Design and progression

A twin-drum anchor winch with red drum faces, steel flanges, cable windings, chain and anchor, brakes, ratchets, gears, clutches, bearings and a blue deck housing. Eighteen assemblies carry 162 screws: sixteen nine-screw drive assemblies, a six-screw coupling lock plate and a twelve-screw housing. Each drive retains a tab in the central lock stack. Both complete drum mechanisms must release before the coupling plate, then the housing. Six rear mounting screws retain the front-and-rear exploration introduced by Ship’s Wheel.

Stable ID seaside-workshop-009, board ID anchor-winch, internal registry number 57, visible SEASIDE BOARD 9. Ship’s Wheel completion unlocks Winch without replay. Ship’s Wheel’s Next button enters Winch; Winch returns to the nine-board Seaside selector. Existing IDs, saves and numeric legacy frontier remain unchanged. Boards 10–12 remain planned and unregistered.

## Difficulty and fairness

Compared with Ship’s Wheel: 162 versus 153 screws, 18 versus 17 assemblies, 135 versus 125 initially covered screws, and 17 versus 16 maximum covering parts. Direct routes have 33 versus 30 moves at four waiting screws; hint routes have six versus five. Every assembly uses five colors. There are 54 matching trays and valid authored routes for either drum-first opening, plus hint routes and six palette mappings. Two free trays suffice without bonuses. Human phone testing must confirm the overall difficulty.

All 162 screws are reachable without a dependency cycle. Both authored and hint routes obey the exported physical blockers. Route refinement kept colors and tray orders fixed while selecting safe removal priorities with measured storage pressure. See Logs/AnchorWinchRecipeProof.json and AnchorWinchDifficultyComparison.json.

## Verification status

Mounts, spacing, self-obstruction, colored faces and the phone title have been checked. The first controls/progression batch passed 31 checks; a tablet title-width check found a three-pixel overflow. A one-point reduction for this board’s tablet title is in the final batch with the live clears. Existing Seaside font settings are preserved for other boards. All 37 unique targeted checks passed; the six final checks include the corrected tablet controls case. Reports: Logs/AnchorWinchControlsProgressTests.xml and AnchorWinchFinalTests.xml. Human phone approval was received December 6, 2026.


The phone direct route and tablet starboard-first hint replay each removed all 162 screws and released all 18 assemblies, with paid trays closed and five lives retained. Both resumed with four waiting screws and after screw 96, preserving the attempt and rack, then completed through the actual Next button to Seaside showing 9 OF 9 LEVELS COMPLETE. Controls cover framing, drag, zoom, Fit Toy, settings, hints, resume and one-line titles. Catalog checks cover lock, Ship’s Wheel unlock/Next, scrolling and Play. Geometry covers 1,296 colored-face samples, rendered mounts/spacing, the shared lock’s dependency on both complete drive chains and the rear mounts. All six palette mappings and free-tray routes pass. Ship’s Wheel, Fishing Reel and Recorder progression regressions, original fresh-player progression and the Harp visibility/save regression passed.

The Android build succeeded with zero errors and 64 scenes. Its existing warnings concern Android SDK manifest/source-list fetches and exclusion of an iOS-only ads plugin. Logs/UnscrewWonders-AnchorWinch.apk is 85,987,056 bytes; package com.lunyxinteractivestudios.screwpuzzle, version 0.9.0 (6), minimum API 25, target API 36, arm64-v8a. Signature verification passed and matches the Ship’s Wheel test build for an in-place update.

No pre-existing file is missing. Earlier board models, recipes, scenes and artwork are byte-identical, including Ship’s Wheel, Fishing Reel, Recorder and the Harp fix. Thirteen runtime/scene/art files match across the working project, test copy and Android builder. Receipts: Logs/AnchorWinchValidation.json, AnchorWinchPreservation.json, AnchorWinchCopyAudit.json and AnchorWinchApkVerification.json. Previews are docs/art/Seaside_AnchorWinch_*.png. The mechanism inspection hides outer assemblies for authoring review, not a gameplay checkpoint.


December 6 phone review: the user confirmed Anchor Winch plays well and feels like a step up from Ship’s Wheel. Development proceeds to Marine Compass.
