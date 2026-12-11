# Level 10: Toy Ferris Wheel

The approved nine puzzles remain in place, with Jack-in-the-Box at Level 7,
Toy Telephone at Level 8, and Wind-up Duck at Level 9. The new Ferris wheel is
Level 10, unlocked directly after the duck.

## Toy and puzzle

The miniature wheel has six colorful passenger cars with cream canopies, a star
hub, front and rear wheel rims, a teal support stand and a coral FUN FAIR base.
The axle housing opens to reveal the drive gears. All obstacles belong to the
wheel itself; there are no additional cages or remote retaining covers.

There are 30 screws across ten removable assemblies: Sun, Mint, Rose, Sky, Violet
and Peach cars; front wheel; axle cover; motor; and underside service plate.

Three cars cover individual front-wheel hub fasteners with their canopy/pivot
parts. Removing one car frees its own bolt without requiring the other cars first.
The alternate cars' mounting ears sit behind the actual front wheel rim. When the
front wheel comes away, those mounts and the rear axle cover become accessible.
Removing the axle cover exposes the motor bolts and drive gears.

The two-free-tray solution requires four waiting rack spaces. The exposed underside
service plate offers tempting early moves that can fill the rack before needed
cars are released. The fifth waiting screw still causes Game Over and one lost
life. Fastener access is decided by colliders, never dependency tables.

Canopy clearance is intentionally sufficient for exposed mounting bolts to be both
physically removable and visible to Hint and normal tapping. Fixed wheel supports
are part of the toy's structure.

## Progress and saves

- Displayed level: 10; stable save ID: `toy-shop-016`; board ID: `toy-ferris-wheel`.
- Existing duck winners unlock the wheel on update without replaying the duck.
- Duck's Next Level button opens the wheel. Its approved puzzle content is unchanged.
- Each level keeps its independent run/completion records. Earlier phone saves and
  shared lives remain compatible.
- Current final-level completion offers Toy Shop, Home and Replay.

## Playtest checklist

1. Install as an update; verify existing progress and lives remain.
2. Confirm the shop has ten distinct toys and the wheel is Level 10, unlocked after Duck.
3. Turn and tilt the toy. Check that the passenger cars, wheel rims, hub and rear
   axle housing are easy to recognize.
4. Remove one exposed car and inspect the hub bolt it uncovers. The other covered
   bolts should remain blocked by actual cars, not an invisible order requirement.
5. After removing the front wheel, check the remaining car mounts are visible and
   tappable. Try Hint, normal tapping, zoom and the rear motor view.
6. Complete with two free trays. Try the underside service plate early; overflow
   should cause one Game Over and charge exactly one life. Retry restores the toy.
7. Leave with four screws waiting, close/reopen, and resume. Verify rack, trays,
   removed cars and wheel parts return correctly, independent of other levels.
8. Finish and replay; completion should remain recorded. Check Toy Shop and Home.

APK: `Logs/UnscrewWonders-FerrisWheelLevel10-20261026.apk`.

## Verification (2026-10-26)

- 42 targeted checks passed across the new wheel, approved duck/phone/jack,
  earlier difficulty, individual physical blockers, hints, two-tray solutions,
  old-phone save compatibility, progression, navigation and shared lives.
- The wheel was played through with real hint picking and per-fastener coverage
  checks. Its four-space rack checkpoint restored the same screws, tray state,
  rack count and attempt identity. Early service-plate moves caused one-life failure.
- Two visual/shop checks passed. Portrait start, rack checkpoint, rear motor
  reveal, completion and shelf renders were inspected.
- The two upper passenger canopies were lowered slightly to make exposed mounting
  bolts visible and selectable from normal hint views; no shared picking rules changed.
- APK build succeeded with zero errors and the approved package/signing certificate.
  Built runtime source files match the workspace. Install over the current build.

Evidence: `Logs/UnityTests/20261026-154618-0cc7aa49/validation.xml`,
`Logs/FerrisWheel10Preview.xml`, `Logs/FerrisWheel10Shop.xml`,
`Logs/FerrisWheelLevel10AndroidBuild.log`, and `Logs/FerrisWheelLevel10Verification.json`.
