# Retro Diner — Level 17: Retro Jukebox

The jukebox follows the approved cash register. Stable level ID: `retro-diner-005`; board ID: `jukebox`; challenge profile: 23. Existing register winners unlock it on update without replay. Retro Diner now contains five levels; the twelve Toy Shop levels remain unchanged.

The plum cabinet has a smooth chrome crown with warm gold trim, amber side lights, cream song cards, a visible vinyl record, selection keys, a coin slot and a gold speaker grille. Removing the panels reveals a speaker, amplifier valves, a record deck with tonearm, and rear drive gears. Its ten assemblies carry 30 screws: nine red, nine blue, six yellow and six green.

Green screws appear in pairs on the selection console, amplifier and record motor. The two free trays can complete the entire board; its optimal route needs three waiting-rack spaces, compared with two on the register. Two green trays appear in the normal queue. Bonus trays remain optional, and five waiting screws still cause a one-life failure.

Actual model geometry controls screw access. The coin-slot trim covers the middle grille bolt while the outer pair remain free. The grille hides the speaker, the speaker hides the amplifier, the record window hides its mechanism, and the crown return covers the rear access panel. No invisible dependency locks or external retaining cage were added.

The opening, earlier approved models and artwork, green shade, lives rules and diner music are preserved.

## Device checklist

1. Install as an update and confirm progress and lives remain. A completed register should unlock Level 17 immediately.
2. Check the jukebox card, chrome crown, vinyl record, song cards and side lights. Rotate to inspect the rear and underside.
3. Confirm the outer grille screws are initially free while the coin-slot trim blocks the middle one. Remove the trim and check the middle screw becomes accessible.
4. Plan the selection console, amplifier and rear motor releases around the four colors. Complete with the two free trays; check stored screws transfer when matching trays open.
5. Leave with three screws waiting, reopen and resume the same attempt.
6. Deliberately fill all five rack holes. Confirm exactly one life is lost and Retry restores the board.
7. Complete and replay the jukebox, then return to the five-level diner. Check the opening, previous boards and music remain as approved.

Current APK: `Logs/UnscrewWonders-JukeboxLaunchFix-20261027.apk` (regular Build And Run app package).

## Verification

74 gameplay and regression checks passed across the regression run and final jukebox recheck, plus two visual checks. The initial hint route could fill the rack; it was corrected to prioritize matching trays along a safe three-space route, and the full 30-move physical picking/audit, save/resume, win and replay passed again. The original failed report is retained as diagnostic history; the verification record uses the latest result for each named test.

The two-free-tray solution was verified, and a search ruled out completing the puzzle with fewer than three waiting spaces. The five-hole rack overflow costs exactly one life, and retry preserves another level's saved attempt. The collection thumbnail, launch action, front view and exposed rear motor were checked.

All 244 protected existing files match their pre-change hashes. All 68 runtime/editor source files match the build copy. Device testing remains pending. Evidence and APK integrity are recorded in `Logs/RetroDinerJukebox17Verification.json`.

Previews: `docs/art/RetroDiner_Level17_Phone.png`, `RetroDiner_Level17_Rack.png`, `RetroDiner_Level17_Motor.png` and `RetroDiner_Level17_Collection.png`.

APK build succeeded with zero errors and 13 SDK warnings. The approved package and signing certificate were verified. Install over the current build to preserve progress.

## Launch correction and object palette (2026-10-27)

The normal Editor build list omitted the jukebox scene, while the custom APK helper included it. Consequently a regular Unity Build And Run could display Level 17's card but could not load the scene. The project build list now includes `RetroDiner_Jukebox3D.unity`. The navigation regression checks every published card's scene against enabled EditorBuildSettings entries, preventing Editor-only scene loading from hiding omissions. The corrected APK is built from the actual enabled Editor build list.

The jukebox now uses plum cabinet paint, navy panels and warm gold crown lights instead of repeating coral and teal. Screw colors, puzzle layout, save signature, earlier approved boards and opening remain unchanged. Its shelf thumbnail was rendered again from the revised model.

The full jukebox solution now runs through BeginPointer/EndPointer with on-screen bounds and UI raycast checks. A separate regression clicks the real PLAY button through the event system and requires the scene to be present in the normal build list. Focused evidence: `Logs/Jukebox17LaunchFix.xml` and `Logs/Jukebox17PlayButtonFix.xml`.
All 11 focused launch, pointer, gameplay and visual checks passed. The corrected APK built with zero errors and one SDK warning. Its package and signing certificate match the installed regular Build And Run app (ScrewPuzzle-v0.13.apk), so it can update that app without clearing progress. All 244 protected files and all runtime/editor build sources remain verified. Evidence: Logs/Jukebox17LaunchFixVerification.json. Device retesting is pending.
