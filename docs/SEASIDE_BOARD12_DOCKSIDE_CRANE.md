# Seaside board 12: Dockside Crane

December 6 phone sign-off: the user confirmed Dockside Crane plays well and feels like a step up from Outboard Motor. This approval supersedes the pending-phone statements in the original handoff below. See `GOOGLE_PLAY_LAUNCH_AUDIT.md` for the next release-preparation stage.

Implemented December 6, 2026, following the user's phone approval of Outboard Motor and its difficulty increase over Marine Compass. This is the Seaside finale, stable identity `seaside-workshop-012`, and board 60 in the catalog. All five collections now contain twelve boards.

The crane has 189 screws across 21 assemblies. The cab and rear cover provide two openings into paired hoist and drum mechanisms. Both hoist stacks retain the side winch interlock; the interlock retains the turntable, which retains the boom and tower. The tower retains the mast foot, and the dock base stays captive until the preceding structure is released. The boom and hook remain with the tower assembly throughout the earlier mechanism stages.

The intended difficulty increase over Outboard Motor adds nine screws, a mast-foot stage, another structural dependency and measured storage pressure. Five colors, two free trays, two opening routes, hints and six replay palettes are retained. No bonus is required. Human phone feedback must confirm the overall difficulty and readability.

Completing Outboard Motor unlocks the crane without replaying prior boards. Completing the crane returns to the Seaside selector; a fully cleared collection shows `12 OF 12 LEVELS COMPLETE`. Existing progress, currency and active runs are preserved. Outboard Motor is phone-approved; Dockside Crane and Reel-to-Reel Recorder human phone approvals remain pending.

All 58 unique targeted checks passed. The validation receipt is `Logs/DocksideCraneValidation.json`; the phone test APK is `Logs/UnscrewWonders-DocksideCrane.apk`.


The phone direct route and tablet rear-first hint replay each removed all 189 screws and released all 21 assemblies, with paid trays closed and five lives retained. Both resumed with a full four-screw rack and after screw 96, preserving the attempt and rack, then used the actual Next button to return to Seaside showing twelve completed boards. All six replay palettes pass both free-tray route checks. Direct routes have 39 moves with four waiting screws, versus Motor's 37; hint routes have 10, versus Motor's 9. Both remain below the five-screw loss threshold. These are authored route measurements, not a guarantee about every player choice.

Geometry checks cover 1,512 colored-face samples, rendered mounts, spacing, own-part clearance, both dependency routes, all nine interlock screws requiring both complete hoist stacks, the turntable/tower/mast-foot sequence and the base pivot requiring all twenty earlier assemblies. All 189 screws are reachable; 165 are initially blocked and the deepest pivot has twenty covering parts. Controls check phone/tablet framing, single-line titles, rack clearance, drag, zoom, Fit Toy, settings, hints and resume. Catalog checks cover lock, Motor unlock/Next, scrolling and Play, sixty unique save identities and twelve boards per collection. Existing Seaside and Recorder progression, original fresh-player progression and the Harp visibility/save regression also pass.

The first phone controls case exceeded the unchanged ten-second animation wait during recipe authoring. It passed a separate run after packaging, with the wait unchanged. Final reports are `Logs/DocksideCraneControlsProgressTests.xml`, `DocksideCraneGeometryPaletteTests.xml` and `DocksideCraneLiveTests.xml`; the latest passing result for each unique case is recorded in the receipt.

The Android build succeeded with zero errors and 67 scenes. Its existing warnings concern Android SDK manifest/source-list fetches and exclusion of an iOS-only ads plugin. The APK is 86,291,906 bytes; package `com.lunyxinteractivestudios.screwpuzzle`, version 0.9.0 (6), minimum API 25, target API 36, arm64-v8a. Signature verification passed and matches the Motor test build for an in-place update. This is a phone test build; store publication was not performed.

No pre-existing file is missing. Earlier board models, recipes, scenes and artwork are byte-identical, including Motor, Compass, Winch, Wheel, Fishing Reel, Recorder and the Harp fix. Thirteen runtime/scene/art files match between the main project, isolated test copy and Android builder. Receipts include `Logs/DocksideCranePreservation.json`, `DocksideCraneCopyAudit.json` and `DocksideCraneApkVerification.json`. Previews are `docs/art/Seaside_DocksideCrane_*.png`. The mechanism inspection hides outer assemblies for authoring review; it is not a gameplay checkpoint. Human phone approval remains pending.
