# Level 9: Wind-up Duck

The nine-toy sequence keeps the original six, Jack-in-the-Box at Level 7, and the
approved uncaged Toy Telephone at Level 8. The new Wind-up Duck is Level 9.
No repeat variants are required.

## Toy and puzzle

The duck has a yellow molded body, friendly face, orange beak and feet, feathered
wings and tail, and a metal butterfly winding key. The body opens to reveal a
clock spring and meshing gears. All obstacles belong to the duck: there are no
external bars, caps, cage or retaining frames.

There are 27 screws across nine assemblies: left wing, right wing, body shell,
tail, winding key, gear cover, clockwork, belly panel, and feet.

Each wing frees its own body fastener. The third body screw is beneath the tail.
Players may take an exposed body screw while the opposite wing remains attached;
no invisible assembly-order lock prevents it. The shell covers the key-bearing
fasteners, the bearing covers the gear cover, and the cover hides the clockwork.
The clockwork mounting plate and foot carrier both obstruct the belly-panel
fasteners until they are removed.

The layout has a solution using the two free trays and requires four waiting
rack spaces. The exposed tail and feet offer optional moves that can consume
space too early. Filling the fifth rack hole still causes Game Over and one
life loss. Lives, regeneration and all eight approved puzzle layouts are unchanged.

## Progress and compatibility

- Displayed level: 9; stable save ID: `toy-shop-015`; board ID: `wind-up-duck`.
- Telephone winners unlock the duck on update; others unlock it by winning Level 8.
- The phone's Next Level button opens the duck directly. Its puzzle content stays intact.
- Duck runs and completion are independent of every earlier level.
- The current final-level completion offers Toy Shop, Home and Replay.
- Per-screw dependency metadata validates the duck's split wing access. Runtime
  blocking continues to use real geometry, never that metadata.

## Phone playtest

1. Update over the approved phone build. Check existing progress and lives remain.
2. Confirm Duck is Level 9 and unlocks after Telephone; there are nine distinct toys.
3. Inspect the wings, tail, winding key and underside. Each blocked screw should
   have a recognizable duck part in its exit path.
4. Remove one wing and try its body screw before clearing the other wing. It
   should be removable when its path is clear.
5. Complete the puzzle with the two free trays. Check Hint, tilt, rotation and zoom.
6. Take feet screws early; confirm rack overflow loses one life, and Retry restores
   the full duck without touching another level's save.
7. Leave with four screws waiting, close/reopen, and resume. Check rack, tray and
   screw state are restored. Finish, replay, and confirm completion remains saved.
8. Report whether the duck's appearance and rack choices feel as clear and enjoyable
   as the approved jack and phone. Lundyn can repeat these checks when available.

APK: `Logs/UnscrewWonders-WindUpDuckLevel9-20261026.apk`.

## Verification (2026-10-26)

- 38 targeted checks passed across the nine-level registry, duck, approved phone
  and jack, old-phone save compatibility, original difficulty, Home/navigation,
  resume/replay, physical blocking, rack failure and shared lives.
- The final duck passed its three gameplay/progression checks again after model
  polish, together with a full rendered playthrough. The shelf-art/navigation
  check also passed.
- Per-fastener coverage was checked throughout the duck playthrough, including
  exposed body screws while the opposite wing remained attached.
- The two-free-tray solution peaks at four waiting screws. The early-feet route
  fills the fifth hole, loses one life, and restores correctly on Retry.
- Portrait start, rack checkpoint, clockwork reveal, completion and shop renders
  were inspected. The new artwork is rendered from the actual 3D toy.
- Android build succeeded with zero errors, the same package/signing certificate,
  and runtime source files matching the workspace.

Evidence: `Logs/UnityTests/20261026-150637-8212c9db/validation.xml`,
`Logs/WindUpDuck9FinalPreview.xml`, `Logs/WindUpDuck9Shop.xml`,
`Logs/WindUpDuckLevel9AndroidBuild.log`, and `Logs/WindUpDuckLevel9Verification.json`.
