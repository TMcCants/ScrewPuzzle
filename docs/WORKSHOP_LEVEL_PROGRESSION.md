# Toy Shop level progression

The collection has ten distinct toys. [Jack-in-the-Box is Level 7](TOY_SHOP_LEVEL_7.md),
directly after Gumball, followed by the [Toy Telephone at Level 8](TOY_SHOP_LEVEL_8.md)
the [Wind-up Duck at Level 9](TOY_SHOP_LEVEL_9.md), and the
[Toy Ferris Wheel at Level 10](TOY_SHOP_LEVEL_10.md).
The six levels below remain the approved opening sequence. The repeat variants
are excluded from the active sequence. The final shop return is currently at Level 10.

The six approved boards keep their existing geometry, physical blocking rules,
colors, replay layouts, rack capacity, and difficulty. The shared five-life system
and 15-minute regeneration are unchanged.

## Level order

| Level | Stable save ID | Board |
| --- | --- | --- |
| 1 | toy-shop-001 | Radio |
| 2 | toy-shop-002 | Race Car |
| 3 | toy-shop-003 | Toy Robot |
| 4 | toy-shop-004 | Toy Train |
| 5 | toy-shop-005 | Toy Airplane |
| 6 | toy-shop-006 | Gumball Machine |

Fresh profiles start with only the radio unlocked. Winning unlocks the next
level permanently. Replaying a completed level preserves its completion and does
not skip additional levels. Both card buttons and navigation enforce unlocking.
The final completion button returns to the Toy Shop.

Home offers the most recently played unfinished level, then another unfinished
level, then the earliest unlocked incomplete level. When every level is complete
and no replay is unfinished, Home displays ALL LEVELS COMPLETE; the Toy Shop
continues to offer replays.

## Saves and upgrade migration

`WorkshopLevels` owns display order and stable level identity, separate from the
board/scene identity. Saves use `ScrewPuzzle.Level.Run.v1.<level-id>` and completion
uses `ScrewPuzzle.Level.Completed.v1.<level-id>`. Each run retains its layout seed,
move history, signature, and attempt ID. Resetting or replaying one level clears
only that level's unfinished run; completion remains saved.

On first use, `WorkshopLevelProgress` imports previous board completion, unfinished
runs, replay variants, and the last-played board. Existing new records take
precedence. The highest previously completed level unlocks its successor, and an
unfinished later level retains access. Old keys remain intact; a saved migration
marker prevents discarded runs from being imported again. Malformed old run JSON
is ignored. Lives, regeneration timestamps, and player names are not migrated or
reset. Saves are local to the app installation, not cloud accounts.

When extending the collection, retain existing stable IDs and append definitions
to `WorkshopLevels`. A future level can use its own stable ID even if it shares a
board scene. New puzzle/layout content still needs its own design and testing.

## Verification (2026-10-25)

- 31 targeted EditMode/runtime checks passed in an isolated Unity profile,
  covering fresh-player gates, migration, independent saves, play-session
  restart, reset/replay, final-level navigation, Home, completion, existing
  difficulty checks (2,000 seeded train/plane layouts), gumball, and lives.
- Portrait renders inspected for the fresh/partially unlocked shop, Home, and
  Level 1/final completion screens. The final screen offers Toy Shop, Home,
  and Replay without duplicate shop actions.
- Android development APK built with zero errors. It retains the previous test
  package, version 0.9.0/code 6, arm64 architecture, and signing certificate.
  Install it as an update to retain the app's existing local data.
- Puzzle/difficulty and lives source hashes match the approved build snapshot;
  bootstrap changes are limited to progression wiring and level labels.

Artifacts: `Logs/UnscrewWonders-LevelProgression-20261025.apk`,
`Logs/LevelProgressionAndroidBuild.log`,
`Logs/UnityTests/20261025-205742-c78f22ef/validation.xml`.

## Lundyn's phone checklist

- Install as an update over the approved build; confirm old completions, unfinished
  games, and lives remain available.
- On a fresh test profile, confirm Radio is Level 1 and later cards are locked.
- Win Radio; confirm only Level 2 unlocks and NEXT LEVEL opens the race car.
- Leave a level partway through, close and reopen the app, then resume; check the
  screws, rack/trays, and layout match where you stopped.
- Start unfinished games on two unlocked levels; confirm each resumes independently.
- Replay/reset one level; confirm other saves and prior completion remain intact.
- Finish Level 6; confirm the button returns to the Toy Shop and all six remain
  available to replay.
- Confirm a full holding rack still ends the attempt, costs one life, and the
  countdown still restores one life every 15 minutes up to five.
