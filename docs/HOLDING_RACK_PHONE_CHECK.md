# Holding rack and touch playtest

This update addresses Lundyn's first Android playtest. It applies to all five toys.

## Validation completed
- 17 focused regression cases passed across the final targeted runs: rack capacity and chained transfers, save/resume, restart, selection, queued taps, tutorial, hints, tray covers and solvable layout families.
- A separate rendered layout check passed at 1080 × 2520, matching the Galaxy Z Flip7's unfolded inner display. It checked visible screw centers against UI blockers in 16 orientations on each of the five toys, plus top/underside screenshots. This is editor validation; physical phone touch response remains the next playtest.
- Full hint-guided tapping completed all five boards with the two free trays after the compact layout changes.
- Reports are in `Logs/compact-touch-results.xml`, `Logs/compact-phone-results.xml`, `Logs/rack-layout-results.xml` and `Logs/rack-touch-final-results.xml`. Earlier failures in those runs were corrected and rerun; the latest result for each of the 18 cases (including the render check) passes.
- Test runs used a separate project copy and separate player preferences; they did not clear the main project's saved progress.

Build a fresh APK with **Tools > ScrewPuzzle > Build 3D Workshop Android Test** in the main Unity project. Install that new APK for the device check. The changes are local on `codex/workshop-rack-and-touch`; this update has not been published to GitHub.

## Changes
- The large instructions panel hides after six seconds. Tap **?** to reopen it; **Reset View** is inside that panel. Reopened help hides after ten seconds.
- Five neutral holding holes accept screws when no open color tray matches. Stored screws transfer automatically as matching orders become available.
- The four color trays are 18% smaller in each dimension; the rack is shorter and the whole storage area sits lower. The entire locked cover opens its unlock preview, preserving an easy tap target.
- Matching screws can still be collected when storage is full. Nonmatching screws stay attached and show an explanation.
- Small finger movement no longer requires releasing on precisely the same collider. Nearby visible screw heads have additional screen-space selection tolerance; covered screws remain blocked.
- One deliberate next tap can wait for the current animation. Dragging, touching UI, resetting, or losing focus cancels that pending selection.
- Unfinished runs restore the rack, tray progress and removed parts together.

## Check on Lundyn's phone
1. Open each toy. Confirm the large panel disappears, the toy is unobstructed, and **?** brings instructions and **Reset View** back.
2. Tap front, rear, top and underside screws with normal thumb movement. Check that one intended tap removes one screw, neighboring screws are not selected by mistake, and dragging never removes a screw.
3. Tap another available screw during an unscrew animation. It should follow once, without repeated tapping. Drag or tap a UI control before it starts to cancel that pending selection.
4. Collect a color absent from the two open trays. It should land in the holding rack. Complete an open tray and watch stored screws move to matching orders.
5. Fill the rack. A further unmatched screw must stay attached; matching screws should still work. No screw should disappear or count twice.
6. Leave a board with stored screws, reopen it, and confirm the same rack and board state. Restart should empty storage and restore all parts.
7. Complete each board using only the two free trays. Report any point where no useful move is possible and which screws/colors remain.

## Difficulty and boosters
Current layout families remain unchanged for this control/storage playtest. Extra storage may make them easier. Next tune screw dependencies and tray order using observed storage pressure and solve time, with a verified free solution for each layout. Missed taps should never supply difficulty.

Drill is intended to add a hole to this shared rack. Sweep is intended to clear its collected screws with correct outstanding-order accounting. Neither booster, real ads nor purchases are implemented by this update.
