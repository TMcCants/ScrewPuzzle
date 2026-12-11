# Corrected Toy Shop progression

Level 8, the [Toy Telephone](TOY_SHOP_LEVEL_8.md), has now been added after the
approved jack. The seven-toy correction below records the prior build; the jack
remains Level 7, and the active shop now has eight distinct toys.

The main collection contains seven distinct toys:

1. Radio
2. Race Car
3. Toy Robot
4. Toy Train
5. Toy Airplane
6. Gumball Machine
7. Jack-in-the-Box

Radio Remix, Pit Stop, Robot Refit, Freight Shift, Airfield Overhaul and Candy Vault
have been removed from the active registry and shop. Players never have to repeat
the original six toys to reach new content. Their old local save records are
retained but do not count toward progress or appear in Home's Continue action.

The jack retains stable save ID `toy-shop-013` while displaying Level 7. Stable
identity is separate from its position in the collection, so an existing jack
run or completion remains valid. An old remix's Level 7 completion cannot be
mistaken for a jack completion. Lives and the original six puzzles are unchanged.
Finishing Gumball unlocks the jack directly; existing Gumball winners can play it
immediately. Finishing the jack currently returns to the shop.

## Remaining approved lineup

The new toys previously planned as Levels 14–18 will instead follow the jack:

| Level | New toy |
| --- | --- |
| 8 | Toy Telephone |
| 9 | Wind-up Duck |
| 10 | Toy Ferris Wheel |
| 11 | Toy Rocket |
| 12 | Toy Shop Finale |

These are the roadmap, not selectable unfinished levels. Lundyn tests the jack
before the telephone is built.

## Phone check

- Update the installed app; keep existing progress and lives.
- Confirm the shop has seven cards, with Jack-in-the-Box labeled Level 7.
- Finish/revisit Gumball and select Next Level; it must open the jack directly.
- Confirm the jack is unlocked for existing Level 6 winners.
- If the old jack build was played, check its unfinished game or completion remains.
- Confirm old remix runs do not appear in Continue or complete the jack automatically.
- Check the jack's blockers, four-space rack solution, resume, retry and completion.

APK: `Logs/UnscrewWonders-JackLevel7-20261026.apk`.

## Verification

- 26 targeted checks passed, covering the seven-level registry, direct Gumball-to-Jack
  navigation, fresh unlocks, retained jack saves/completion, ignored repeat records,
  physical blocking, rack demand, resume/replay, original difficulty and lives.
- Two visual/shop checks passed; the shop and gameplay labels display Level 7.
- Android build succeeded with zero errors and the same package/signing certificate.
- Results: `Logs/UnityTests/20261026-103030-e381740e/results.xml` and
  `Logs/Jack7Preview.xml`. Build log: `Logs/JackLevel7AndroidBuild.log`.
