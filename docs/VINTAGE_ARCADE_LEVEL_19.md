# Vintage Arcade — Level 19: Pinball Machine

Vintage Arcade begins after the approved Soda Fountain. Its first board is Level 19, stable save ID `vintage-arcade-001`, board ID `pinball`, and challenge profile 25. Existing Level 18 winners unlock it on update without replaying a board. Toy Shop retains twelve levels and Retro Diner retains six; their identities and saved runs remain unchanged.

## New collection

Home now offers Toy Shop, Retro Diner and Vintage Arcade. The new category says to complete Level 18 until it is unlocked. Its own selector contains only the pinball machine, and Boards/Resume/final completion return to the arcade selector. Both the collection selector and playable scene are registered in Unity's normal build list.

The new arcade background is a warm, realistic-looking room with unbranded cabinets, wood, chrome and restrained colored light. It is independent of the approved opening artwork. Vintage Arcade has its own quiet original 32-second score, Pocket Circuit, with the existing global music preference, gradual fades and pause/focus behavior. Toy Shop's Little Clockwork and the diner's Countertop Swing compositions are unchanged.

## Pinball machine

The cobalt-and-gold cabinet has chrome legs, an ivory sloped playfield, raised mushroom bumpers, ivory flippers, a chrome ball and side plunger, a coin door, and a readable PINBALL / 19,000 backbox display. Its ten assemblies are the front lockbar, score hood, coin door, ball return, flipper drive, playfield, bumper bank, score rear cover, score circuit and underside service base.

There are 30 screws: nine red, nine blue, six yellow and six green. Every screw uses a contrasting ivory mount and dark seat; the familiar four screw colors are preserved. Green appears across the score hood, ball return, playfield, bumper bank and score circuit.

The normal two free trays are sufficient. The authored solution needs three waiting-rack spaces, continuing the challenge of the jukebox and fountain without a sudden increase. Bonus trays remain optional. The five-hole rack failure, one-life charge, five-life cap and 15-minute recovery rules are unchanged.

Only physical geometry blocks removal. The lockbar badge conceals the middle coin-door bolt; the outer pair are free. The coin door hides the return channel, which covers the flipper drive. Removing the playfield exposes the bumper solenoids. The score hood wraps behind the backbox cover, which conceals the score circuit. There are no invisible dependency locks or added retaining cages.

## Device checklist

1. Install over the current app or use Unity Build And Run. Confirm earlier progress, unfinished attempts, lives and audio settings remain.
2. From Home, check that Vintage Arcade appears as a third collection. A completed Soda Fountain should unlock Level 19 immediately; a player below Level 18 should see the locked card.
3. Tap PLAY. Check the cobalt/gold machine, readable score, sloped playfield, flippers, bumpers, ball, plunger and chrome legs. Rotate and zoom; screw colors should remain easy to identify.
4. Confirm the outer coin-door bolts are free while the center lockbar badge blocks the middle bolt. Uncover the bumper solenoids and rear circuit through their visible covering parts.
5. Complete with the two free trays, planning around green screws and the waiting rack. Confirm stored screws transfer as matching trays open.
6. Leave with three screws waiting, reopen and resume the same attempt. Try the same on a tablet/folded-out layout if available.
7. Deliberately fill all five rack holes: exactly one life should be lost. Retry should restore the board without changing another saved level.
8. Complete and replay. Confirm the final button returns to Vintage Arcade and its count becomes 1 of 1. Check music fades between all three collections, mutes independently of effects and pauses correctly.
9. Revisit an approved Toy Shop and diner board and check the approved opening still appears as before on a fresh launch.

APK: `Logs/UnscrewWonders-VintageArcadePinballLevel19-20261027.apk`.

## Verification

All 102 gameplay checks and three visual checks passed across the regression and clean focused runs. The clean focused run passed all 34 new-level, collection, difficulty, progression and build-list checks. APK build succeeded with zero errors and 12 SDK warnings; its package and certificate match the current app. All 70 runtime/editor sources match the build copy. Final verification is recorded in `Logs/VintageArcadePinball19Verification.json`. Evidence includes `Pinball19FinalValidation.xml`, `Pinball19FocusedFinal.xml`, `Pinball19Preview.xml`, `Pinball19Shop.xml`, `Pinball19CatalogFinal.xml`, `Pinball19HomeRouting.xml` and `VintageArcadePinball19AndroidBuild.log` under Logs.

A first geometry audit caught a flipper-drive bolt overlapping the bumper bank. Its mounting point was moved below that assembly, and both phone/tablet physical-access audits and complete two-free-tray solutions passed after the correction. The new Home pointer test initially tried a second click before the newly created category graphics were registered; it now waits for UI frames between taps, as real input does. Original diagnostic reports are retained; the verification record uses the latest result for each named check.

The previous 333-file protection baseline was audited. Eight shared catalog/collection integration files changed; no approved board implementation, scene or artwork changed. Home source outside its category methods is identical, including the studio splash and opening. Existing score-generation methods are identical. Device playtesting remains pending.

Previews: `docs/art/VintageArcade_Level19_Phone.png`, `VintageArcade_Level19_Bumpers.png`, `VintageArcade_Level19_Circuit.png`, `VintageArcade_Level19_Collection.png`, `VintageArcade_Categories.png` and `VintageArcade_Categories_Tablet.png`.
