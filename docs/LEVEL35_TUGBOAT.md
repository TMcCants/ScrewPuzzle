# Level 35 — Tugboat / Seaside Workshop

User approved Tugboat with mixed screw colors and more planning, preserving the opening screen and all 34 approved boards. Diving Helmet device testing passed before this work.

## Board and puzzle

Cherry-red hollow hull, ivory waterline/wheelhouse, navy roof and taller funnel, blue windows, teak working deck, brass tow winch, rubber tire fenders/bow bumper, stern bollard/cleats, rudder and three-bladed propeller. Real wheelhouse and engine wells expose their interiors and wiring. Native Unity geometry/colliders and shelf rendering; existing harbor backdrop and Seaside score reused. The first preview's funnel was raised above the roof and the boat framed slightly closer for a recognizable tug silhouette.

135 seated screws across fifteen assemblies: Wheelhouse Roof 12, Engine Hatch 12, Wheelhouse Interior 12, Engine Room 12, Wheelhouse Walls 9, Funnel 9, Hull 9, Working Deck 9, Tow Winch 9, Bow Fenders 9, Rudder 9, Cabin Wiring 6, Engine Wiring 6, Propeller 6, Deck Fittings 6. Same count as Diving Helmet; challenge comes from part dependencies and tray/overflow choices. Exactly 27 of each color, 45 orders, at least four colors per assembly. Eleven matching nearby pairs among 273 evaluated pairs. Dark shadows and ivory rims keep red screws readable on the hull.

Wheelhouse-first and engine-first authored routes use two free trays, no bonuses and a peak of four waiting screws. Both matching-first preferred-hint simulations also peak at four. Openings expose separate machinery banks; tow winch influences wheelhouse/deck access; wheelhouse influences funnel; deck fittings, rudder and propeller influence later stern/hull access. Blocking uses only real parts or screws, with the existing dull feedback. No peeking, cages or arbitrary locks.

Stable ID seaside-workshop-005 unlocks after Diving Helmet without replaying a completed level. Five playable Seaside cards; Treasure Chest remains the next planned board. Last-level Next returns to the collection. Ordinary Build and Run includes all 42 scenes. Existing opening, board designs, saved palette meanings, inventory, prices, lives, rewards, overflow/drill limits, crash recovery and test-wallet settings remain unchanged.

## Verification

All 20 targeted checks passed: geometry/surface seating/spacing and physical topology, both authored free routes, six saved palettes/live meanings, full phone direct campaign/replay and tablet hint campaign/replay (540 pointer removals), phone/tablet controls for Tugboat and Diving Helmet plus preserved Radio coaching, actual scrolling to the fifth card/PLAY/unlock handoff, tools/extra-tray resume and reset, Home/navigation/music/shared inventory and previous-level registry regressions. Evidence: Logs/TugboatValidation.json.

Preservation: 623/628 baseline files unchanged; five shared integrations register/enable the new board. All 34 approved model/recipe/scene/art assets and opening artwork match baseline. All 329 non-meta runtime/resource/scene files match both test copies and builder. See Logs/TugboatPreservation.json and Logs/TugboatCopyAudit.json.

Signed internal APK: Logs/UnscrewWonders-Tugboat.apk, 71,693,525 bytes; SHA-256 237269C200DB14DE69DA79ED8CCD337EB20B278CCD07132365A2EE5C1069A4A3. Build succeeded with zero errors; package/signature/ARM64/API checks passed and all 42 scenes included. Thirteen existing warnings concern OnMouse handlers and remote SDK source-list retries. Receipts: Logs/TugboatAndroidBuild.json and Logs/TugboatApkVerification.json. Human device acceptance pending.

## Device checklist

1. Update without uninstalling. Continue after Diving Helmet, or Collections → Seaside Workshop → Tugboat; swipe up to reach the fifth card if needed.
2. Rotate around the wheelhouse, funnel, deck, fenders, underside, rudder and propeller. Check screw seating, red-screw contrast, reachable taps and Fit Toy.
3. Try both openings using two free trays, then replay/hints. Judge the winch/deck/stern choices and overflow planning.
4. Leave/resume, use tools/extra trays, rescue/retry and complete Tugboat. Confirm unused inventory and prior progress persist, expansions reset, and approved boards/opening are unchanged.

User device testing passed; Tugboat approved before Level 36 work began.
