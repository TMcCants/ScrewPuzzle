# Level 13 pilot: Jack-in-the-Box

**Historical build:** the jack is now Level 7, directly after the original six.
See [corrected progression](TOY_SHOP_LEVEL_7.md). This document records the older
pilot build; its numbering and prerequisites are superseded.

The twelve approved puzzles remain unchanged. This build adds the first new toy
from the approved Levels 13–18 lineup, so Lundyn can test it before work proceeds
to the telephone, wind-up duck, Ferris wheel, rocket and finale.

## Puzzle

Level 13 has 24 screws across eight removable assemblies: front brace, side brace,
front panel, side panels, spring cage, jack/spring mechanism, gearbox, and base.
The box is hollow. Removing its panels exposes an actual modeled metal coil,
the spring mounting and winding gears. The raised lid, painted stars, crank and
friendly jack make the toy recognizable before disassembly.

Turquoise retaining frames physically cover screws on the next assembly. No
dependency table locks a screw; collider geometry still controls removal. The
exposed base offers optional moves, but storing its yellow screws too early can
fill the rack before the outer braces release the panels.

The authored puzzle requires four waiting rack spaces and has a solution with
the two free trays. The five-hole failure rule, five shared lives, regeneration,
zoom, hints and saved-run behavior are unchanged. New model framing keeps the
jack's face below the help panel; finger-sized tap targets remain intact.

## Progression

- Stable ID: `toy-shop-013`; board ID: `jack-in-the-box`.
- Level 12 winners unlock Level 13 on update without replaying Candy Vault.
- Candy Vault's Next button now opens the jack. Its puzzle content is unchanged.
- Level 13 saves its screws, rack, trays and attempt separately from every other level.
- As the current last playable level, it offers Toy Shop, Home and Replay on completion.
- Levels 14–18 remain the approved roadmap, not selectable unfinished content.

## Lundyn's checklist

1. Update over the approved twelve-level build. Confirm old wins, unfinished runs
   and lives remain, and Level 13 is unlocked after winning Level 12.
2. Check that the toy and jack's face are readable at default zoom. Turn and tilt
   to inspect the side brace, gearbox and underside base.
3. Confirm blocked screws have a visible obstruction. Remove braces and panels;
   check that the spring cage and inner mechanism become reachable naturally.
4. Try the base first, then the front brace. The fifth waiting screw should end
   the attempt and consume one life. Retry should restore the toy and its guards.
5. Complete the puzzle with two free trays. Use Hint if needed, and note whether
   the rack choices feel understandable, fair, and suitably challenging.
6. Leave with four waiting screws, close/reopen the app, and resume. Confirm the
   same screws, rack and trays return. Other level saves should remain separate.
7. Finish, replay and return to the shop. Check completion stays saved and all
   model parts return on replay.

APK: `Logs/UnscrewWonders-JackLevel13-20261026.apk`.
Build log: `Logs/JackLevel13AndroidBuild.log`.
New model and shop artwork are rendered by Unity from the actual playable toy.

## Verification (2026-10-26)

- 35 targeted checks passed: new puzzle, required rack demand, physical coverage,
  hints, save/restore, replay, collection migration/unlocking, original difficulty,
  advanced train/plane seed samples, navigation, completion, and shared lives.
- The three jack tests passed again after the framing adjustment. Portrait renders
  of the start, spring reveal, rack checkpoint and completion were inspected.
- The shelf card uses the actual model render; a separate check verified the
  artwork loads and the card opens the jack scene.
- Levels 1–12 model builders and the shared blocking, puzzle, input and lives code
  match the approved twelve-level snapshot. Only registry/navigation entries and
  a new challenge case were added to those existing runtime sources.
- Android build succeeded with zero errors and the same package and signing
  certificate as the approved test APK. Install as an update to preserve local data.

Evidence: `Logs/UnityTests/20261026-084338-0ad2b0c6/validation.xml`,
`Logs/Jack13Preview.xml`, `Logs/Jack13ShopPreview.xml`, and
`Logs/JackLevel13Verification.json`.
