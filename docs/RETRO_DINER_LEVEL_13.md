# Retro Diner — Level 13: Retro Toaster

The new Retro Diner collection begins with Level 13, unlocked after completing the Toy Shop carousel. Its stable save ID is `retro-diner-001`; its board ID is `retro-toaster`, with challenge profile 19. The twelve approved Toy Shop levels retain their IDs, models, artwork and challenge definitions. The approved startup sequence and opening artwork are preserved.

## Collection and puzzle

Collections now shows separate Toy Shop and Retro Diner entries. Each collection has its own board list and completion count: adding diner progress does not change the Toy Shop's twelve-level total. Home Continue follows the existing global progression and independently saved runs. The toaster's Boards and final completion buttons return to Retro Diner.

The toaster has a coral casing, chrome slot frame, two toast slices, cream browning dial and lever, mica heater panels with copper elements, spring-loaded bread carriage, and removable crumb tray. The diner uses its own generated, softly lit booth-and-counter backdrop.

There are 24 screws across eight removable assemblies: lever handle, front shell, front heater, rear shell, rear heater, chrome top, spring carriage and crumb tray. The lever covers only one front-shell bolt; the other two are immediately removable. The front shell conceals the heater and top-cap mounts. The chrome cap's folded rear lip conceals the rear fasteners, and its center rail covers the carriage mounts. No extra cages or invisible lock-order rules are used.

The two-free-tray solution requires two waiting rack spaces, providing a welcoming introduction to the new collection while preserving planning choices. There are nine red, nine blue and six yellow screws, with exactly matching tray capacity. Taking the three yellow crumb-tray screws and two yellow lever screws before a yellow tray opens fills the rack and costs exactly one life.

## Music

The Retro Diner has an original 32-second instrumental loop, **Countertop Swing**, composed with warm piano-like chords, walking bass, a light melody and quiet brushed accents. It uses the same underlying synthesis approach as the existing game score, with no external recording or service required.

The collection scores fade between each other at a low volume. The Toy Shop composition itself is unchanged. The diner loop persists between its collection page and toaster, and fades away when returning to Home or the Toy Shop. The existing Music preference controls both scores; sound effects retain their independent setting. Both sources pause and silence on focus/pause loss, and resume gradually.

## Phone checklist

1. Install as an update. Check existing completion, runs, lives and the approved opening remain.
2. Open Collections. Toy Shop should still show twelve levels; Retro Diner should show only the toaster at Level 13.
3. Verify Level 13 unlocks automatically for existing carousel winners, while unfinished Toy Shop players see it locked.
4. Enter Retro Diner, listen to the music transition, and start the toaster. Try Music off/on, the independent effects toggle, background/resume and returning to the Toy Shop.
5. Remove either free front-shell screw while the lever is still attached. Its covered screw should remain blocked until the lever comes off.
6. Open the casing and chrome top; inspect the heater elements and spring carriage. Complete with two free trays.
7. Try the crumb tray early; overflow should trigger one Game Over and one lost life. Retry should restore the board.
8. Leave with waiting screws and resume after reopening. Finish, replay and return via Boards; confirm diner navigation and separate completion counts.

APK: `Logs/UnscrewWonders-RetroDinerToasterLevel13-20261026.apk`.

## Verification (2026-10-26)

- 47 gameplay, progression, collection-navigation and music checks passed, including regression play-throughs of the approved carousel, rocket, wheel, duck, telephone and jack.
- The toaster's physical blockers were audited after every move. Real Hint/tap picking completed it with two free trays; the waiting-rack checkpoint restored the same attempt and part/tray state. The crumb-tray detour caused exactly one lost life, and Retry preserved another level's save.
- Collection counts and locked/unlocked routes, Toaster-to-Diner return navigation, mute/unmute, application pause/resume and both directions of the collection music fade passed. The diner score passed amplitude, RMS and loop-boundary checks.
- Four preview/export checks passed. Toaster start, exposed carriage, Collections and the diner shelf card were inspected. Previews are under `docs/art/RetroDiner_*`; music audition: `docs/audio/RetroDiner-CountertopSwing.wav`.
- Protected Toy Shop models, scenes, artwork and gameplay scripts match their prior hashes. The only changed protected integration file is the completion menu's collection-aware return caption. Home code outside the Collections menu is identical, including the approved opening. The original Toy Shop composition and synthesis function are identical.
- APK build succeeded with zero errors. Package and signing certificate match the previous build; runtime and Editor build sources match the workspace. Install as an update. Device confirmation remains pending.

Evidence: `Logs/Toaster13Validation.xml`, `Logs/Toaster13Preview.xml`, `Logs/Toaster13Shop.xml`, `Logs/RetroDinerToaster13AndroidBuild.log` and `Logs/RetroDinerToaster13Verification.json`.
