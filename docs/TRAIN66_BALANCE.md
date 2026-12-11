# Train: 66-screw balance and staggered mounts

November 10, 2026. User approved applying the Car/Robot balance approach to Train, targeting 66 screws instead of 108. User confirmed testing passed and approved the Train redesign.

The train keeps its approved size, green/cream/brass finish and nine removable assemblies. Screw counts are 9 engine, 9 far side, 6 tender, 6 nose, 9 boiler service, 9 drive service, 6 cab, 6 wheels and 6 chassis. Authored positions are staggered and spread across sides, ends, roofs, hubs and underside. Every remaining head seats against its own rendered part; no mounting blocks or artificial locks were added.

## Planning instead of length

The cab roof physically obstructs one boiler-shell screw. Clearing the cab frees that screw; removing the shell then exposes the boiler service layer, drive and chassis. Wheels also obstruct some chassis screws.

The opening orders use green/purple, changing the early color pairing from Car and Robot. There are fifteen green and fifteen purple screws, and twelve each of red, blue and yellow. The full sequence has twenty-two complete trays. Engine, far side, boiler and drive each mix all five colors.

Only eight of each starting color are available outside the shell. The initial orders need nine of either before another color can become active. The cab and engine shell together have four waiting-color screws, so opening that path genuinely needs four overflow spaces. A verified reference route uses exactly those four spaces with only the two free trays and no bonuses.

## Saves and rewards

Legacy Train seeds are positive random integers. New recipes use negative tags -400 through -405, avoiding collisions with existing saved layouts. Unfinished old saves retain their 108-screw recipe and palette. New attempts use 66 screws, including zero-move saves and retries. Replay color permutations preserve the same physical puzzle and route; this is not a new discovery-reward system. First campaign clear remains 15 coins and normal replay remains 3.

Radio, the approved 54-screw Car and 60-screw Robot, the opening screen, test-coin settings and other board designs are preserved. No new APK is being built for this desktop pass.

## Desktop checklist

1. Start a fresh Train attempt in Unity and confirm the counter shows 66. An older unfinished save intentionally retains its original layout.
2. Rotate above, below and around both sides. Check heads sit flush, remain easy to tap and have readable spacing/colors.
3. Plan around the cab overhang, boiler shell and four waiting screws. Confirm covered screws remain dull and become usable when the obstructing part is removed.
4. Resume partway through, retry after overflow loss, and test bonuses with the available test coins.
5. Finish the level and check the coin reward and Next Level transition.

All 23 distinct automated checks passed across 28 executions; evidence is recorded in Logs/Train66Validation.json. Current renders: Logs/Train66-400Phone.png and Logs/Train66Rear.png.

## Verification

Full phone touch and tablet hint routes passed for the base and replay palettes, including render-mesh mounting/spacing audits, four-hole/deep resume, restart, completion and expected 15/3 coin awards. Zero-move saves, loss/retry, exact legacy positive-seed colors and 108-screw resume/completion, tray purchase/confirmation/restoration, orbit/hints, bonus recovery and test coins passed. Radio, Car and Robot routes passed. One service mount was moved off the curved motor to prevent its edge protruding through the shell; geometry/envelope, phone/tablet and tray controls were rerun successfully. A legacy-only RGB remap was removed, then the old palette was verified exactly. All 408 protected baseline files remain unchanged; tested runtime sources match the project. User testing passed.


