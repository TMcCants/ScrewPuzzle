# Level 8: Toy Telephone

The original six toys and approved Jack-in-the-Box remain Levels 1–7. The new
rotary telephone follows the jack directly as Level 8. There are no required
repeat-board variants.

## Puzzle and model

The phone has 27 screws in nine removable assemblies: receiver handle, cradle,
earpiece, mouthpiece, rotary dial, bell cover, bells, gearbox and base.
Its cream receiver, coral casing, numbered rotary dial and curled cord distinguish
it from the earlier toys. Removing the dial and shell exposes twin brass bells,
their striker and the return gears.

The puzzle alternates between receiver and base parts. The receiver handle covers
the cradle screws. The cradle seats cover the receiver-cup screws, and the cups
cover mounting screws for the dial and casing. The casing covers the bells; the
bell mounting plate and bottom plate cover the lower mechanism's screws.
There are no external braces, tabs, cage or retaining ring. The molded coral
casing and numbered rotary dial remain unobstructed in the starting view.
All blockers are actual colliders on phone parts. Dependency tables validate the
puzzle but never impose invisible locks.

A solution with the two free trays requires four waiting rack spaces. The exposed
underside base is an optional early move that can fill the rack before the next
color is uncovered. Five waiting screws still end the attempt and cost one life.
Shared lives, refill timing, hints, zoom and the seven approved puzzles are unchanged.

## Progress and saves

- Stable save ID: `toy-shop-014`; displayed level: 8; board ID: `toy-telephone`.
- Winning the jack unlocks the phone. Existing jack winners get access on update.
- Jack retains stable ID `toy-shop-013` and its approved puzzle content.
- Old repeat-board keys are retained but excluded from the shop and Continue.
- A one-time unlock normalization prevents obsolete unlock values up to 13 from
  bypassing the real jack and opening the phone prematurely. Actual wins remain.
- The phone saves its rack, trays, screws and attempt separately. Reset/replay
  affects only this phone run. Completion remains recorded.
- Finishing the phone currently offers Toy Shop, Home and Replay.

## Lundyn's checklist

1. Install as an update. Confirm existing wins, unfinished games and lives remain.
2. Confirm Jack is Level 7, Telephone is Level 8, and the phone unlocks after the jack.
3. Inspect the receiver handle, cradle, both receiver cups and underside.
   Confirm each blocked screw has a visible obstruction that comes away naturally.
4. Follow the receiver/base route. Check that the dial-mounting fasteners beneath
   the receiver and the bell reveal are clear. Try rotation, tilt, zoom and Hint.
5. Try the base screws early. Confirm the fifth waiting screw causes Game Over,
   costs one life, and Retry restores the phone without touching another save.
6. Finish with two free trays. Report whether the choices feel fair and whether
   the phone meets the jack's standard for visual clarity and enjoyment.
7. Close/reopen with four screws waiting, resume, finish and replay. Confirm the
   same rack/trays return and the phone's completion stays saved.

Current APK: `Logs/UnscrewWonders-TelephoneNatural-20261026.apk`.

The previous blue-cover and gray-bracket builds are superseded. Their external
framework has been removed entirely, rather than recolored. The new model retains
the same screw identities, color/tray relationships and required rack capacity.
An actual save exported from the earlier framed model restored six removed screws,
four waiting screws and its original attempt ID, then completed on the redesign.

## Natural-parts redesign verification

- Exact physical coverage, two-free-tray completion, four-space rack demand,
  failure/retry, midpoint resume, replay and progression checks passed.
- A regression assertion forbids external retainer renderers on the phone.
- The previous-build save fixture is in `Assets/Tests/EditMode/Fixtures/TelephonePreviousBuildRun.json`.
- Evidence: `Logs/TelephoneNaturalFinal.xml`, `Logs/TelephoneNativeSaveCompatibility.xml`,
  `Logs/TelephoneNaturalPreview.xml`, and `Logs/TelephoneNativeShop.xml`.
- Build log: `Logs/TelephoneNaturalAndroidBuild.log`.

## Original build verification (2026-10-26)

- 33 targeted checks passed, including telephone and jack playthroughs, exact
  physical coverage, hint picking, necessary rack demand, early-base failure,
  saved-run restoration, replay, original difficulty, Home/navigation, and lives.
- Two rendering/shop checks passed. The initial view, bell reveal, completion,
  shelf artwork and eight-level shop were inspected in portrait.
- The telephone finishes with the two free trays and peaks at four waiting screws.
- APK build succeeded with zero errors. Its package and signing certificate match
  the approved Jack Level 7 APK, allowing an update that retains existing data.
- All built runtime source files match the workspace versions.

Evidence: `Logs/UnityTests/20261026-110458-054d4f7a/validation.xml`,
`Logs/Telephone8Preview.xml`, `Logs/Telephone8ShopPreview.xml`,
`Logs/TelephoneLevel8AndroidBuild.log`, and `Logs/TelephoneLevel8Verification.json`.
