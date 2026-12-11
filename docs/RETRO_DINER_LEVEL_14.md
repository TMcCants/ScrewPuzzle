# Retro Diner — Level 14: Milkshake Mixer

The milkshake mixer follows the approved toaster. Its stable save ID is `retro-diner-002`, board ID `milkshake-mixer`, and challenge profile 20. Existing toaster winners unlock Level 14 on update without replaying Level 13. Toy Shop remains twelve levels; Retro Diner now contains two.

The mixer has a mint stand and motor housing, satin metal mixing cup with a pink shake, coral cup cradle, cream speed dial, exposed gold motor gears and a removable beater and drip pan. The approved diner backdrop, music, toaster and opening screen remain unchanged.

## Puzzle

There are 27 screws, with nine red, nine blue and nine yellow, across nine removable assemblies: mixing cup, cup cradle, front motor shell, rear motor cover, motor rotor, speed switch, drive shaft, drip tray and underside service plate.

The cup conceals the cradle bolts. The speed selector covers only one front-shell fastener; the other two are unimpeded. The front shell wraps over the rear seam and coupling face, exposing the rear cover, rotor and front-mounted drive coupling when removed. The drive fasteners have a clear forward removal path once the housing comes away, avoiding the fixed mixer base underneath.

The drip-pan fasteners face upward. Its outer bolts are covered by the cradle and overhead housing/control rail; the center bolt is additionally covered by the mixing beater. Removing the corresponding real parts frees the screws independently. All obstruction decisions use visible part meshes, with no artificial retainer cages or invisible ordering locks.

The two-free-tray solution requires three waiting rack spaces, stepping up from the toaster's two. Early underside service screws and yellow cup screws can fill the five-hole rack before the yellow tray opens, causing Game Over and exactly one lost life. Bonus trays are not required.

## Phone checklist

1. Install as an update; confirm existing progress, lives, opening, toaster and diner music remain.
2. Confirm the diner shows the toaster and milkshake mixer, with Level 14 unlocked after a toaster win.
3. Rotate and zoom. Check the cup, cradle, speed dial, motor shell and underside screws are recognizable.
4. Remove either free motor-shell screw while the speed selector remains; its covered bolt should stay blocked. Remove the cup to uncover its cradle.
5. Open the motor housing and inspect the rotor gears and coupling. Try removing the cup and cradle first in another attempt; the drip pan must still follow actual overhead housing and beater coverage.
6. Complete with two free trays. Try the underside service screws early; overflow should charge one life and Retry should restore the puzzle.
7. Leave with three screws waiting, close/reopen and resume. Verify the same removed parts, rack, tray state and attempt return independently of the toaster.
8. Finish, replay and return via Boards. Check separate level completion and the diner collection count.

APK: `Logs/UnscrewWonders-RetroDinerMixerLevel14-20261027.apk`.

## Verification (2026-10-27)

- 53 runtime, progression, saved-run, collection and music checks passed, including approved toaster and Toy Shop regression play-throughs. Two visual/shop checks passed.
- Individual physical obstructions were audited throughout a real Hint/tap play-through. The three-space waiting-rack checkpoint restored the same attempt, tray state and released parts. A separate cup-first branch confirmed that actual housing and beater geometry controls each drip-pan bolt independently. Early service/cup screws caused exactly one lost life; Retry preserved another level's save.
- Portrait start, exposed motor gears and the two-card diner collection were inspected. Previews: `docs/art/RetroDiner_Level14_Phone.png`, `RetroDiner_Level14_Motor.png` and `RetroDiner_Level14_Collection.png`.
- All 227 protected files, including opening, earlier models, scenes, artwork and music, match their pre-change hashes. Runtime and Editor sources in the Android build match the workspace.
- APK build succeeded with zero errors and the same package/signing certificate as the previous build. Install as an update. Device validation remains pending.

Evidence: `Logs/Mixer14Validation.xml`, `Logs/Mixer14Preview.xml`, `Logs/Mixer14Shop.xml`, `Logs/RetroDinerMixer14AndroidBuild.log` and `Logs/RetroDinerMixer14Verification.json`.
