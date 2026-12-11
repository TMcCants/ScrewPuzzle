# Retro Diner polish — all twelve boards

Started November 20, 2026 after Diner Booth passed user testing. Preserve the opening screen, all 42 approved boards and saved progress. This is a collection-wide review; change only demonstrated issues, without redesigning boards, changing screw positions/colors, altering recipes or resetting saves.

## Review scope

- All twelve boards on phone and tablet: framing, coaching/overflow clearance, rotation, zoom/Fit, settings, hint taps and resume.
- Real pointer swipes and PLAY buttons for every collection card, including the last row.
- Earned phone campaign from Toaster through Diner Booth, zero-move and mid-board resume, two free trays/no tools, first-clear rewards, actual Next buttons and twelve-of-twelve return.
- Tablet replay through all twelve boards using current saved palette variants, restored tray/rack/part state, replay rewards and completion navigation.
- Existing progress/frontiers and unfinished saves; shared persistent tools, eight-hole overflow limit, interrupted purchases/recovery, rewarded test ads, test shop and Diner music.

## Findings so far

All twelve phone/tablet control checks and all 24 card-click checks passed. Native captures were reviewed for clipping, readability and toy/overflow separation. No board or opening-screen changes have been needed. The older collection test's six-board denominator was updated to twelve; this is test maintenance only.

## Device checklist

1. Scroll to the final Diner row and enter boards in portrait/landscape; retain existing progress.
2. Check rotation, zoom/Fit, screw visibility and settings on a few early and later boards.
3. Leave/resume with waiting overflow screws and an active bonus; check inventory and attempt state.
4. Confirm the Soda Fountain → Waffle Iron transition and Diner Booth → twelve-board catalog ending.
5. Spot-check the opening screen and another collection.

## Evidence

Logs/RetroDinerPolish contains native captures, two contact sheets and per-board campaign/replay measurements. All 107 distinct automated checks passed. The 24 full clears covered 2,562 pointer-driven removals, with two free trays and no bonuses. Both actual completion-button flows returned to Retro Diner showing twelve of twelve complete. Zero-move and mid-board saves restored the same attempt and rack/tray/part state. First-clear 15/replay 3 rewards and original campaign-frontier isolation passed. Native phone review remains separate.

## Outcome

The review found no defects requiring runtime or layout changes. The opening and all 42 approved board designs, screw positions/colors, recipes, physical rules, rewards, inventory and save formats are unchanged. Added collection-wide regression checks and updated the older six-board collection-test denominator to twelve.

## Measured collection review

| Diner board | Object | Screws / parts | Initially blocked | Peak overflow (phone / tablet) | Smallest framed head (phone / tablet px) |
| --- | --- | --- | --- | --- | --- |
| 1 | Retro Toaster | 96 / 8 | 42 | 4 / 4 | 23 / 24 |
| 2 | Milkshake Mixer | 90 / 9 | 26 | 4 / 4 | 23 / 22 |
| 3 | Coffee Machine | 96 / 9 | 40 | 4 / 4 | 20 / 20 |
| 4 | Cash Register | 102 / 10 | 45 | 4 / 4 | 19 / 19 |
| 5 | Retro Jukebox | 108 / 10 | 55 | 4 / 4 | 18 / 16 |
| 6 | Soda Fountain | 114 / 10 | 50 | 4 / 4 | 19 / 20 |
| 7 | Waffle Iron | 90 / 10 | 23 | 4 / 4 | 12 / 11 |
| 8 | Countertop Scale | 105 / 11 | 35 | 4 / 4 | 16 / 12 |
| 9 | Tabletop Fan | 120 / 12 | 36 | 4 / 4 | 12 / 11 |
| 10 | Pie Display Case | 120 / 12 | 46 | 4 / 4 | 12 / 13 |
| 11 | Ice Cream Cart | 120 / 12 | 37 | 4 / 4 | 13 / 12 |
| 12 | Diner Booth | 120 / 12 | 47 | 4 / 4 | 12 / 10 |

The initial tablet fixture incorrectly used the shared spatial-color signature for Soda Fountain, whose color mix has its own versioned recipe. The fixture now selects the signature only when a catalog entry exists. The complete tablet replay was rerun; production save validation was unchanged. The first complete replay also reached the catalog but its final frontier assertion exposed missing migration flags in the artificial test setup. Those flags are now explicit, with an early frontier assertion before play. DinerPolishReplayVerified.xml supersedes both earlier same-named cases; production save/migration code is unchanged.

Head sizes are measured after the hint frames each target, rather than solely from the starting view. Assisted tap diameter is 44 px on phone and 56 px on tablet, with zoom available. Counts describe the approved layouts; difficulty was not retuned. Captures include all twelve initial views in both layouts, first/last catalog rows and both collection endings.

## Build and preservation

Build succeeded with zero errors and 13 existing warnings; 49 scenes. Signed APK: Logs/UnscrewWonders-RetroDinerPolish.apk (83,644,906 bytes). SHA-256: 0DC766F4504FD8D59AED624262920F1A4A404CF4D5778A81F38732838F8E5B16. Existing app certificate verified; package/version remain com.lunyxinteractivestudios.screwpuzzle / 0.9.0 (6), ARM64, minimum API25 and target API36. Install over the existing app to retain local saves.

1,147 of 1,148 baseline files are unchanged; only RetroDinerCollectionTests.cs changed. All 371 runtime/resource/scene files match root, both isolated test copies and builder. Test sessions used isolated preferences.

Evidence: Logs/RetroDinerPolishValidation.json, RetroDinerPolishPreservation.json, RetroDinerPolishCopyAudit.json, RetroDinerPolishApkVerification.json and the per-board JSON/captures in Logs/RetroDinerPolish.

User testing passed; twelve-board Retro Diner polish approved before Whac-A-Mole work.
