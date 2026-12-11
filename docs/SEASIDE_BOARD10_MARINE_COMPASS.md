# Seaside Workshop board 10: Marine Compass

December 6, 2026. The user phone-approved Anchor Winch, confirming a difficulty step beyond Ship’s Wheel, and requested Marine Compass next. Recorder phone approval remains pending.

## Design and progression

A brass marine binnacle with compass rose, north/south needle, cardinal markings, hood, outer and inner gimbals, bowl and bearing carriers, side locking cradle, pedestal and deck mount. Nineteen assemblies carry 171 screws: seventeen nine-screw assemblies, a six-screw pedestal and twelve-screw deck mount. The hood and rear cover are alternative openings. Both bearing stacks retain the side cradle; the pedestal and captive deck pivot follow. Fasteners face front, rear, side and upward, requiring rotation and tilt.

Stable ID seaside-workshop-010, board ID marine-compass, internal registry number 58. Compact name Compass; full catalog card Marine Compass; visible SEASIDE BOARD 10. Anchor Winch completion unlocks Compass without replay. Anchor Winch’s Next button enters Compass; Compass returns to the ten-board Seaside selector. Existing level IDs and save formats remain unchanged. Outboard Motor and Dockside Crane remain planned and unregistered.

## Difficulty and fairness

The screw and assembly counts rise from Anchor Winch’s 162/18 to 171/19. Initially covered screws rise from 135 to 147, and maximum covering parts from 17 to 18. The intended difficulty increase combines four fastener orientations, deeper captive supports and measured storage pressure. Direct routes have 35 moves with four waiting screws compared with Winch’s 33; hint routes have eight compared with six. Every assembly uses five colors, and there are 57 matching trays. Both openings have authored and hint routes, with two free trays and no required bonuses. Human phone testing must confirm the feel.

## Verification status

Initial rendered mounts, spacing, self-obstruction and colored-face checks passed. A slight deck pivot offset clears the tube primitive’s tiny center bore and keeps the intended captive washer dependencies. All 44 unique targeted checks passed. The first batch passed 38 of 40 checks; its two controls failures exposed a copied board identifier. Marine Compass now has the unique marine-compass identity. A registry assertion verifies all 58 board identities are distinct and that Compass and Anchor Winch resolve separately. The affected controls and catalog/navigation cases passed on rerun. A tray-count expectation was corrected to 57, and a visibility review found that the side cradle centre ray could pass through a tiny tube bore while its coloured face remained hidden. The fastener was offset .04 so it stays locked with the perimeter screws. Geometry, palettes, and both live clears passed after updating the hint priorities. Reports: Logs/MarineCompassControlsProgressTests.xml, MarineCompassFinalTests.xml and MarineCompassFinalReplayTests.xml. See Logs/MarineCompassRecipeProof.json and MarineCompassDifficultyComparison.json.


Both live routes removed all 171 screws and released all 19 assemblies, kept paid trays closed and retained five lives. The phone direct route and tablet rear-first hint replay resumed with four waiting screws and after screw 96, preserving attempt and rack, then completed through the actual Next button to Seaside showing 10 OF 10 LEVELS COMPLETE. Geometry includes 1,368 colored-face samples, rendered mounts and spacing, both dependency routes, all four fastener orientations, the side cradle’s dependence on both stacks and the captive deck pivot. All six palette mappings and free-tray routes pass. Controls cover one-line titles, framing, drag, zoom, Fit Toy, hints, settings and resume. Existing Anchor Winch, Ship’s Wheel, Fishing Reel and Recorder progression tests, original fresh-player progression and the Harp visibility/save regression passed.

The Android build succeeded with zero errors and 65 scenes. Its existing warnings concern Android SDK manifest/source-list fetches and Android exclusion of an iOS-only ads plugin. Logs/UnscrewWonders-MarineCompass.apk is 86,110,518 bytes; package com.lunyxinteractivestudios.screwpuzzle, version 0.9.0 (6), minimum API 25, target API 36, arm64-v8a. Signature verification passed and matches the Anchor Winch test build for an in-place update.

No pre-existing file is missing. Earlier board models, recipes, scenes and artwork are byte-identical, including Anchor Winch, Ship’s Wheel, Fishing Reel, Recorder and the Harp fix. Thirteen runtime/scene/art files match between the main project, isolated test copy and Android builder. Receipts: Logs/MarineCompassValidation.json, MarineCompassPreservation.json, MarineCompassCopyAudit.json and MarineCompassApkVerification.json. Previews are docs/art/Seaside_MarineCompass_*.png. The mechanism inspection hides outer assemblies for authoring review, not a gameplay checkpoint. Human phone approval was received December 6, 2026.


December 6 phone review: the user confirmed Marine Compass plays well and feels like a step up from Anchor Winch. Development proceeds to Outboard Motor.
