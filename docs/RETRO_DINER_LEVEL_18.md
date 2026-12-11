# Retro Diner — Level 18: Soda Fountain

The fountain follows the approved jukebox. Stable save ID: `retro-diner-006`; board ID: `soda-fountain`; challenge profile: 24. Existing jukebox winners unlock it on update without replay. Retro Diner now contains six levels; Toy Shop remains twelve.

The fountain uses cherry-red enamel, ivory panels and polished chrome. Three paddle handles and downward-facing spouts sit over a projecting cup shelf and removable drip grate. Opening it exposes syrup valves, cooling tubes, a drain basin and a rear carbonator pump. Ten removable assemblies carry 30 screws: nine red, nine blue, six yellow and six green.

## Red screw visibility

Every screw has a wide ivory mounting disc with a dark inner seat. The mount is part of its own removable assembly and sits behind the screw head. Red screws retain the familiar approved red paint; they never rely on a red casing as their immediate background. Automated checks verify all nine red screws have greater than 3:1 luminance contrast against the ivory mount, and every fastener has a dark seat. The standard head and tap target are unchanged.

The actual model controls access. The center tap badge covers the middle fascia bolt; the outer pair remain free. The fascia conceals the syrup manifold, which conceals the cooling coil. The drip grate covers the drain basin, and the hood's rear return covers the service panel and carbonator. Dependency tables document those physical relationships for tests; they do not lock screws.

The two free trays can complete the board, with a minimum demand of three waiting-rack spaces. Bonus trays remain optional. Its color arrangement differs from the jukebox; green appears across the taps, syrup manifold, rear service panel and pump. Five waiting screws still cause exactly one-life failure.

The opening, all approved earlier board models and artwork, screw palette, lives rules and diner music remain unchanged. Level 18 is included in both the normal Unity build list and navigation catalog.

## Device checklist

1. Install as an update or use Unity Build And Run. Confirm progress and lives remain; a completed jukebox should unlock Level 18 immediately.
2. Tap PLAY on the fountain card and confirm the board opens.
3. Check cherry-red, ivory and chrome finishes. Identify each red screw against its ivory mount, especially on the hood and rear cover; rotate and zoom to inspect visibility.
4. Confirm the exposed outer fascia bolts are free while the center badge blocks the middle one. Removing visible covering assemblies should expose their inner screws.
5. Complete with the two free trays. Plan green releases and the drip tray around the rack; confirm automatic transfers when matching trays open.
6. Leave with three screws waiting, reopen and resume the same attempt.
7. Deliberately fill all five rack holes: exactly one life should be lost. Retry should restore the board and leave other saved levels intact.
8. Complete, replay and return to the six-level diner. Check the opening, earlier boards and music remain as approved.

APK: `Logs/UnscrewWonders-RetroDinerSodaLevel18-20261027.apk`.

## Verification

All 86 gameplay, progression, save, lives and navigation checks passed, along with two visual checks. The actual PLAY button and all 30 removals were exercised through pointer input and UI raycasts. Contrast, physical blockers, a three-space two-free-tray solution, save/resume, one-life overflow, retry, replay and existing-player unlock were verified. Evidence is recorded in `Logs/Soda18FinalValidation.xml`, `Logs/Soda18Preview.xml`, `Logs/RetroDinerSoda18AndroidBuild.log` and `Logs/RetroDinerSoda18Verification.json`. Device testing remains pending.

APK build succeeded with zero errors and 13 SDK warnings. The normal Unity scene list includes the fountain. Its package and certificate match the regular Build And Run app; install over the existing app to retain progress. All 249 protected existing files and all 69 runtime/editor source files match their expected hashes. Front, rack and exposed-pump previews are saved in docs/art/RetroDiner_Level18_*.png.
