# Seaside Workshop board 11: Outboard Motor

December 6, 2026. The user phone-approved Marine Compass, confirming a step up from Anchor Winch, and requested Outboard Motor with increasing difficulty. Recorder phone approval remains pending.

## Design and progression

A red outboard cowling with vents and tiller, engine carriers, cylinder heads, cooling jackets, timing gears, crank bearings, side crankcase lock, drive shaft, lower gearcase, anti-cavitation fin and three-blade propeller. Twenty assemblies carry 180 screws: eighteen nine-screw assemblies, a six-screw lower gearcase and twelve-screw propeller housing. Cowling and rear cover are alternate openings. Both engine stacks retain the side lock, then the drive shaft, lower gearcase and propeller housing. Captive fasteners are offset from tube bores so hidden heads cannot become falsely accessible.

Stable ID seaside-workshop-011, board ID outboard-motor, internal registry number 59. Compact name Motor; full catalog card Outboard Motor; visible SEASIDE BOARD 11. Marine Compass completion unlocks Motor without replay. Compass’s Next button enters Motor; Motor returns to the eleven-board Seaside selector. Existing IDs and save formats remain unchanged. Dockside Crane remains planned and unregistered.

## Difficulty and fairness

Compared with Marine Compass: 180 versus 171 screws, 20 versus 19 assemblies, 156 versus 147 initially covered screws, and 19 versus 18 maximum covering parts. Front, rear, side and upward-facing screws are retained; the lower drive adds another upward-facing stage. Direct routes have 37 versus 35 moves with four waiting screws; hint routes have nine versus eight. Each assembly uses five colors. There are 60 matching trays, both authored opening routes and safe hint routes. Two free trays suffice without bonuses. Human phone feedback must confirm overall difficulty.

## Verification status

Initial rendered mounts, spacing, self-obstruction and colored-face checks passed. All 180 fasteners are reachable without a dependency cycle. The side lock and captive propeller housing retain the intended full dependency chains. All 51 unique targeted checks passed: 46 controls/catalog/progression/save checks and five final geometry/palette/live checks. Reports: Logs/OutboardMotorControlsProgressTests.xml, OutboardMotorFinalTests.xml and OutboardMotorPhoneRetest.xml. The initial phone case exceeded the ten-second animation wait; it passed an isolated rerun with that wait unchanged. See Logs/OutboardMotorRecipeProof.json and OutboardMotorDifficultyComparison.json.


The phone direct route and tablet rear-first hint replay each removed all 180 screws and released all 20 assemblies, kept paid trays closed and retained five lives. Both resumed with four waiting screws and after screw 96, preserving the attempt and rack, then completed through the actual Next button to Seaside showing 11 OF 11 LEVELS COMPLETE. Geometry includes 1,440 colored-face samples, rendered mounts and spacing, both dependency routes, four fastener orientations, the lock’s retention by both full engine stacks, the drive-shaft/lower-gearcase sequence and the captive propeller housing. All six palette mappings and free-tray routes pass. Controls cover framing, one-line titles, drag, zoom, Fit Toy, settings, hints and resume. Catalog tests cover lock, Compass unlock/Next, scrolling and Play. The registry verifies 59 unique board identities and separate Compass/Motor lookup. Existing Compass, Winch, Wheel, Fishing Reel and Recorder progression tests, original fresh-player progression and the Harp visibility/save regression passed.

The Android build succeeded with zero errors and 66 scenes. Its existing warnings concern Android SDK manifest/source-list fetches and exclusion of an iOS-only ads plugin. Logs/UnscrewWonders-OutboardMotor.apk is 86,198,604 bytes; package com.lunyxinteractivestudios.screwpuzzle, version 0.9.0 (6), minimum API 25, target API 36, arm64-v8a. Signature verification passed and matches the Compass test build for an in-place update.

No pre-existing file is missing. Earlier board models, recipes, scenes and artwork are byte-identical, including Compass, Winch, Wheel, Fishing Reel, Recorder and the Harp fix. Thirteen runtime/scene/art files match between the main project, isolated test copy and Android builder. Receipts: Logs/OutboardMotorValidation.json, OutboardMotorPreservation.json, OutboardMotorCopyAudit.json and OutboardMotorApkVerification.json. Previews are docs/art/Seaside_OutboardMotor_*.png. The mechanism inspection hides outer assemblies for authoring review, not a gameplay checkpoint. Human phone approval was received December 6, 2026.


December 6 phone review: the user confirmed Outboard Motor plays well and feels like a step up from Marine Compass. Development proceeds to Dockside Crane.
