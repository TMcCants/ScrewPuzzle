# Gumball Machine phone playtest

Build a fresh APK in the main Unity project with **Tools > ScrewPuzzle > Build 3D Workshop Android Test**. Install that APK and scroll to **6. GUMBALL** in the Toy Shop.

## What changed

- Sixth Toy Shop board: a cherry-red gumball machine with a clear globe, colorful gumballs, coin door, crank, dispenser and pedestal.
- 27 small recessed plus-head screws hold nine removable assemblies, including three gumballs with three screws each. Rotate to reach the sides, back, top and underside.
- Two separate stages require two holding-rack spaces. Stored screws automatically transfer when their matching tray becomes available.
- The two free trays are sufficient. Bonus trays, ads and boosters are not required.
- Resume restores the removed parts, rack and tray progress. Replay changes the color mapping while preserving the solution.
- Existing five toy layouts remain unchanged by this addition. The recent compact trays and touch improvements are retained.

## Check on the phone

1. Confirm the sixth card has its gumball-machine picture and opens the correct board.
2. Let the help panel collapse. Rotate fully and check that the toy and screw targets remain clear of the rack and buttons, especially on Lundyn's unfolded Z Flip7.
3. On the first run, the two yellow door screws should wait in the rack. Finish the door and crank to open the yellow order and see those screws transfer.
4. Reach the globe's side screws and top screw with ordinary thumb taps. They should respond without repeated tapping.
5. Leave for the Toy Shop with screws in storage, then Resume. Confirm the exact state returns.
6. After removing the globe, unscrew the pink, mint and lavender gumballs. Continue through the second storage stage, back panel, dispenser and underside screws. All nine assemblies should come away, ending in the celebration with an empty rack.
7. Replay and finish again using only the free trays; the colors may change.

The automated checks exercise complete playthroughs, replay, resume, storage necessity and free-tray solvability. Editor previews use 1080 × 2520; physical-device touch response still needs this playtest.

Final validation: all 16 selected Unity cases passed (`Logs/gumball-final.xml`), including the rendered phone check, complete first-run and replay tapping, both storage gates, resume, full disassembly, navigation, progression, home and shared-rack regressions. The exhaustive layout audit confirms that zero or one storage space cannot solve this board, while every legal route with two storage spaces and the two free trays can finish.

Changes are local and have not been published to GitHub.

## Gumball screws and reported blockage after the door

The expanded 27-screw level passes storage solvability, full first-run/replay tapping and rendered preview checks (`Logs/gumball-balls.xml`, 3 cases). A separate regression removes the door and crank with normal taps, without hints or automatic rotation (`Logs/gumball-crank.xml`, 1 case, passed). The player subsequently confirmed completing the level but found reaching the screws difficult. The shared zoom slider now addresses visibility and size; phone testing is still needed. The earlier `UnscrewWonders-GumballFix.apk` does not include the expansion or zoom.

## Android startup correction (October 21)

The connected phone's Unity log showed `SphereCollider` removed from the player, followed by a null-reference exception during gumball construction. This stopped initialization before the screws and rotation component were created. `Assets/link.xml` now preserves the primitive collider types, and the gumballs explicitly reference `SphereCollider`.

The globe now uses a dedicated Resources glass shader with a nearly transparent center and a visible rim, rather than runtime Standard transparency keywords. The updated Editor checks passed initial door picking, complete playthrough/replay, storage proof and rendered phone preview (`Logs/gumball-glass.xml`, 3 cases). A fresh Android build and physical-phone retest are required; reinstalling an old APK will retain the fault.

The corrected Android build succeeded (`Logs/gumball-android-fix.log`). Its generated native registration includes SphereCollider, CapsuleCollider and MeshCollider, and the glass shader compiled for GLES3 and Vulkan. Install `Logs/UnscrewWonders-GumballFix.apk` over the existing Workshop test app for the physical-phone retest. This APK has not been installed automatically.
