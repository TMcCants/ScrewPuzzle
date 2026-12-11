# Retro Diner — Level 16: Cash Register

The cash register follows the approved coffee machine. Stable save ID: `retro-diner-004`; board ID: `cash-register`; challenge profile: 22. Existing coffee winners unlock Level 16 without replay. Retro Diner now contains four levels; Toy Shop still contains twelve.

The register has a sloping numbered keyboard, receipt hood and printed receipt, total display, drawer handle, cash drawer, coin compartments and rear gold gears. Its ten removable assemblies carry 30 screws: nine red, nine blue, six yellow and six green. Green appears in pairs on the drawer latch, coin tray and rear gears, requiring planning across separate releases and two queued green trays.

The normal two free trays are sufficient. The minimum waiting-rack demand is two spaces, compared with one on the coffee machine. Bonus trays remain optional. Five waiting screws cause Game Over and cost exactly one life.

Only actual geometry blocks screws. The drawer latch covers the middle drawer-front bolt while the outer two remain free. The drawer conceals the coin tray, the keyboard covers the rear casing, and the rear casing covers the gears. No invisible dependency locks or retaining cage were added.

The approved opening, earlier boards and artwork, green shade, lives rules and diner music remain unchanged.

## Device checklist

1. Install as an update; confirm progress and lives remain, and coffee completion unlocks Level 16.
2. Check the register thumbnail, readable total display, keyboard and receipt. Rotate to inspect its rear and underside.
3. Confirm the outer drawer bolts are initially accessible while the latch covers the middle bolt. Removing visible obstructions should free the covered screws.
4. Plan around green pairs in the latch, coin tray and rear gears. Complete using the two free trays and check stored screws transfer when their color tray opens.
5. Leave with screws waiting in the rack, reopen and resume the same attempt.
6. Fill the five rack holes deliberately: exactly one life should be lost. Retry should restore the board.
7. Complete, replay and return to Retro Diner. Check the opening, approved boards and music still behave as before.

## Verification

68 gameplay and regression checks passed. Both visual checks passed: the register play-through capture and the collection artwork/launch check. Tests cover physical access throughout all 30 moves, two-free-tray completion, a two-space rack solution, save/resume, one-life overflow, retry, replay, color counts and progression.

All 237 protected existing files match their pre-change hashes. Front and rear renders were inspected, including depth-correct display text. Device testing remains pending.

APK: `Logs/UnscrewWonders-RetroDinerRegisterLevel16-20261027.apk`.
Evidence: `Logs/Register16Validation.xml`, `Register16Preview.xml`, `Register16Shop.xml`, `RetroDinerRegister16AndroidBuild.log`, and `RetroDinerRegister16Verification.json`.

APK build succeeded with zero errors and 13 SDK warnings. The approved package and signing certificate were verified; all 67 runtime/editor source files match the build copy. APK SHA-256: `387F5AEA16D8F7539167B9E76F18D398E6BA9F9BF4B188789C7BE1C0FA5ECE57`.

