# Gumball challenge pass — October 25, 2026

Lundyn completed every board without issues after the physical-blocking update,
but found the boards too easy. This pass changes only the gumball board. The radio
and shared physical-blocking, rack capacity, and tray rules stay as they were.

## Changes

- A teal retaining frame attached to the crank physically covers the globe's
  side and top fasteners. The door must come off to reach the crank fasteners.
- A gold rear service cover, connected to the globe collar, covers the body
  fasteners and prevents an early shortcut from the back.
- Four door/crank fasteners must wait in the five-space rack before a new matching
  tray can open. The exposed base has three fasteners of that same waiting color.
  Collecting too many base fasteners early can leave no room to release the frame.
- All 27 screws and nine assemblies can still be removed with the two free trays.
  Replay relabels both screws and trays together, preserving the challenge.

The old reference assembly order is used only by the reference-route audit.
Runtime availability is determined by the actual colliders. Exposed screws never
receive an assembly-order lock; a full rack produces the existing rack-full message.

Changed colors invalidate unfinished saves from the previous gumball layout, so
an older unfinished gumball run starts fresh. Other boards' layouts are unchanged.

## Lundyn's playtest

1. Try the gumball board without hints first. Does it now prompt a pause to plan?
2. Inspect the frame and rear cover. Is it clear which visible part is in the way?
3. Try the underside early. Does the rack make the cost of optional moves clear?
4. If the rack fills, is the cause understandable? Try Restart and a different route.
5. Finish using the two free trays, leave/resume partway through, and try a replay.
6. Compare it with the radio: the radio should still feel like the easy introduction.

Ask whether the challenge feels thoughtful, obvious, or frustrating, and which
move first required planning. Device difficulty and touch acceptance remain pending.

## Automated verification

Seven selected tests passed, covering real initial accessibility, four-space rack
pressure, an early-base mistake, frame/cover removal, full hint-driven completion,
resume, replay, and the unchanged radio interaction tests:
`Logs/UnityTests/20261025-154259-fad4bccb/results.xml`.

The strengthened post-door accessibility check also passed
(`Logs/gumball-challenge-gates.xml`). Front and rear renders were inspected
(`Logs/GumballChallenge-Front.png`, `Logs/GumballChallenge-Rear.png`).

## Phone build

`Logs/UnscrewWonders-GumballChallenge-20261025.apk` built successfully with zero
errors. Its signature verifies and matches the previous Workshop test APK, so
it can be installed over that app. It has not been installed automatically.
