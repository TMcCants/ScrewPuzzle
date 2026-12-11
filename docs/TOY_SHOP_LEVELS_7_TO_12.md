# Toy Shop expansion: Levels 7–12

**Superseded:** these repeat variants are no longer in the active shop or level
sequence. [Jack-in-the-Box is Level 7](TOY_SHOP_LEVEL_7.md), with new toys planned
for Levels 8–12. The text below records the earlier variant build.

The approved [Level 13 pilot](TOY_SHOP_LEVEL_13.md) now follows Candy Vault.
Its Next button advances to the jack-in-the-box; the twelve puzzles themselves
retain their approved content. The verification below records the twelve-level build.

The first six approved puzzles retain their geometry, screw colors, replay
layouts, tray sequences, and difficulty. Levels 7–12 reuse those toy models with
separate authored puzzles, turquoise retaining frames, and their own save IDs.
Access still follows real colliders: the dependency tables are used for puzzle
validation, never to lock a screw at runtime. Rack capacity and shared lives are
unchanged.

| Level | Name | Planning challenge | Required waiting spaces |
| --- | --- | --- | --- |
| 7 | Radio Remix | Follow the face/back/side braces into the circuit; defer the spare side | 3 |
| 8 | Pit Stop | Release the bonnet and rear braces before the motor; avoid stripping the rear early | 4 |
| 9 | Robot Refit | Coordinate back, shoulder, motor and arm releases before reaching the core | 4 |
| 10 | Freight Shift | Coordinate both tender and boiler branches before the cab and chassis | 4 |
| 11 | Airfield Overhaul | Remove the nose-to-spring brace and time the exposed tail around tray changes | 4 |
| 12 | Candy Vault | Work through the candy retaining frames and time the base release for the dispenser | 4 |

Every level has a solution using the two free trays. Reference solutions stay
below five waiting screws; reaching the fifth still ends the attempt. The first
six preserve their existing replay variations. New radio/car/robot/gumball
challenges use fixed authored color arrangements so a retry teaches the same
puzzle. Advanced train/plane levels retain seeded socket arrangements, saved with
the run. Their authored color relationships remain stable.

## Progress and compatibility

- The ordered registry now contains `toy-shop-001` through `toy-shop-012`.
- Completing Level 6 unlocks Radio Remix. Existing Level 6 winners get Level 7
  on update without replaying; Levels 8–12 still unlock individually through wins.
- Legacy board wins and unfinished runs migrate only into Levels 1–6, so the
  new uses of those scenes are not accidentally completed by old data.
- Each variant has its own run, completion, last-played identity, and reset/replay
  behavior. Loading Level 7 cannot restore Level 1's screws or vice versa.
- Level 6's Next button now advances to Level 7. Level 12 returns to the shop.
- The shop scrolls through all twelve cards and keeps locked levels unavailable.

## Phone playtest

1. Update over the approved progression APK. Confirm the first six wins and lives
   remain, Level 7 is available if Level 6 was won, and Level 8 is still locked.
2. Play each new level. Confirm turquoise guards clearly cover the blocked screws
   and come away with their attached assembly.
3. Check that an unimpeded screw remains removable even if it is a poor rack choice.
   Try optional side/rear/nose/tail/base screws early; confirm the fifth waiting
   screw causes Game Over and charges one life.
4. Complete each using two free trays, including Hint if needed. Record whether
   the hard choices felt understandable and whether any level felt unfair.
5. Leave a new level with a partly full rack, visit its original toy level, and
   resume. Confirm each retains its own screws, rack, trays and progress.
6. Restart and replay a new level; check the guards return and other saves remain.
7. Scroll to Candy Vault, finish it, and confirm Back to Toy Shop/Home/Replay work.

APK: `Logs/UnscrewWonders-ToyShop12-20261025.apk`.

## Verification

- 31 targeted progression, gameplay, migration, difficulty, Home/completion and
  lives checks passed. A further seeded-socket check completed sixteen advanced
  train/plane layouts, including seed 1 and `int.MaxValue`.
- Each new puzzle has an authored two-tray solution, verified rack demand, and a
  tested early optional-screw route that fills the rack and costs exactly one life.
- Physical guard coverage is checked throughout all six new playthroughs, together
  with hint picking, midpoint resume, independent original-level saves, and reset.
- Original model/layout/lives sources match the approved progression snapshot.
  The radio model construction also matches exactly. New puzzle changes are
  conditional on selecting Levels 7–12.
- Portrait previews of all six starts, full-rack planning checkpoints, locked and
  completed shop pages, and the final completion screen were inspected.
- Android development build succeeded with zero errors. Its package and signing
  certificate match the approved APK, so it can be installed as an update.

Results: `Logs/UnityTests/20261025-221710-74c6df2c/validation.xml`,
`seeded-sockets.xml`, `unlock-audit.xml`; visual run: `Logs/ToyShop12Preview.xml`.
Build diagnostics: `Logs/ToyShop12AndroidBuild.log`.
