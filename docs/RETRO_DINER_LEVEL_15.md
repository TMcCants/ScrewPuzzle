# Retro Diner — Level 15: Coffee Machine and green screws

The coffee machine follows the approved milkshake mixer. Its stable save ID is `retro-diner-003`, board ID `coffee-machine`, with challenge profile 21. Existing mixer winners unlock it on update without replaying Level 14. Retro Diner now has three levels; Toy Shop remains twelve.

## A gentle fourth-color introduction

Green is appended as enum value 3. Red, blue and yellow retain their saved numeric values 0, 1 and 2. Their materials and UI colors are unchanged. The shared 3D material palette and tray/rack color mapping now support green; earlier board definitions do not gain any green screws or trays.

There is one visible group of exactly three green screws, on the coffee basket's cream mounting band. The normal two free trays begin red and blue. Completing the first red tray opens green next in the ordinary queue. No bonus tray, payment, separate green rack or special removal lock is introduced. The level instructions explain the new color and the red-to-green tray transition.

Players may remove green early: all three fit safely in the holding rack and automatically transfer when green's tray opens. Their stored color and attempt identity survive leaving/resuming. As before, filling all five waiting holes causes Game Over and costs one life.

The level has 27 screws: nine red, nine blue, six yellow and three green, with exactly matching normal-queue capacity. The optimal two-free-tray solution needs one waiting rack space, easing the planning demand while players learn the new color.

## Coffee machine

The cream reservoir sits above a coral brewing housing and chrome filter basket. A glass carafe with coffee, dark handle, warming plate, rear water pump and internal circuit complete the machine. There are nine removable assemblies: water tank, coffee basket, brew housing, coffee carafe, warming plate, pump cover, water pump, control circuit and underside service plate.

The basket conceals one housing fastener; the other two are initially free. Removing the basket and carafe clears the upward warming-plate screws. The reservoir and casing overlap the rear pump cover mounts; opening the pump cover exposes the pump. The lower circuit fastener is unimpeded and remains freely removable even before the casing comes away. Actual mesh geometry decides access throughout.

The approved opening, earlier board models/artwork, saved identities, diner backdrop and music remain unchanged. Shared color rendering was extended without changing earlier RGB paint values or physical blocking rules.

## Phone checklist

1. Install as an update. Confirm prior progress, lives, opening, boards and music remain.
2. Confirm Level 15 unlocks after the mixer and appears as the diner's third level.
3. Identify the three green basket screws and read the short new-color instructions.
4. Clear the three red reservoir screws. Confirm a GREEN tray opens in the free pair while both bonus trays remain closed.
5. Collect the three green screws. Check green tray border, label and filled holes, then normal queue advancement.
6. In another attempt, take green first. Check three green waiting screws, leave/close/reopen and resume, then clear red to transfer green automatically without losing a life.
7. Try taking green and underside yellow screws before their trays open. Five waiting screws should cause exactly one-life failure; Retry restores the level.
8. Check physical blockers, complete with two free trays, replay and return through the diner. Verify earlier levels still use their approved red/blue/yellow layouts.

APK: `Logs/UnscrewWonders-RetroDinerCoffeeLevel15-20261027.apk`.

## Verification (2026-10-27)

- 62 runtime, progression, save/resume, color and music checks passed, including the approved diner and Toy Shop regressions. Two visual/shop checks passed.
- The new green group and single queued green tray were checked explicitly. Red completion opened a labeled, correctly painted GREEN tray in the free pair, with bonus trays closed. Early green screws remained green in the holding rack after resume and automatically collected when their queued tray opened. Five waiting screws still caused one-life failure.
- Individual mesh blockers were audited throughout a real Hint/tap play-through. The unimpeded lower circuit screw is accessible from the start. The normal two-tray solution, replay and level-specific saved attempt passed.
- Enum values for red/blue/yellow remain 0/1/2, and no earlier approved profile contains green. The shared bootstrap differs only by its fourth material and green paint branch; earlier tray paint and rendering are unchanged. All 229 other protected files match their prior hashes.
- Start, green-tray transition and collection renders were inspected. Previews: `docs/art/RetroDiner_Level15_Phone.png`, `RetroDiner_Level15_GreenTray.png`, `RetroDiner_Level15_Interior.png` and `RetroDiner_Level15_Collection.png`.
- APK build succeeded with zero errors and the approved package/signing certificate. Runtime and Editor build sources match the workspace. Install as an update; device validation remains pending.

Evidence: `Logs/Coffee15Validation.xml`, `Logs/Coffee15Preview.xml`, `Logs/Coffee15Shop.xml`, `Logs/RetroDinerCoffee15AndroidBuild.log` and `Logs/RetroDinerCoffee15Verification.json`.
