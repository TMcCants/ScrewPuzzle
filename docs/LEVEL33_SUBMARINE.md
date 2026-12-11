# Level 33 — Submarine / Seaside Workshop

User approved Submarine as Level 33, with mixed colors and more planning, preserving the opening screen and all 32 approved boards. Lighthouse device testing passed before this work began.

## Board and puzzle

Golden rounded pressure hull with actual forward/engine openings, ivory access hatches, navy conning tower, chrome periscope, teal ballast tanks, brass/blue portholes, bow dive planes, tail fins and a three-bladed brass propeller. Uses the existing Seaside harbor backdrop and music. All geometry, colliders and shelf rendering are native Unity assets; no opening artwork changes.

135 seated screws across 15 assemblies: Forward Hatch 12, Engine Hatch 12, Forward Interior 12, Engine Room 12, Conning Tower 9, Periscope 9, Bow Hull 9, Stern Hull 9, Port Ballast 9, Starboard Ballast 9, Tail Fins 9, Navigation Wiring 6, Engine Wiring 6, Propeller 6, Dive Planes 6. Same screw total as Lighthouse; challenge comes from real part dependencies and tray/overflow choices. Exactly 27 of each color, 45 orders, at least four colors per assembly. Nine matching nearby pairs among 257 evaluated pairs. No part is assigned a single color.

Forward-hatch-first and engine-hatch-first authored routes use two free trays, no bonuses and a peak of four waiting screws. Both matching-first preferred-hint simulations also peak at four. A hatch exposes its interior and wiring; conning tower/periscope, ballast/hull and hull/fin dependencies create later choices. All blocking uses physical parts or screws. Unavailable screws retain the approved dull feedback; no peeking or arbitrary blockers.

Stable ID seaside-workshop-003 unlocks after Lighthouse. Existing Lighthouse winners unlock Level 33 directly; no replay required. Three playable Seaside cards; later roadmap toys are not placeholder levels. Next from Submarine returns to the collection. All 40 scenes included for ordinary Build and Run. Palette meanings, saved progress, rewards, lives, inventory, prices, overflow limits, crash recovery and internal test-coin settings remain unchanged.

## Verification

All 20 targeted checks passed: real surface seating/spacing and physical topology, both authored free routes, six saved palette simulations/live meanings and resume, full phone direct campaign/replay and tablet hint campaign/replay (540 pointer removals), phone/tablet controls across all three Seaside boards, actual collection PLAY/gates and Lighthouse-to-Submarine handoff, bonus/extra-tray persistence and per-attempt reset, Home/navigation/music/shared inventory and previous-level registry regressions. Evidence: Logs/SubmarineValidation.json.

Preservation: 603/608 baseline files unchanged; five shared integrations register/enable the new level. All 32 approved model, recipe, scene and artwork assets and opening artwork match the baseline. All 319 non-meta runtime/resource/scene files match both test copies and the builder. See Logs/SubmarinePreservation.json and Logs/SubmarineCopyAudit.json.

Signed internal Android APK: Logs/UnscrewWonders-Submarine.apk, 71,349,645 bytes; SHA-256 45DDABE82E9D9119030F0352B94531268069B9F5DB2AFA072E4CC6A456B944ED. Build succeeded with zero errors, signature/package/ARM64/API checks passed. Thirteen existing warnings concern OnMouse handlers and remote SDK source-list retries. Build and verification receipts: Logs/SubmarineAndroidBuild.json and Logs/SubmarineApkVerification.json. Human device acceptance pending.

## Device checklist

1. Update without uninstalling. Continue after Lighthouse, or choose Collections → Seaside Workshop → Submarine.
2. Rotate around the hull, underside, periscope, ballast, fins and propeller. Check seated heads, clear colors and reachable taps; Fit Toy should restore the view.
3. Try both hatch openings with two free trays, then replay/hints. Judge whether the later hull/ballast choices require useful planning.
4. Leave/resume, try tools/extra trays and rescue/retry, then complete the board. Confirm unused inventory and prior progress persist, expansions reset per attempt, and opening/approved toys are unchanged.

User device testing passed; Submarine approved before Level 34 work began.
