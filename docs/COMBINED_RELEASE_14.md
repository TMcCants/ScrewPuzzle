# Combined internal-testing release 14 (0.9.8)

Status: verified and ready for upload to internal testing. Requested by the user on December 11, 2026. No Play Console upload or publishing has been performed.

Verified bundle: `Logs/UnscrewWonders-CombinedReview-0.9.8-14.aab`.

## Included

- Guided Radio tutorial, Skip, replay through Settings > How to Play, and stronger tutorial contrast.
- Front-facing and solid-object occlusion checks for Phone and Countertop Scale labels.
- Whac-A-Mole deck fasteners above the retained mesh; intentional Cabinet Shell rail blocking preserved.
- Dance Arcade fasteners on arrow tiles, clear of raised arrows and trim.
- Grand Piano interior tuning-rail, frame/action and case-edge mounting corrections.
- Cross-board accessible-head visibility corrections, guarded against unrelated saved layouts; names, colors, counts, assemblies, tray orders and save signatures preserved.
- Existing Store products, Google Play billing, optional rewarded ads and account/save functionality retained.

## Validation

The build source and correction data match the isolated test copy. All 60 boards / 7,443 screws passed rendered-geometry exposure, mandatory-prerequisite, physical dependency and reset-pose checks. All 120 native saved-action solution/replay checks passed, including halfway leave-and-resume checkpoints. The Whac purple-rail before/after check passed separately.

Android build succeeded with 0 errors and 15 warnings. All 67 scenes are included. Bundletool validation, the existing upload-key signature, package identity, version code 14 / version name 0.9.8, target API 36, non-development settings, BILLING/AD_ID permissions, disabled analytics collection and 16 KB bundle/native-library alignment all passed. Native Google Play billing is selected and test coin/refill options are disabled. The 294 checked game/configuration files match the source copy. Source project version metadata is synchronized to 0.9.8 / 14. Generated signing settings were scrubbed after the build.

Artifact size: 100,984,925 bytes. SHA-256: `70A22BAA9253BFEB3B286CA468B230DE9909EDEDA64F3C987EA036C968354CB9`. Records: `Logs/CombinedReviewBuild.json`, `Logs/CombinedReviewVerification.json`, `Logs/CombinedReviewSourceAudit.json`. Device verification should follow the Play internal-testing update.

## Known open items

- Earlier Clock-number report still needs a specific board/level identification; no Clock model has been guessed or changed.
- Automatic ads granting bonuses remains deferred by the user. No ad reward behavior change is included.

## Release notes

```text
<en-US>
Added a guided first-board tutorial with clearer instructions and a replay option.
Improved screw visibility and placement across the puzzle boards.
Fixed numbers showing through the backs of the Phone and Countertop Scale.
Improved the Grand Piano, Whac-A-Mole, and Dance Arcade boards.
</en-US>
```

## Play Console steps after artifact verification

1. Open Unscrew Wonders > Test and release > Testing > Internal testing.
2. Create a new release and upload the version 14 AAB above.
3. Confirm version code 14 / version name 0.9.8; use release name `14 (0.9.8) — Combined board fixes`.
4. Paste the release notes above, then select Next.
5. Review any errors and warnings. Missing native debug symbols/deobfuscation information are diagnostic warnings; resolve actual release-blocking errors before continuing.
6. Save and publish to internal testing. Confirm the existing tester list is selected.
7. Testers use the same existing opt-in link and update from Google Play. Update the installed app instead of uninstalling to retain local progress.

Previous version 11–13 AAB files are superseded and must not be uploaded as this combined release.
