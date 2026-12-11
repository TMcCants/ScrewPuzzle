# Car replay pilot

November 10 update: New Car attempts now use the reduced 54-screw layout and corrected mounts described in CAR_54_BALANCE.md. The October 30 implementation and verification below describe the original 84-screw replay pilot, retained for unfinished older saves. Discovery rewards and completion identities carry forward.

October 30, 2026. Device feedback pending. The approved campaign Car, its 84 physical screw positions, 13 assemblies, model and blockers stay unchanged. Other toys and the opening screen stay unchanged.

## Three authored replay variations

After completing the campaign Car, replay selects one of three new recipes. These change individual screw colors and tray orders, rather than swapping color names globally. The reference routes clear the hood, rear deck and near-side assembly first, respectively. Each recipe has all five colors and 28 complete tray orders. Every route uses only the two free trays and peaks at four occupied overflow holes.

Even allowing every possible global color relabel, each new palette differs from the campaign Car at 56–59 screw positions. Each pair of new variations differs at 54–60 positions under its best possible relabel.

The next unfinished variation is offered after a win. After all three are complete, replay cycles through them without an immediate repeat. An unfinished or failed variation remains selected through retry and reopening. Restart within an existing puzzle retains its recipe.

## Save and reward rules

- Campaign first clear: 15 coins, unchanged.
- First clear of each of the three new replay variations: 8 coins.
- Later clear of that same variation: 3 coins.
- Bonus use never changes the reward.
- Completion markers, award amount and unique attempt token save in the same economy record. Reprocessing an already awarded attempt pays zero.
- Variation selection is stored separately from completion. The paid attempt token determines when selection advances, including after interruption.
- New recipe seeds are 101–103. Existing unfinished seeds 0–5 retain their original color mapping and solution. Old replay saves earn the existing normal replay reward; their completion does not consume a new variation reward.
- New variations persist a zero-move attempt, so leaving before the first tap also preserves the recipe. Coin purchases, bonus recovery and lives retain their existing rules.

## Short device checklist

1. With Car completed, tap Replay. Confirm the replay number, three completion markers and +8 reward offer are readable.
2. Play each variation. Look for different screw mixtures, tray orders and planning while the Car itself stays familiar. Solve with the two free trays if possible.
3. Leave and return before the first move and partway through. The replay number, colors, trays and progress should remain the same. Retry after losing should retain the variation and restore the normal five-hole overflow tray.
4. Win a new variation: receive 8 coins once and see its marker become DONE. The next replay should offer another variation. After all three are done, replay clears earn 3 coins.
5. Close/reopen after a win. Coins and DONE markers must persist without a second award. Confirm the opening screen and an approved campaign board still look right.

The APK is a playtest build: Home → Settings → Refill Test Coins remains available. Live ads and real-money purchases are not part of this pilot.

## Verification

All 40 distinct automated checks passed after the test-harness corrections recorded in Logs/CarReplayValidation.json. Coverage includes full phone touch and tablet hint solutions for all three variants, zero-move and mid-run resume, repeat rewards, atomic payout/cache reload, loss/retry/reopen, old seed-4 save compatibility, campaign mount equality, selector navigation, completion buttons, bonus recovery, progression and test coins. The APK built with zero errors, includes the new classes, matches all 81 runtime source files, and retains the existing package and signing certificate. All 388 protected baseline files and build-cache resources/scenes match. Phone/tablet header and completion renders were inspected.

Download artifact: Logs/UnscrewWonders-CarReplayPilot.apk (65,572,915 bytes). SHA-256: 43b4a6dd5ab67e6c32def2da47d3c8fe399270844f4f249eea467658234e9430.

