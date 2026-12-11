# Seaside Workshop polish — Levels 31–36

User approved a polish pass after all six Seaside boards passed device testing. Preserve the opening screen and all 36 approved board designs, screw placements/colors and tray sequences.

## Scope

Review initial framing, screw visibility and assisted tap accuracy, rotation/zoom/Fit Toy, coaching/overflow clearance, settings, real pointer input on all six collection cards, per-level saves, campaign unlocks, replay rewards, completion navigation, bonuses/inventory/eight-hole limits and interrupted transactions. Only fix issues demonstrated by the review; no speculative design or difficulty changes.

## Readability change

Landscape screenshots showed small in-game labels. For Seaside Workshop only, the level title is now 32 design pixels (was 30), rotation coaching 30 (was 24), and progress text 28 (was 25). Portrait sizes remain 30/24/25. Sizes follow orientation changes without restarting the attempt. Text rectangles, board/camera framing, trays, controls and gameplay are unchanged. Other collections retain their approved fonts.

## Verification

- Phone campaign: all six boards in earned order, actual pointer taps with a small tap offset, physical access, zero-move and mid-board resume, first-clear rewards, two free trays/no bonuses and actual completion buttons through final six-of-six collection return.
- Tablet replay: same six boards with saved seed 5, pointer/hint interaction, restored rack/tray/part state, replay rewards and completion navigation.
- Both orientations: rotation coaching and visible-mesh clearance from overflow, drag without removal, zoom/Fit Toy, settings, hint tap and save/resume; all six cards scrolled and clicked through the event system.
- Per-board saved palette/route and tool-persistence checks; shared inventory, eight-hole rules, migration, interrupted purchases, Home/navigation/music and earlier collection controls.

Measurements are recorded in Logs/SeasidePolish/Campaign-540x960.json and Replay-1280x800.json. All 57 distinct targeted checks passed using the latest result per case. See Logs/SeasidePolishValidation.json. All twelve full clears and 1,620 pointer-driven removals passed, with two free trays and no bonuses. Both actual completion-button flows returned to Seaside Workshop showing six of six complete. Saved attempts/rack/trays/parts and first-clear 15/replay 3 rewards passed. Inventory, eight-hole limits, interrupted transactions, menus, music, Home and prior-collection controls passed. Final updated text was reviewed on all six boards in both layouts, checked for fit, and tested through portrait/landscape/portrait changes without restarting the attempt. Gameplay collection clears preceded the text-only delta; final controls checks cover the updated presentation. Human device review is pending.

## Device checklist

1. Check framing, screw visibility and rotation coaching on all six boards; rotate, zoom and Fit Toy.
2. Scroll to the last collection row in portrait/landscape and enter each board. Confirm existing progress remains available.
3. Leave/resume with waiting screws; use bonuses, try rescue/retry and replay. Unused tools should persist, and attempt expansions should reset.
4. Complete Treasure Chest and use its completion button; Seaside Workshop should show all six complete. Check the opening and earlier collections remain as approved.

Campaign test setup now clears the wallet ledger along with progression before first-clear assertions. Existing cached test wins correctly produced replay rewards in the initial run; this was a test-data correction, with no reward/economy code change.

## Measured collection review

| Level | Screws / parts | Initially blocked | Peak overflow (campaign / replay) | Smallest head (phone / tablet px) |
| --- | --- | --- | --- | --- |
| 31 Sailboat | 135 / 15 | 45 | 3 / 4 | 12 / 9 |
| 32 Lighthouse | 135 / 15 | 46 | 4 / 4 | 10 / 9 |
| 33 Submarine | 135 / 15 | 50 | 4 / 4 | 11 / 10 |
| 34 Diving Helmet | 135 / 15 | 53 | 4 / 4 | 14 / 12 |
| 35 Tugboat | 135 / 15 | 44 | 4 / 4 | 12 / 11 |
| 36 Treasure Chest | 135 / 15 | 45 | 4 / 4 | 14 / 12 |

Assisted tap diameter remains 44 px at 540x960 and 56 px at 1280x800; zoom remains available. Counts are descriptive, not a claim of difficulty from blocking count alone. Approved recipes and model designs were retained.

## Build and preservation

Signed APK: Logs/UnscrewWonders-SeasidePolish.apk, 71,847,587 bytes; SHA-256 C7128406F75AC426EC340DFA45A3768DE71118E42E424C8E2D5B76E996946EEE. Build succeeded with zero errors and twelve existing SDK source-list warnings. Package/signature/ARM64/API checks passed; all 43 scenes included. See Logs/SeasidePolishAndroidBuild.json and Logs/SeasidePolishApkVerification.json.

Preserved 647/648 baseline files. Only WorkshopToyFocusedHud.cs changed, scoped to Seaside landscape text sizes and orientation updates. Opening, all 36 model/recipe/scene/art assets, board framing, screw placements/colors, tray orders, economics and physics are unchanged. All 334 non-meta runtime/resource/scene files match both isolated test copies and builder. See Logs/SeasidePolishPreservation.json and Logs/SeasidePolishCopyAudit.json.

User device testing passed; Seaside Workshop polish approved before starting rewarded bonus ads.
