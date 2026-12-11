# Racing cabinet stranded-completion fix

November 21, 2026. User screenshot: Motorcycle Racing Cabinet, Cleared 114/120, Plates 12/12, no toy left. Purple tray contains one screw, red tray two, overflow one yellow and two blue. No bonuses were used. Normal current-recipe clears could not reproduce the original mis-sort; the visible terminal state was reproduced independently with an inconsistent order tail, including a complete saved action history.

## Change

Radio3DPuzzle now finalizes sorting when every actual screw has been removed, every part has released, the attempt is still Playing and overflow is below capacity. It clears the stranded tray/order tail, records the full cleared count, and follows the existing completion/reward/next-level flow. Resume uses the same completion check, allowing an already dismantled saved attempt to recover without replaying the board. The save schema, signatures, recipes and physical blocking rules are unchanged.

Rescue and Lost attempts are excluded. Filling overflow on the last screw still requires the usual rescue or game-over decision. Owned bonuses are not spent by terminal recovery. Win receipts continue preventing duplicate coin rewards.

Only shared completion logic changed; the opening and all 47 current board designs, screw positions, color assignments, scenes and art are preserved. Motorcycle full-clear tests now explicitly assert that the completion screen is visible and its Next button is interactable.

## Verification

Before the fix, the live terminal-tail and saved terminal-tail tests both failed with Playing instead of Won; the final-screw overflow rescue test passed. Final post-fix test and APK results are recorded below once complete.

## Phone check

Install the update over the existing app, without uninstalling. Open Continue or Motorcycle Racing Cabinet. The saved empty-board attempt should finish sorting and show completion without a bonus purchase. Check the Next button, then complete another board normally. A full overflow tray should continue to offer rescue or game over.

All 45 post-fix checks passed, including four normal Motorcycle clears on phone/tablet layouts, visible finish panel and Next control, terminal-tail recovery, restored-tail recovery without duplicate rewards, and final-screw overflow rescue/loss. Inventory, bonus purchase/recovery, lives and rewarded-ad rules passed their targeted regressions. The precise historical source of the inconsistent phone tray accounting remains unconfirmed; the reproduced stranded terminal state is now handled safely.

Signed APK: Logs/UnscrewWonders-RacingCompletionFix.apk (84,506,056 bytes). SHA-256: 12B79F98D7E1CC5D63B5A7F535A9F5737E73201E414259F77B677F2999190B82. Android build succeeded with zero errors, 13 inherited SDK/source-manifest warnings and 54 scenes. Same package/version/certificate, ARM64, minimum API25 and target API36. All 396 runtime/resource/scene files match root, both isolated test copies and builder. Preservation: 1,253 of 1,255 baseline files unchanged; only shared Radio3DPuzzle completion handling and the Motorcycle full-clear test changed, with one new terminal regression fixture. All board designs and opening assets are untouched.

Evidence: Logs/RacingTerminalBefore.xml, RacingCompletionFixed.xml, RacingCompletionShared.xml, RacingCompletionValidation.json, RacingCompletionPreservation.json, RacingCompletionCopyAudit.json and RacingCompletionFixApkVerification.json.

## User recovery approval - November 21, 2026

The user confirmed the Motorcycle Racing Cabinet finish screen now appears and saved progress remains intact. Native phone recovery passed.

