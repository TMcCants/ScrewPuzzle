# Level 12: Wind-up Carousel

The carousel follows the Wind-up Rocket directly. The approved opening screen and Levels 1–11 retain their existing artwork, models and puzzle layouts.

The new toy is a music-box carousel with a coral-and-cream striped canopy, gold crown, three colorful horses, brass poles, cream turntable, teal base and winding key. Its starting pose tilts toward the player so the first crown fasteners can be seen.

## Puzzle

There are 30 screws across ten removable assemblies: canopy crown, canopy roof, coral horse, mint horse, golden horse, turntable, music cover, clockwork drum, winding key and underside service plate.

The crown covers the roof fasteners. The canopy covers the horse mounting rails. Each horse and its hoof mount conceal one separate turntable bolt, so removing one horse frees that bolt independently. Removing the turntable exposes the music cover; lifting that cover exposes the clockwork drum's fasteners and gold gears. All access checks use the actual rendered part geometry, without extra cages or invisible ordering rules.

The two-free-tray solution requires four waiting rack spaces. There are 9 red, 12 blue and 9 yellow screws, with matching tray capacity for all of them. Red and yellow trays start open. Taking the underside blue screws too early can fill the five-hole rack and cost one life. The winding-key screws offer a second early choice that must be timed against the tray queue.

## Progress

- Displayed level: 12; stable save ID: `toy-shop-018`; board ID: `wind-up-carousel`; challenge profile: 18.
- Existing rocket winners unlock the carousel automatically on update without replaying Level 11.
- Rocket's Next Level button leads to the carousel. Its approved puzzle layout remains unchanged.
- Runs, completion and replay remain independent per level. Lives retain their existing five-life cap and 15-minute recovery interval.

## Phone checklist

1. Install as an update; confirm existing progress, lives and the approved opening remain.
2. Confirm the shop has twelve distinct toys. Level 12 should unlock after completing the rocket.
3. Check the initial crown screws, then rotate and tilt to inspect the canopy, horse mounts and winding key.
4. Remove the crown and canopy. Remove one horse and check its turntable bolt becomes available while the others remain physically covered.
5. Complete with two free trays and inspect the clockwork after removing the turntable and music cover.
6. Try the underside service screws early. A full rack should trigger one Game Over and charge exactly one life; Retry should restore the level.
7. Leave with four screws waiting, close/reopen and resume. Confirm the same parts, tray state and waiting screws return.
8. Finish and replay. Completion should remain recorded, and Home/Toy Shop navigation should work.

APK: `Logs/UnscrewWonders-CarouselLevel12-20261026.apk`.

## Verification (2026-10-26)

- 40 checks passed across the carousel, approved rocket/wheel/duck/telephone/jack, minimum rack demand, level progression, saved runs, navigation, shared lives and the approved opening.
- Two visual/shop checks passed. The carousel was completed with actual Hint picking, and individual physical blockers were audited throughout a separate play-through. The four-space rack checkpoint restored the same attempt, removed parts and tray state. An early service-plate detour triggered one-life failure; Retry preserved another level's save.
- The final starting view was tilted and framed to keep crown fasteners visible and the whole toy clear of instructions and rack controls. Final portrait, exposed clockwork and shop renders were inspected.
- All 13 protected opening/model files match the pre-change hashes. Earlier challenge definitions are unchanged; profile 18 is appended.
- Previews: `docs/art/Carousel_Level12_Phone.png`, `Carousel_Level12_Clockwork.png`, and `Carousel_Level12_Shop.png`.
- Automated evidence: `Logs/Carousel12Validation.xml` and `Logs/Carousel12Preview.xml`. Device confirmation remains pending.
- APK build succeeded with zero errors. Package and signing certificate match the previous build, and runtime/Editor build sources match the workspace. Build evidence: `Logs/CarouselLevel12AndroidBuild.log` and `Logs/CarouselLevel12Verification.json`. Install over the existing app to retain progress and lives.
