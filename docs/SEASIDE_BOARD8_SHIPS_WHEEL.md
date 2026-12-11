# Seaside Workshop board 8: Ship’s Wheel

December 5, 2026. The user approved Fishing Reel on their phone, confirming a difficulty step beyond Treasure Chest, and requested Ship’s Wheel next with increasing difficulty. Recorder phone approval remains pending.

## Design and progression

An eight-spoke wooden helm with turned grips, brass rim and hub, a rear service cover, opposed steering-gear stacks, shared shaft collar, forked pedestal and deck base. Seventeen assemblies carry 153 screws. The pedestal has six fasteners and the base twelve; other assemblies have nine. Front hub and rear service cover are alternate openings. The shaft requires both sides to be dismantled before the pedestal and base release.

Stable ID seaside-workshop-008, board ID ships-wheel, internal registry number 56, visible SEASIDE BOARD 8. Fishing Reel completion unlocks Wheel without replay. Fishing Reel’s Next button enters Wheel; Wheel returns to the eight-board Seaside selector. Existing level IDs and save formats remain unchanged. Boards 9–12 remain planned and unregistered.

## Difficulty and fairness

Compared with Fishing Reel: 153 versus 144 screws, 17 versus 16 assemblies, 125 versus 116 initially covered screws, and 16 versus nine maximum covering parts. Wheel introduces rear-facing fasteners in addition to front-facing ones. Direct routes have 30 versus 29 moves at four waiting screws; hint routes have five versus four. The aim is a measured increase in planning and storage pressure. Human testing must confirm the overall feel.

Every assembly uses five colors. There are 51 matching trays and complete authored routes for either opening, plus validated hint routes and six palette mappings. Two free trays suffice without bonuses. All 153 fasteners are reachable without a dependency cycle. The first support design created a rear-gear/pedestal cycle; the final forked support clears those paths. See Logs/ShipsWheelRecipeProof.json and ShipsWheelDifficultyComparison.json.

## Verification status

All 30 unique targeted checks passed. The full suite passed 29 checks, including both live clears; one unfinished-run test fixture omitted the prior Treasure Chest completion needed to unlock Fishing Reel. That setup was corrected and the single check passed on rerun. Reports: Logs/ShipsWheelFinalTests.xml and ShipsWheelProgressCorrectionTests.xml. Human phone approval was received December 6, 2026.


The phone direct route and tablet rear-first hint replay each removed all 153 screws and released all 17 assemblies, with both paid trays closed and all five lives retained. They resumed with four waiting screws and after screw 96, preserving the attempt and rack. Each completed through the actual Next button to Seaside showing 8 OF 8 LEVELS COMPLETE. Controls tests cover framing, drag, zoom, Fit Toy, settings, hints and resume on phone/tablet. Catalog tests cover lock, Fishing Reel unlock/Next, scrolling and Play; palette tests cover all six mappings. Geometry includes 1,224 colored-face samples, rendered mounts and spacing, two-sided normals and both dependency routes. Existing Fishing Reel and Recorder progression checks, original fresh-player progression and the Harp visibility/save regression passed.

The Android build succeeded with zero errors and 63 scenes. Its 13 warnings are existing Android SDK source-list/manifest fetch warnings and Android exclusion of an iOS-only ads plugin. Logs/UnscrewWonders-ShipsWheel.apk is 85,797,698 bytes; package com.lunyxinteractivestudios.screwpuzzle, version 0.9.0 (6), minimum API 25, target API 36, arm64-v8a. Signature verification passed and matches the Fishing Reel test build for an in-place update. See Logs/ShipsWheelApkVerification.json and ShipsWheelAndroidBuild.json.

No pre-existing file is missing. Earlier board models, recipes, scenes and artwork are byte-identical, including Fishing Reel, the Harp fix and Recorder. Thirteen runtime/scene/art files match across the working project, isolated test copy and Android builder. Receipts: Logs/ShipsWheelValidation.json, ShipsWheelPreservation.json and ShipsWheelCopyAudit.json. Phone/tablet/rear previews are in docs/art/Seaside_ShipsWheel_*.png. The mechanism inspection image hides outer assemblies for authoring review; it is not a gameplay checkpoint.


December 6 phone review: the user confirmed Ship’s Wheel plays well and feels like a step up from Fishing Reel. Development proceeds to Anchor Winch.
