# Level 36 — Treasure Chest / Seaside Workshop

User approved Treasure Chest with mixed screw colors and more planning, completing Seaside Workshop while preserving the opening screen and all 35 approved boards. Tugboat device testing passed before this work.

## Board and puzzle

Warm wood panels, curved plank lid with aged brass bands, front keyhole/lock plate, turquoise inlays, brass ring handles, rear hinges and banded wooden feet. Actual lid and front-panel openings reveal separate compartment/lock banks. A deeper turquoise tray with angular jewels and an inner lock mechanism reward further uncovering. Native Unity mesh/collider geometry and shelf rendering; existing harbor backdrop/music reused. No peeking, cages or arbitrary blockers.

135 seated screws across fifteen assemblies: Arched Lid 12, Front Lock Plate 12, Upper Compartment 12, Lock Chamber 12, Front Panel 9, Rear Panel 9, Left Panel 9, Right Panel 9, Base 9, Left Handle 9, Right Handle 9, Hidden Compartment 6, Lock Mechanism 6, Hinges 6, Feet 6. Same total as Tugboat; difficulty comes from part dependencies, varied colors and tray/overflow decisions. Exactly 27 of each color and 45 orders; at least four colors per assembly. Nine matching nearby pairs among 246 evaluated pairs.

Lid-first and lock-first authored routes use two free trays, no bonuses and at most four waiting screws. Both matching-first preferred-hint simulations also peak at four. Lid/upper compartment conceal the deeper tray, lock plate conceals the lock chamber/mechanism, handles influence side panels, hinges influence the rear panel, and feet/compartments influence base access. All blocking uses actual rendered parts or screws.

Stable ID seaside-workshop-006 unlocks after Tugboat without replaying an already completed board. Six playable Seaside levels (31–36); last-level Next returns to Seaside Workshop. Ordinary Build and Run includes all 43 scenes. Opening, approved board designs, saved palette meanings, per-level progress, inventory, prices, lives, rewards, overflow/drill limits, crash recovery and test-wallet settings remain unchanged. Jewels are visual detail, with no new currency or reward rule.

## Verification

All 20 targeted checks passed using the final harness for each case: strict geometry/surface seating/spacing and physical topology, both authored free routes, six saved palettes/live meanings, full phone direct campaign/replay and tablet hint campaign/replay (540 pointer removals), phone/tablet controls for Treasure Chest and Tugboat plus preserved Radio coaching, actual sixth-card scrolling/PLAY/unlock, tools/extra-tray resume/reset, Home/navigation/music/shared inventory and prior-level registry regressions. After the full clears, phone and tablet last-level Next both returned to the Seaside selector with 6 OF 6 LEVELS COMPLETE. Evidence: Logs/TreasureChestValidation.json.

The native spatial color audit samples over 200 nearby pairs with at most 12 same-color matches. An exact 246-neighbor assertion was replaced because floating-point transform rounding can move a boundary pair in/out of that diagnostic set; surface, spacing, topology, route and color-variety checks remain strict. The authoring audit above uses its original double-precision neighbor set.

Preservation: 633/638 baseline files unchanged; five shared integrations register/enable the new board. All 35 approved model/recipe/scene/art assets and opening artwork match baseline. All 334 non-meta runtime/resource/scene files match both test copies and builder. See Logs/TreasureChestPreservation.json and Logs/TreasureChestCopyAudit.json.

Signed internal APK: Logs/UnscrewWonders-TreasureChest.apk, 71,847,183 bytes; SHA-256 49F7934F0072D85E231E08787EA3464B34A8DEAD734474E68292BC506E7BA1FB. Build succeeded with zero errors; package/signature/ARM64/API checks passed and all 43 scenes included. Thirteen existing warnings concern OnMouse handlers and remote SDK source-list retries. Receipts: Logs/TreasureChestAndroidBuild.json and Logs/TreasureChestApkVerification.json. Human device acceptance pending.

## Device checklist

1. Update without uninstalling. Continue after Tugboat, or Collections → Seaside Workshop → Treasure Chest; swipe up to reach the sixth card if needed.
2. Rotate around the curved lid, lock, handles, hinges and underside. Check seated heads, readable colors, reachable taps and Fit Toy.
3. Try both openings using two free trays, then replay/hints. Judge the compartment, hardware and base choices and overflow planning.
4. Leave/resume, try tools/extra trays, rescue/retry, then finish. Confirm inventory/old progress persist and attempt expansions reset. With Levels 31–35 already completed, return should show all six Seaside levels complete.

User device testing passed; Treasure Chest approved before the Seaside collection polish.
