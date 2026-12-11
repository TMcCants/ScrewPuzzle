# Level 11: Wind-up Rocket

The rocket follows the Toy Ferris Wheel directly. Levels 1–10 retain their approved models and puzzle layouts. The approved realistic opening screen is unchanged.

The new toy has a coral nose cone, swept fins, cream front fuselage with a blue porthole, teal rear casing, gold trim, wind-up key and launch stand. Removing the fuselage reveals the cockpit instruments, fuel cells and clockwork engine. All blocking parts belong to the rocket; there are no additional cages or invisible lock-order rules.

There are 30 screws in ten removable assemblies: nose cone, cockpit, left fin, left fuel cell, right fin, right fuel cell, front shell, engine cover, engine core and underside service plate. The nose and fins each conceal one separate shell fastener. Removing any one of those parts frees its bolt independently. The shell covers the cockpit, fuel cells and engine cover; the engine cover conceals the core bolts. Part colliders match their rendered meshes, including the thin gear faces.

The two-free-tray solution requires four waiting rack spaces. The exposed service plate offers tempting yellow screws before the yellow tray opens; taking them too early can fill the five-hole rack and cost one life. No paid/bonus trays are required.

Displayed level: 11. Stable save ID: `toy-shop-017`. Board ID: `wind-up-rocket`. Challenge profile: 17. Previous repeat-board IDs remain retired. Existing Level 10 winners unlock the rocket on update without replaying the wheel. Runs and completion are saved independently, and the existing lives system is preserved.

## Phone checklist

1. Install as an update and confirm existing progress, lives and the approved opening remain.
2. Check that the shop shows Level 11 after the wheel. A completed wheel should unlock it automatically; an unfinished wheel should still gate it.
3. Rotate, tilt and zoom. Identify the nose, fins, porthole and winding key.
4. Remove one outer assembly and check only its shell bolt becomes available. Continue to uncover the cockpit, fuel cells and engine.
5. Complete using two free trays. Try the service plate early in another run; a full rack should cause Game Over and charge exactly one life.
6. Leave with four screws waiting and resume after reopening. Check removed parts, waiting screws, trays and the same attempt return.
7. Finish and replay; completion should remain recorded. Check Home and Toy Shop navigation.

APK: `Logs/UnscrewWonders-ToyRocketLevel11-20261026.apk`.

## Verification (2026-10-26)

- 36 checks passed across the rocket, approved wheel/duck/telephone/jack, minimum rack demand, saved-run restoration, level progression, navigation, shared lives and the unchanged opening.
- Two visual/shop checks passed. The rocket was completed using real Hint and tap picking; individual collider blockers were audited after every move. The four-space checkpoint restored the same attempt, removed parts, rack and tray state. Early service-plate moves caused one lost life, and Retry restored the board without clearing another level's save.
- Portrait start, exposed engine and shop previews were inspected: `docs/art/ToyRocket_Level11_Phone.png`, `ToyRocket_Level11_Engine.png`, and `ToyRocket_Level11_Shop.png`.
- The approved opening artwork/code and all ten prior board bootstrap files match their protected baseline hashes. Earlier challenge definitions are unchanged; the new profile is appended as 17.
- Android build succeeded with zero errors. Package ID and signing certificate match the previous APK, and built runtime sources match the workspace. Install as an update. Device validation remains pending.

Evidence: `Logs/ToyRocket11Validation.xml`, `Logs/ToyRocket11Preview.xml`, `Logs/ToyRocketLevel11AndroidBuild.log` and `Logs/ToyRocketLevel11Verification.json`.
