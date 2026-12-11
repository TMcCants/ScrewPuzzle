# Lunyx home and collections

## Current playtest — October 30, 2026

All nineteen refreshed boards are device approved. Level 20 Arcade Cabinet is implemented and all 42 automated checks passed; its device approval is next. It has 234 screws across twelve assemblies with all five colors mixed on every assembly. Existing Pinball winners unlock it directly. The opening screen and all nineteen approved board designs are preserved.

Playtest builds provide at least 10,000 coins automatically once when Home first opens, including regular Unity Build and Run. For more coins, open **Home → Settings → Refill Test Coins**. This raises the wallet to 10,000 without reducing a larger balance, preserves unfinished attempts and can be repeated. Relaunching alone does not repeatedly refill the wallet, so purchase deductions remain testable. Campaign first clears remain 15 coins and ordinary replays 3; the Car pilot adds 8 coins for each new replay variation's first clear, then 3 for its later clears; broom, magnet, drill and extra-tray prices are unchanged. The grant and Settings control use Assets/Resources/WorkshopPlaytest.json, independent of Development Build. Set testCoinsEnabled to false before a public non-development release.

Bonus check: spend coins on both extra trays (150 then 250), a broom (200), a magnet (250) and a drill (150). Use the drill before overflow fills, and check the nine-hole cap. Bonuses act immediately and remain scoped to the current attempt. Return Home to refill whenever needed. Live rewarded ads remain unavailable until a provider is configured.

The refined, user-supplied Lunyx logo opens the app on a black splash. It remains visible for 1.5 seconds including fades and cannot be skipped. It then transitions to the Unscrew Wonders opening screen, featuring the approved jack-in-the-box, Ferris wheel and duck. The opening uses a 1.2-second reveal and 0.3-second fade, stays up until its asynchronous artwork loads finish, and prepares the existing score before revealing Home. There is no fake progress percentage. The first loading frame is excluded, large frame delays are capped, and timing pauses when the app loses focus. It appears once per app session.

Startup flow: Lunyx → Unscrew Wonders opening → Home → Collections → Toy Shop → puzzle.

2026-10-26 realistic artwork revision: the opening now uses a dedicated transparent promotional image, `Assets/Resources/Art/Workshop/Opening-Toys-Realistic.png`, generated with the built-in image generation tool. It depicts a detailed enamel jack-in-the-box, miniature Ferris wheel, and glossy yellow wind-up duck with natural material highlights and shadows. The artwork is fitted proportionally above the shelf; existing board models, shop thumbnails, puzzle rules, saves and startup timing are unchanged.

All six startup/navigation/progress checks and the portrait/landscape render check passed. Updated previews: `docs/art/UnscrewWonders_RealisticOpening_Phone.png` and `docs/art/UnscrewWonders_RealisticOpening_Wide.png`. Updated APK: `Logs/UnscrewWonders-RealisticOpening-20261026.apk`. Device confirmation remains pending.

2026-10-26 opening-screen validation: 14 startup, navigation, saved-progress and level-flow checks passed, plus one render capture check. Portrait and landscape opening renders were inspected. APK: `Logs/UnscrewWonders-OpeningScreen-20261026.apk` (0 build errors). Package ID and signing certificate match the previous build. Device confirmation is pending.

Opening previews: `docs/art/UnscrewWonders_Opening_Phone.png` and `docs/art/UnscrewWonders_Opening_Wide.png`. Verification details: `Logs/OpeningScreenVerification.json`.

Phone check: fully close and relaunch; confirm Lunyx → Unscrew Wonders → Home automatically. Tap/press Back during startup and verify no Home controls activate early. Return from a puzzle and confirm startup does not replay. Check saved level progress and music preferences after installing the update.

Home provides Play, Continue, and Settings. Player Name is inside Settings; Save and Cancel return there. Continue opens the last unfinished puzzle; if that run has been completed or cleared, it falls back to another unfinished toy. Nicknames are optional, limited to 20 characters in the input, and saved on this device. This is not an online account or cloud save.

Settings expose the existing independent music and effects preferences plus How to Play. The Toy Shop footer returns to Collections. Existing puzzle Boards buttons still return to the Toy Shop. Android Back returns from subpages and does nothing during the splash.

The normal workshop build and shared scene list now start at Workshop_Home. Direct single-board test menu commands retain their requested starting board. All registered workshop scenes remain included.

No store, coin purchases, or real rewarded ads are added in this update. Existing bonus-tray preview behavior remains in place.

## Validation

Unity 6000.3.23f1: five automated tests passed (WorkshopHomeTests and ThreeDBoardNavigationTests). Covered splash timeout and input blocking, nickname saving, music toggle, guide navigation, Home–Collections–Toy Shop return flow, continuation preference/fallback, scene inclusion, and existing board switch/resume behavior.

## Phone check

1. In Unity choose Tools → ScrewPuzzle → Build and Run 3D Workshop on Phone.
2. Confirm the Lunyx splash, then Home. Fully close and relaunch the app to check the shorter logo, then game opening, then Home. Tap and press Back during it; neither should skip it. Returning Home within the same session should not replay it.
3. Open Settings → Player Name and save a nickname; close/reopen the app and confirm it is remembered. Check blank and Cancel behavior.
4. Toggle music and effects independently. Open How to Play and return Home.
5. Play → Toy Shop → any toy. Remove a screw, return through Boards → Back to Collections → Back to Home, then Continue. Confirm the unfinished puzzle resumes.
6. Check portrait/landscape and phone safe areas. Confirm all ten levels remain accessible according to saved progression.

Changes are local until separately committed and pushed.

Rendered previews: docs/art/Lunyx_Home_Phone.png, Lunyx_Collections_Phone.png, Lunyx_Settings_Phone.png, and Lunyx_Home_Wide.png. Isolated Unity preview capture passed; portrait and landscape home layouts were visually inspected.

Revision validation: all three WorkshopHomeTests passed with the fixed non-skippable splash and Player Name inside Settings. Unity preview capture also passed; updated Settings layout visually inspected. Phone confirmation remains required.

## Profile icons — 2026-10-28

Tap the avatar beside the Home greeting, or open Settings → Player Profile → Choose Icon. Radio and Race Car are available immediately. Icon choices save immediately on this device and appear on Home and Profile. Choosing an icon preserves an unfinished nickname draft; Save Name and Cancel retain their existing behavior.

Collection rewards use unique completed levels, including existing progress. Replays do not inflate milestone counts. Unlocking a level without finishing it and completing Challenge Lab do not count toward icon rewards. Locked cards remain visible and tapping them explains the collection milestone and current count. Unknown or unavailable saved icon IDs fall back to Radio safely.

| Icon | Requirement |
| --- | --- |
| Toy Explorer | Complete 1 Toy Shop level |
| Toy Collector | Complete 6 Toy Shop levels |
| Toy Master | Complete 12 Toy Shop levels |
| Diner Explorer | Complete 1 Retro Diner level |
| Diner Regular | Complete 3 Retro Diner levels |
| Diner Master | Complete 6 Retro Diner levels |
| Arcade Explorer | Complete 1 Vintage Arcade level |

Milestones use fixed counts rather than a changing collection size, so adding levels will not move existing targets. Vintage Arcade currently has its first-level reward; later milestones can be designed as that collection grows. All artwork is reused from the game's own toy thumbnails. No new account, economy, purchases or ads are introduced.

Validation: nine automated profile/Home tests passed, plus one visual-state capture check. Actual phone and tablet UI taps cover locked-card feedback, selection, nickname draft preservation, Home artwork and scene-reload persistence. Startup and existing Settings/Home navigation checks passed. Phone renders of fresh, earned and locked states were inspected. Existing gameplay scripts, board scenes and artwork are unchanged; only Home/profile UI is extended.

Device check: select an available icon; return Home and relaunch to confirm it persists. Tap a locked icon and read its requirement. Existing completed levels should grant their rewards without replaying them. On a new profile, exactly two icons are available. Do not reset existing progress just to test locks; the fresh-state preview shows that state.

APK: [Profile icon test build](../Logs/UnscrewWonders-ProfileIcons.apk)

![Fresh icon picker](art/ProfileIcons_Picker.png)

### Dedicated profile artwork and username wording

The profile picker now uses nine dedicated realistic collectible-toy illustrations in `Assets/Resources/Art/ProfileIcons/`, generated with the built-in image generator using the approved opening artwork as a style reference. The opening image, shelf thumbnails and playable boards are unchanged. Artwork, source locations and final prompts are recorded in [Profile icon art source](art/ProfileIcons_ART_SOURCE.json). PNG alpha channels were verified; runtime imports retain transparency and use a 512-pixel cap without mipmaps.

Visible profile copy now says username, including the placeholder, optional-name note and Save Username button. The original saved-name preference and stable icon IDs remain in use so existing names, selections and unlocks carry over.

Ten automated profile/Home/visual checks passed, including real phone/tablet UI taps and username wording. Updated preview: [premium picker](art/ProfileIcons_Premium_Picker.png). The current project plan is [the roadmap](ROADMAP.md), with collectible frames recorded as planned rather than implemented.

### Independent colored profile frames

Profile → Choose Frame opens a nine-color picker. Each card previews the currently selected icon inside that frame. Teal and Gold are free. Coral, Violet and Silver require 1, 6 and 12 unique Toy Shop completions; Mint, Cherry and Ivory require 1, 3 and 6 Retro Diner completions; Cobalt requires one Vintage Arcade completion. Existing progress counts automatically. Locked cards explain their requirement and cannot replace the selected frame.

The frame selection saves immediately under `ScrewPuzzle.Player.Frame.v1`, separately from `ScrewPuzzle.Player.Icon.v1`. Changing either cosmetic leaves the other selection intact. An invalid or unavailable saved frame falls back to Teal. Home and Profile show the selected combination. Unsaved username text survives trips through both pickers; changing a cosmetic does not save the username draft.

Frame borders use the existing native UI geometry with colored edges and a subtle highlight. Approved icon illustrations, gameplay layout, board models and opening artwork are unchanged. Fifteen automated profile/Home checks and one visual-state capture passed, including real phone/tablet taps, locked feedback, mixing, scene-reload persistence and username drafts.

APK: [Profile frames test build](../Logs/UnscrewWonders-ProfileFrames.apk). Device approval pending. On a new profile only Teal and Gold are available; players with prior completions may already own milestone colors.

Seasonal icons and frames are tracked in [the roadmap](ROADMAP.md). They are not implemented in this build; earned seasonal items are intended to stay usable after their event ends.

![Frame picker](art/ProfileFrames_Picker.png)

### Coins and booster use

The local wallet awards 15 coins for a first campaign-level clear and 3 for a replay. Existing completed campaign levels receive their first-clear credit once when the wallet is created. Win rewards use the saved attempt ID so reloading cannot pay the same win twice. Challenge Lab is a test board and does not award campaign coins. Home shows the saved balance; completion shows the reward.

A broom costs 200 coins and a magnet 250. Owned charges are used first. If none are owned, tapping an available tool opens a priced Buy and Use dialog; cancelling leaves the balance unchanged. Purchases and their saved booster actions commit together, and replaying an action never spends another charge. These are local earned-coin transactions. Real-money purchases and ads are not connected.

Gumball (6), Carousel (12), Cash Register (16), Soda Fountain (18), Pinball (19) and Challenge Lab each give one broom and one magnet the first time that level is opened in this version. Claims are saved per level and do not repeat on retries, replays or relaunches. Unused charges carry between boards.

When overflow fills, play pauses if a broom is owned or affordable. The player can use an owned broom, buy and sweep for 200 coins, or choose Game Over. A successful sweep preserves the life; declining (including Back) ends the attempt and deducts one life once. If no broom is owned and there are not enough coins to buy one, game over happens normally. Closing the app leaves the rescue pending for resume. Lives retain the five-life cap and 15-minute recovery.

A broom may also clear nonempty overflow before it fills. Swept screws are permanently credited, including against later matching orders, so the board remains completable. The magnet randomly selects an open, unfinished tray; the player never selects its color. It uses matching overflow screws first, then pulls matching screws from the toy even if physically blocked. Ordinary taps continue to obey physical blocking. Completing the chosen tray advances its order; normal overflow transfers may then chain. The saved action stores the chosen tray, so resuming never rerolls it.

The modern Challenge Lab layout gains bottom-center tools beside the existing lower-left zoom. Earlier boards fit tools between their existing Boards and Restart controls; toy models and camera framing are unchanged. Milestone icons and frames still require play and are not sold.

Phone checks: test an owned sweep at full overflow without losing a life; decline another rescue and lose exactly one life; use up the broom and test priced purchase and cancellation; observe the magnet choose trays randomly and remove blocked matching screws; resume after each booster and verify the same result with no additional charge; finish the board; replay a normal level and check the 3-coin reward. Existing progression and free two-tray solutions should still work without using boosters.

Booster validation: 22 initial targeted checks passed. The broader run passed 125 cases; 13 older tests expected immediate loss and were updated to explicitly decline the new rescue choice. All 13 then passed, along with four Gumball checks (17/17 in `BoostersLossRegression.xml`). Combined coverage is 142 distinct regression cases. Final joint-save and UI checks passed 8/8, including the rendered playthrough; those seven functional cases overlap the regression suite. Native tool controls, rescue/purchase dialogs, legacy Radio controls and +100-coin completion were visually inspected. Device testing remains pending.

APK: [Broom and magnet test build](../Logs/UnscrewWonders-BroomMagnet.apk)

![Bottom tool controls](art/Boosters_Phone.png)

![Overflow rescue](art/Boosters_Rescue.png)

Economy balance revision: new first clears now award 15 coins and replays 3. Initial credit for existing completed levels uses 15 per level when creating a new wallet. Previously saved balances are preserved; broom/magnet prices and one-time gifts are unchanged.

Reduced-reward validation: all eight focused economy, purchase/rescue, resume and visual checks passed. The completion screen was inspected showing +15 COINS. APK: Logs/UnscrewWonders-CoinBalance15.apk. Device economy balancing remains pending.

## Drill booster — October 28, 2026

The drill adds one overflow hole per charge, from five starting holes up to nine per attempt. It costs 150 coins when no charge is owned. Use it before overflow fills; it cannot rescue a full rack. The broom remains the full-rack rescue. At nine holes, MAX disables further use without spending coins or inventory.

Added holes survive Home/resume without another charge. Retry after losing, replay and opening a new board start at five. Spent charges are not refunded. A broom clears overflow without removing drilled holes; cleared screws still count toward completing the board.

Each existing difficult-board gift now includes one drill. Previously claimed broom/magnet gifts receive only the new drill, once per board, preserving old stock and coins. No opening artwork, approved toy models or screw placement changed.

Phone checklist: use the gifted drill before overflow fills; buy another for 150 coins; cancel a purchase without spending; reach nine and check MAX; resume and confirm the same capacity; fill overflow and confirm only broom rescue; decline rescue, retry, and confirm five holes. Check the row remains readable at nine holes.

APK: [Drill test build](../Logs/UnscrewWonders-Drill.apk)

![Nine-hole overflow and drill control](art/Drill_NineHoles.png)

![Drill purchase](art/Drill_Purchase.png)

Drill validation: 148/148 regression cases passed, including all six new drill cases, plus the phone render check (1/1). Nine-hole and purchase views were visually inspected in Challenge Lab and the expanded row in Radio. APK built successfully with zero build errors; existing package/signing identity verified. Runtime source hashes match the build project. Approved art and scenes are unchanged. Device approval remains pending.

## Feel polish — October 28, 2026

Rotation retains direct drag control and camera-relative pitch. Release adds a short exponential ease-out, capped at 110 degrees/second and less than seven degrees of additional travel. A new touch, cancellation, view reset, restart, tool use, focus loss or a noninteractive puzzle stops the coast. Holding still before release does not start a new flick. Multi-touch continues to cancel selection.

Screw removal still lifts and turns along its own shaft, then takes a small camera-facing arc into its destination. The receiving socket or tray gives a brief pulse. Selection, physical blocking, screw positions and puzzle results are unchanged.

Successful broom, magnet and drill actions each play a distinct short synthesized sound and pulse their tool glyph and affected rack/tray. Failed or cancelled actions trigger no success feedback. All pulses restore their original scale after 0.34 seconds and immediately on restart, disable or focus loss. SFX mute applies to all new sounds. Saved action replay changes state without replaying booster feedback or spending again.

Opening artwork, board assets, tray positions, camera framing, prices, lives and gift rules are preserved.

Phone checklist: try a slow drag, a short flick and holding still before releasing; tap immediately after a flick; drag across a screw without removing it; inspect screws on the sides and top; reset during removal; try each tool with SFX on and off; cancel a purchase; verify no drifting or enlarged controls remain after restart or returning from another app.

APK: [Feel polish test build](../Logs/UnscrewWonders-FeelPolish.apk)

Verification: 29 distinct functional checks passed across gestures, screw flight, physical visibility, Challenge Lab phone/tablet layouts, zoom, booster spending/rescue, drill capacity and saved attempts. The initial run passed 27/29; two new callback tests were corrected to create their captured state after Unity's play-mode domain reload, then all three new feedback cases passed. Final gesture rerun also passed the existing three interaction tests and rotation easing check. Phone render check passed (1/1), and screw flight/tool pulses were visually inspected. The final APK compiled with zero errors, matches runtime source hashes, and retains the existing signing certificate. Opening art and approved board assets are unchanged. Device testing remains pending.

![Screw flight](art/FeelPolish_ScrewFlight.png)

![Drill feedback](art/FeelPolish_Drill.png)

## Radio and Car refresh — October 28, 2026

User approved applying the toy-focused layout to Radio and Car first and substantially increasing all-around screws. The opening screen is preserved. Other campaign boards retain their existing models and HUD.

Radio: 30 screws (previously 18), eight removable assemblies (previously six). Six screws each on the front and rear; three on each side, inner speaker, circuit, top service cover and underside cover. Straightforward groups provide a two-free-tray route with zero peak overflow, preserving a welcoming introduction. Three colors remain: 12 red, nine blue and nine yellow before replay color permutation.

Car: 42 screws (previously 15), seven assemblies (previously five). Six per near side, far side, rear, nose, motor, cabin service plate and underbody. Visible retainers and a real roof/cabin cover control access. The verified two-free-tray route uses three overflow spaces. The first red/blue trays are followed by another red before yellow, so the player must plan the side-panel release. Colors total 15 red, 15 blue and 12 yellow before replay permutation. Normal taps obey colliders; no table-based locks or mandatory boosters.

Both boards use larger framing, rounded compact top trays, a bottom tool row, lower-left vertical zoom and a settings menu for sound/music/restart/help. Back returns to Home; the campaign completion button still advances to the next unlocked level. Radio first-play coaching appears in the compact turn-tip area. Head visuals are slightly smaller (.50 instead of .56 multiplier); the original .42-wide tap proxies and screen-space assistance remain.

Old unfinished Radio/Car actions cannot map to the expanded layouts and restart cleanly through signature validation, without charging a life. Completed levels, coins, profile rewards and other boards' saves remain intact. New attempts retain save/resume, replay color variants, broom, magnet and drill behavior.

Device checklist: complete Radio without extra trays or tools; rotate to find top/underside screws; resume mid-board; check tutorial and settings; finish Radio and use Next Level; plan Car without filling overflow; check covered screws become accessible when their covering assembly releases; try the broom/magnet/drill; confirm heads remain easy to tap; replay and check progress and coins persist.

APK: [Radio and Car test build](../Logs/UnscrewWonders-RadioCarRefresh.apk)

![Radio compact layout](art/RadioRefreshFront.png)

![Car compact layout](art/CarRefreshFront.png)

Validation: all 56 distinct regression checks passed. The broader run passed 55/56; the remaining old resume fixture selected Car's formerly red Near 0 screw (now yellow). It was updated to select the red Near 2 screw, and all seven focused resume/phone/tablet solution checks passed, leaving no unresolved failures. Coverage includes physical blocking, full touch-driven solutions, tutorial, hints, completion/Next Level/replay, Home navigation, persistence, zoom, the unchanged Challenge Lab, lives-related loss behavior and all three boosters. Phone render check passed (1/1), with front/rear/top/underside frames inspected. APK built with zero errors; source hashes and existing package/signing identity verified. Art/scene file hashes are unchanged. Lundyn's difficulty and timing review remains pending.

## Robot and Train refresh — October 28, 2026

Radio/Car refresh approved by the user after all device scenarios passed. Next requested batch: Robot and Train, keeping the opening screen unchanged.

Robot now has 42 screws (previously 18) across eight removable assemblies: six each on chest, back, left, right, inner motor and core, plus three on a head service cover and three on an underside sole cover. The head module belongs to its service assembly. Original purple finish and friendly face remain. Its verified free-tray route reaches three overflow spaces. Colors total 15 red, 12 blue and 15 yellow before replay color permutation.

Train now has 54 screws (previously 27), six on each of nine assemblies: engine, far boiler shell, tender, nose, boiler service layer, drive, cab, wheels and chassis. Existing seed-controlled palette and socket choices persist. Each color has 18 screws; trays supply six orders of each. The verified route reaches four overflow spaces. Retainers cover the new heads as well as the old ones. Thin drive gears use mesh colliders matching their visible surfaces, avoiding the cylinder primitive's oversized capsule collision shape.

Both use larger framing and the compact top trays, bottom tools, vertical zoom and play settings already approved on Radio/Car. Visible heads are slightly smaller (.48 multiplier) while original .42-wide tap proxies and screen-space assistance remain. Progress captions have a subtle contrast backing. Physical geometry decides blocking; no invisible locks, mandatory extra trays or boosters were added.

Old unfinished Robot/Train attempts restart through layout-signature validation without charging a life. Completed levels, coins, rewards and other saves are preserved. New runs retain resume, replay, next-level navigation, five-life recovery and all three tools. Opening artwork and the other 15 board designs are preserved.

Device checklist: complete Robot and Train with free trays; inspect every side, top and underside; plan overflow before releasing panels; resume partway through a layer; restart during screw/assembly motion; check the head module and cab reveal correctly; use the tools; verify screw touch accuracy; finish and advance to the next level; replay and confirm progress/coins remain.

APK: [Robot and Train test build](../Logs/UnscrewWonders-RobotTrainRefresh.apk)

Additional device feedback requested: note completion times without hints/tools, accidental taps, and any slowdown during rotation or screw flight. Robot's new touch proxies explicitly match the original full-size proxies despite its model scale. Final renders were inspected with readable captions.

![Robot compact layout](art/RobotRefreshFront.png)

![Train compact layout](art/TrainRefreshFront.png)

Final verification: 62 distinct functional checks passed, plus the final phone render check (1/1). The main group passed 42/42 and the legacy group initially 16/20. Three legacy tests were updated for six-screw panels, compact tutorial access and Home/Next Level navigation; the fourth exposed the new Robot proxy compensation issue, which was fixed. All eight final touch/restart/tutorial checks and all three hint/completion checks passed, leaving no unresolved failures. Coverage includes phone/tablet touch solutions, three/four-space rack routes, save/resume, restart during release, seeded Train persistence, full Train dismantling, hints, tutorial, next-level progression, zoom, approved Radio/Car, Challenge Lab and all tools. Final APK built with zero errors, runtime source hashes match, and package/signing identity is preserved. Art and scene files remain unchanged. Device approval pending.

## Airplane and Gumball refresh — October 28, 2026

Robot and Train approved after all device scenarios passed. Airplane and Gumball now use the same compact controls and larger toy-focused framing, preserving the opening screen and the four approved refreshes.

Both boards have 54 screws (previously 27), six per assembly across nine removable assemblies. Each has 18 screws of each of three colors before palette/replay permutation, with 18 three-screw tray orders. Verified phone/tablet routes use the two free trays, peak at four overflow spaces, and need no tools.

Airplane: added wing-top, nose, cockpit-rear, landing-service and rear-chassis fasteners plus spring/gearbox service rails. Seed-controlled palette and existing socket choices are retained. The hint route prioritizes needed service layers over optional tail storage. Propeller gears use mesh colliders matching their visible thin surfaces. The minimum view half-width is 2.8, with room to turn/tilt the wings and propeller.

Gumball: added door/crank fasteners, front/rear globe-collar and lid clips, candy fasteners on additional directions, rear-body, dispenser and rear-foot service screws. The clear-globe shader and pastel candy colors remain. New globe clips follow the rim and top frame. New scaled-model tap proxies match original full-size proxies. The initial door/crank sequence is safe from the default view with correct color planning; prematurely removing the optional yellow base screws can fill overflow.

Visible head scale remains .48 with .42-wide tap proxies and screen-space assistance. Top trays, bottom tools, vertical zoom, settings and Home navigation follow the approved compact layout. Normal taps obey actual geometry, including screw-on-screw interference. No invisible locks or required booster use were added.

Old unfinished Airplane/Gumball attempts restart through layout-signature validation without charging a life; completed progress, coins, icons/frames and other saved attempts remain. New runs retain resume, replay, next-level progression, lives and all tools.

Device checklist: complete both using free trays; inspect all sides, tops and undersides; resume before and after a layer releases; restart during movement; check the globe and service-layer reveals; try the tools; verify touch accuracy and responsiveness; record completion times without hints/tools; replay and check saved progress and coins.

APK: [Airplane and Gumball test build](../Logs/UnscrewWonders-AirplaneGumballRefresh.apk)

Final validation: 65 distinct functional checks passed, plus the final phone render check (1/1). The main run passed 45/46; its old 27-screw completion loop was updated, and completion now advances correctly to Jack-in-the-Box at Level 7. The physical-board run passed 18/19; the five-board hint case exceeded its existing 180-second timeout with the larger screw counts, so test-only animation time was accelerated and the full hint case passed. No gameplay timing was changed. Coverage includes phone/tablet touch solutions, full dismantling, seeded Airplane persistence, Gumball replay, restart during release, physical geometry blocking, early-base overflow/life loss, hints, progression, zoom, the four approved refreshes, Challenge Lab and all tools. No unresolved failures remain. Final APK built with zero errors, matches runtime source hashes and retains its package/signing identity. Art/scene file hashes are unchanged. Device review remains pending.

![Airplane compact layout](art/PlaneRefreshFront.png)

![Gumball compact layout](art/GumballRefreshFront.png)

## October 29 — surface-led puzzle depth: Car benchmark

User approved a surface-driven increase in screw count across toys except Radio, with planning and creative problem solving taking priority over a fixed multiplier. Car is the agreed first benchmark; wait for its device feedback before rolling the recipe across other toys.

- Car expands from 42 to **84 screws / 13 assemblies**. Its silhouette, compact HUD, framing, opening screen and Radio recipe stay unchanged.
- Added four independently removable wheels with three widely spaced heads each; a six-fastener bonnet service assembly and six-fastener rear deck; extra cabin, motor and underside fasteners. Existing head appearance and .42-wide tap proxies remain.
- Colors: 27 red, 27 blue and 30 yellow before replay palette permutation. Twenty-eight three-screw tray orders account for all 84 heads. The first orders require side-panel work before the waiting wheel color can flow through.
- Visible cabin clips leave with the near-side panel; a lower motor guard leaves with the far-side panel; hood/deck clips leave with their respective bumper. Blocking continues to use only real geometry along the head's removal direction. No metadata locks, timers or mandatory boosters were added.
- Safe route verified on phone with two free trays, no tools and a four-slot overflow peak. Taking five exposed waiting-color wheel screws too early is deliberately unsafe. Players can explore the wheels and underside for alternatives as new orders appear.
- Wheel capsule colliders were replaced with matching cylinder mesh colliders: the old rounded collision volume extended beyond the visible wheel and could falsely obstruct a head.
- Save compatibility: an unfinished old Car attempt restarts because its layout signature changed. Completion, coins, tools and other level attempts are preserved; invalidation does not spend a life.

Device review: finish without tools first, note completion time and whether planning feels satisfying rather than repetitive, try deliberate early wheel removal, and check taps/rotation around all four wheels, cabin and underside. Radio remains the welcoming control case. Further toys should use available surface area and distinct dependencies; do not force every toy to the same count.

Validation complete: **33 distinct functional checks plus the visual check passed**. Results: `Logs/CarPlanningRegression.xml` (13 initial passes), `Logs/CarPlanningVerified.xml` (Car disassembly/restart pass after updating the old hood assertion), `Logs/CarPlanningOverflowFinal.xml` (spacing and rescue pass after making its captured test locals safe across domain reload), and `Logs/CarPlanningShared.xml` (18 shared functional checks plus final render). No unresolved failed cases. Radio phone/tablet, Car phone/tablet and its four-space overflow route all passed. Spacing compares heads on the same assembly; intentionally covered inner layers may align behind outer parts.

Android build: [UnscrewWonders-CarPlanning.apk](../Logs/UnscrewWonders-CarPlanning.apk). Build log `Logs/CarPlanningAndroid.log`: succeeded, zero errors, 12 existing SDK warnings. Package/version/signing identity retained, ARM64 development build. Runtime source matches build source, ignoring terminal whitespace. Art/scene hashes match the previous approved baseline. No device installation performed.

![Car benchmark](art/CarPlanningFront.png)

## October 29 — five mixed screw colors on Car

Device feedback approved the larger Car but found too many red screws outside and wanted two more colors. Car now uses the existing green and purple screw/tray palette alongside red, blue and yellow. Its 84 screws, 13 assemblies, camera/layout, physical blockers and toy artwork remain unchanged; Radio, other boards and the opening screen keep their approved recipes.

- Base palette counts: 15 red, 18 blue, 18 yellow, 18 green, 15 purple. Every color still finishes whole three-screw trays. Legacy replay hue permutations may exchange the red/blue/yellow totals; green and purple remain stable.
- All five colors appear across the near body and wheels. Both side panels use at least four colors; bumpers and service decks use at least three, and every wheel uses two. This removes the previous solid-color wheel and bumper banks.
- Twenty-eight queued orders are balanced against a known complete route. Its early stage keeps the four-space overflow decision before the side panel opens. Taking five exposed waiting-color wheel screws before their orders arrive still fills overflow and offers the existing broom rescue.
- Shared replay mapping accepts green/purple without indexing the old three-color array. Original saved variant IDs keep their meanings. Replay materials include the added colors; resume preserves the chosen palette and saved actions.
- A pending attempt from the earlier three-color Car restarts because its layout signature changed; completed levels, coins and tool inventory are preserved.

Device focus: compare color visibility against the red paint, try completion without boosters, note whether the mixed orders require more planning, and test leaving/resuming a replay.

Final verification: **35 functional checks and the visual check passed**, zero failures (`Logs/CarFiveFinalRegression.xml`: 17/17; `Logs/CarFiveSharedVisual.xml`: 19/19, including the render). Car phone/tablet both completed with the two free trays and peak overflow four. Replay/resume with all five colors, the legacy palette permutations, full disassembly/restart, early-wheel rescue, navigation, saved progress, shared tools/input and Radio phone/tablet passed. An earlier experimental palette allowed zero-overflow hints; the final recipe restores the intended early four-space planning checkpoint.

[Download five-color Car APK](../Logs/UnscrewWonders-CarFiveColors.apk). `Logs/CarFiveAndroid.log`: succeeded, zero errors, 12 existing SDK warnings. Signing identity and package unchanged; runtime source hashes match the build exactly. Approved art/scene hashes are unchanged. No device installation performed.

![Five-color Car](art/CarFiveColorsFront.png)

## October 29 — Car press-and-hold peek and metal latch tabs

User approved replacing the distracting cream retaining shapes with subtle trim and a temporary peek at just the next layer. This first implementation is enabled only on Car; its 84 screws, five-color recipe, 13 assemblies, four-slot solution and compact layout remain intact.

- Hold a panel or metal tab still for **0.4 seconds** to peek. Dragging continues to rotate the toy normally. Release closes the peek, consumes that gesture and never collects or queues a screw.
- Only the chosen covering assembly becomes translucent. Its own fasteners hide temporarily to avoid mixing two rows of heads. Ray occlusion checks ignore that assembly and its fasteners, then stop at the next solid surface or head; second-layer and rear-facing heads remain hidden. Other covering parts stay opaque.
- Immediate underlying heads display their normal colors while held. All colliders and physical access rules remain active, so covered screws cannot be removed. Peeking records no move, save action, coin charge or tool use.
- Release, drag, settings, hints, reset/restart, focus loss and scene exit restore original materials, renderer visibility and shadows. The turn-tip area temporarily says “PEEK • SCREWS STAY BLOCKED”; no extra button or permanent layout space is used.
- Cream guard caps/links become narrow gunmetal tabs and braces. Their visible mesh and colliders scale together. Cream body trim, wheel rims and actual service-panel artwork stay unchanged.
- The save signature, screw colors/order and tray sequence are unchanged from the five-color Car, so existing current-version attempts and completed progress remain compatible. Peek state is temporary and never saved.

Verification: **37 functional checks plus the visual check passed**, zero failures. `Logs/CarPeekRegression.xml`: 19/19; `Logs/CarPeekSharedVisual.xml`: 19/19 including final renders. Added two real-pointer tests cover one-layer-only visibility, unchanged colliders/accessibility/save data, hidden outer fasteners, release/short tap/drag, settings, restart, active focus loss and Home cleanup. Phone/tablet Car solutions, replay/resume, overflow rescue and Radio still pass. Side and hood screenshots after release are byte-identical to their respective pre-peek screenshots.

[Download Car peek APK](../Logs/UnscrewWonders-CarPeek.apk). Build log `Logs/CarPeekAndroid.log`: succeeded, zero errors, 12 existing SDK warnings. Package/signing identity retained; all runtime source hashes match the build. Approved resource-art and scene hashes are unchanged. No device installation performed.

Device review: hold a side panel and a hood tab, confirm only the immediate screws are revealed and blocked, release and drag to restore/rotate, then finish the Car normally. Check whether the slimmer tabs keep the toy visually clear.

![Car with metal tabs](art/CarPeekFront.png)
![Side panel held to peek](art/CarPeekSideHeld.png)

## October 29 — correction: local parts, natural blocking and visible screws

Device feedback rejected the added black tabs and assembly-wide peek. This revision replaces that approach on Car; the preceding peek notes describe the superseded build.

- Removed all added retaining frames, latches, cabin clips and service guards. Exposed exterior screws are usable. The actual side panel covers 12 motor-panel screws, the actual hood covers two engine service screws, the trunk covers two rear service screws, and the cabin/roof cover their existing roof-service fasteners. No metadata-only locks are used.
- Peeking selects the physical mesh or explicitly grouped painted part under the pointer, rather than every mesh in its screw assembly. A door clears with its stripes/number; the hood clears with its paint stripes. Holding the far-side door leaves its neighboring cabin and roof opaque even though they share an assembly.
- No screw renderer is hidden, faded or disabled by peeking. Already-visible screws remain visible and bright when physically accessible. Only the touched part becomes translucent; the next opaque part naturally blocks deeper heads. Release restores the exact original materials and shadows. The tip reads “PEEK • RELEASE TO CLOSE”.
- Physically unavailable heads retain a dull, recognizable version of their color, including while peeking. Tapping a visible blocked head gives a quiet mechanical cue that respects SFX mute. Car no longer adds floating lock badges. Covered heads remain physically blocked until the actual covering part is removed.
- Retained 84 screws, 13 assemblies and five-color totals (15 red, 18 blue, 18 yellow, 18 green, 15 purple before replay permutation). Rebalanced the 28 tray orders for the natural removal dependencies; phone/tablet free-tray routes now peak at three overflow spaces rather than the old added-retainer route's four. No boosters or extra trays are mandatory.
- Service heads were seated below the actual hood/trunk, outside the spoiler footprint. Trunk exterior heads are distributed on the accessible top and side. Available heads are never locked merely to enforce an order.
- These physical dependencies and tray orders change the Car save signature. Older unfinished Car attempts restart without costing a life; completed progress, coins, tool stock and other saved boards stay intact. Other boards and opening artwork remain unchanged.

Device focus: hold the door, hood and trunk surfaces, confirm surrounding parts and all existing visible screws stay on screen, inspect the dull next-layer heads, release, then solve normally. Try an unavailable head with SFX on/off.

Final verification: **38 distinct functional checks and the visual check passed**, zero unresolved cases. Results: `Logs/CarPartsRegression.xml` (19 initial passes), `Logs/CarPartsOverflowFinal.xml` (corrected natural-panel overflow fixture passed), `Logs/CarPartsReplayFinal.xml` (replay/resume passed with a known non-identity palette), and `Logs/CarPartsSharedVisual.xml` (18 shared functional checks plus render). The obsolete fixture still expected the removed tabs to block exterior hood/trunk heads; it now asserts exposed heads are usable and real internal service heads remain covered. Replay setup explicitly resets its previous-palette key so its non-identity expectation is repeatable.

Local-part tests verify hood, trunk, far-side door, same-assembly neighboring meshes, intact visible screw renderers, first-layer-only occlusion, dull-to-bright change when the actual hood is removed, muted/unmuted blocked feedback, and release/drag/settings/restart/focus/Home restoration. Car and Radio phone/tablet, full Car disassembly/restart, replay/save, natural blocker dependencies, overflow rescue and tools/input checks pass. Side and hood pre/post-release renders are byte-identical.

[Download corrected Car APK](../Logs/UnscrewWonders-CarPartsPeek.apk). `Logs/CarPartsAndroid.log`: succeeded, zero errors, 12 existing SDK warnings. Signing and package identity retained; runtime source hashes match the build exactly. Approved resource art and scenes are unchanged. No device installation performed.

![Car without added retainers](art/CarPartsFront.png)
![Only the side panel clears; visible screws stay](art/CarPartsSideHeld.png)
![Only the hood clears; covered heads remain dull](art/CarPartsHoodHeld.png)

## October 29 — peeking removed at user request

Peeking is no longer an active game feature. Removed its runtime controller, part markers/grouping, pointer hooks, transparent-material behavior and hold-to-peek instructions. The default tip is again “DRAG TO TURN • EXPLORE EVERY SIDE”. Historical peek notes above describe earlier builds; the optional feature is parked on the roadmap.

The Car keeps the approved 84 screws, five colors, 13 assemblies, natural hood/trunk/door blocking, dull unavailable heads and soft blocked tap sound. Car feedback now has its own explicit interaction setting rather than depending on the removed peek component; mute behavior and the absence of floating lock badges are preserved. Colors, fastener positions, actual blocking parts, tray sequence and save signature are unchanged, so the current natural-parts Car attempt remains compatible. Radio, the other boards and opening screen are unchanged.

Added a regression scenario holding both hood and door surfaces past the former hold threshold: materials and screw visibility remain unchanged, no screw is collected, rotation still works, and actual hood removal still changes its internal heads from blocked/dull to available/bright. Blocked audio respects mute.

Final verification: **17 distinct functional checks and the visual check passed**, zero failures. `Logs/CarNoPeekRegression.xml`: 12/12; `Logs/CarNoPeekSharedVisual.xml`: 7/7 (one shared case overlaps). Car/Radio phone/tablet, Car full disassembly/restart, five-color replay/resume, natural panels/overflow rescue, generic saved progress, no-fade holding, dull/muted feedback and rotation/tap/zoom checks passed. Normal, held and released Car renders are byte-identical. Runtime sources contain no peek references.

[Download Car without peeking](../Logs/UnscrewWonders-CarNoPeek.apk). `Logs/CarNoPeekAndroid.log`: succeeded, zero errors, 12 existing SDK warnings. Signing identity retained; runtime source hashes match the build. Existing board data, progress and opening assets are preserved. No device installation performed.

![Car without peeking](art/CarNoPeekFront.png)

## October 29 — Race Car format approved after device testing

User confirmed all Race Car scenarios passed and approved this version as the format for later boards. Preserve its 84 screws / 13 assemblies, five mixed colors, compact toy-focused presentation, all-sides exploration, natural part blocking, dull unavailable heads and soft mute-aware blocked tap. No added retaining shapes, arbitrary locks or peeking.

Progression direction is approved: build gradually beyond Car using meaningful natural layers, varied color distribution and competing rack choices. Readable surface area drives screw counts rather than a uniform multiplier. Keep a verified two-free-tray route without mandatory boosters; assess device difficulty and enjoyment before broad rollout. Radio stays the welcoming first level. Robot, then Train in level order, are the recommended next updates. This turn records approval and direction only; gameplay and board content are unchanged.

## October 29 — bonus reward scope clarified

User wants a coin or optional rewarded-ad choice for each extra screw tray, broom, drill and magnet. Each grant supplies exactly one selected bonus for the current board attempt only. Extra trays unlock individually; broom/magnet/drill each provide one use. Unused bonuses expire when the board is completed or lost; nothing is banked for a later board. A fresh retry should start without prior attempt bonuses. Returning Home and resuming an unfinished attempt should retain that attempt's bonuses, consistently with existing saved attempts.

This is the intended policy, not an implemented economy change. Existing tool stock is currently persistent and needs a migration decision; do not silently discard it during implementation. Existing coin balances remain intact. Rewarded ads are not integrated yet; ad provider, failed/cancelled/unavailable ad handling and extra-tray coin prices remain pending. Preserve a verified no-purchase/no-ad solution for every board.

Bonus policy (October 29): purchases activate immediately and last only for the current attempt. Trays 150/250, broom 200, magnet 250, drill 150 coins. Crash recovery retains saved effects and refunds charged-but-unapplied purchases exactly once. Optional rewarded-ad flow is implemented behind a provider interface; no live ad account/SDK is connected, so the production choice reads AD UNAVAILABLE. Interrupted videos do not grant a reward; only recorded earned rewards can be recovered locally.

Robot and Train Car-format update (October 29): Robot now has 90 screws across eight assemblies; Train 108 across nine. Both mix all five colors, retain the compact toy-focused layout and full-size touch proxies, and use real shell/inner-part geometry instead of added retaining frames. Blocked screws use Car's dull feedback. Radio, Car, other approved boards, and opening artwork are preserved. New APK: Logs/UnscrewWonders-RobotTrainPlanning.apk. Device focus: compare Robot/Train difficulty, tap heads after rotating to all sides, expose the motor/gears, resume halfway through, and retry with the normal five overflow holes. No bonus is required to solve either board. Final verification: 27 distinct targeted checks passed. Phone/tablet free solutions verified, Robot peak overflow three and Train four, no mandatory tools. Resume and restart verified. APK signature verified and build source hashes match. Device approval pending.

Airplane/Gumball Car-format update (October 29): Robot/Train device approval received. Airplane now has 126 screws and Gumball 114, each with five colors and nine removable assemblies. Added retaining frames were removed; screw availability follows actual parts and heads. Airplane includes wing tops/undersides, fuselage, propeller, cockpit and landing gear. Gumball includes glass, candy, shell and base, with larger framing. Both have verified two-free-tray solutions with peak overflow four and no required tools. Broom/magnet/drill buttons show owned attempt-use quantities (including zero), while coin prices remain in the purchase dialog. Purchased tools continue to activate immediately. 67 distinct targeted checks passed; validation record: Logs/AirplaneGumballValidation.json. Signed APK: Logs/UnscrewWonders-AirplaneGumballPlanning.apk. Opening artwork and other approved board designs preserved. Device testing: compare planning difficulty, rotate and tap all sides, resume midway, check tool quantities before/after free use and coin purchase. Device approval pending.

Jack/Phone Car-format update (October 29): Airplane/Gumball approved after all device scenarios passed. Level 7 Jack now has 123 screws in eight assemblies; Level 8 Phone 126 in nine. Both use five colors, physically blocked screws, four-slot overflow planning, thin full-width tap faces and compact controls. Jack's face and phone lettering remain clear. Both solve with two free trays and no bonuses. Phone/tablet, hints, all-screw touch views, rack/deep resume, full dismantling, loss/retry and legacy Phone save checks passed, plus approved first-six and economy/control regressions: 38 checks total. Older Phone attempts restart the changed layout without changing lives, coins or completed levels. APK source/signature verified; new recipe present in packaged metadata; opening artwork and other approved board designs unchanged. APK: Logs/UnscrewWonders-JackPhonePlanning.apk. Validation record: Logs/JackPhoneValidation.json. Device testing is next.

Duck/Ferris Wheel Car-format update (October 29): Jack/Phone device approval received. Level 9 Duck now has 120 screws across nine assemblies; Level 10 Ferris Wheel has 132 across ten. Both mix five colors, use actual toy parts for physical blocking, retain dull blocked heads and forgiving touch selection, and have compact controls with room around the toy. Wings, shell, key, clockwork, passenger cars, wheel, axle cover and motor provide natural layers; screws also occupy backs and undersides. Both have verified two-free-tray solutions, peak overflow four, with no mandatory bonuses. Same-part head spacing and every-screw tap views checked. Phone/tablet, hints, rack/deep resume, full dismantling, reset, overflow loss/retry and old-layout recovery passed; old attempts start fresh without changing coins, lives or completed levels. Approved first-eight, tool quantities and bonus/crash-recovery checks passed: 46 distinct checks, zero failures. APK source/signature verified, recipe present in packaged metadata; opening artwork/scenes and other approved board designs unchanged. APK: Logs/UnscrewWonders-DuckFerrisPlanning.apk. Validation: Logs/DuckFerrisValidation.json. Device focus: explore all sides, compare planning difficulty, check head spacing/taps, and resume a partially solved board. Device approval pending.

Rocket/Carousel Car-format update (October 29): Duck/Ferris device approval received. Level 11 Rocket now has 138 screws and Level 12 Carousel 144, each across ten removable assemblies and five mixed colors. Extra heads occupy real surfaces on the backs, sides, canopy, fins and undersides. Rocket's nose and fins expose its shell, cockpit, fuel cells and engine; Carousel's crown, canopy, horses and turntable expose its music box. No added retaining frames or peeking. Existing fixed trim leaves with native assemblies for complete dismantling. Heads align with nose/canopy surfaces; blocked heads stay dull. Compact controls and forgiving touch targets follow the approved format. Both solve with two free trays and no bonuses, peak overflow four. All-screw touch views, spacing, phone/tablet hint and direct-tap solutions, rack/deep resume, reset, loss/retry and old-layout recovery passed. Older layouts restart without changing coins, lives or completed levels. Approved Car/Duck/Ferris, progression, quantity labels, controls and bonus/crash-recovery regressions passed: 44 distinct checks, zero failures. APK source hashes, signing certificate and new recipe in packaged metadata verified. Opening artwork/scenes and other approved board designs unchanged. APK: Logs/UnscrewWonders-RocketCarouselPlanning.apk. Validation: Logs/RocketCarouselValidation.json. Device focus: compare difficulty, explore all sides, expose the engine/music box, check head taps after rotating, and resume a partially solved board. Device approval pending.

Toaster/Mixer Car-format update (October 30): Rocket/Carousel device approval received. Level 13 Toaster now has 150 screws across eight assemblies; Level 14 Mixer has 144 across nine. Both mix five colors and use the approved compact HUD, dull blocked heads and forgiving touch targets. Screws occupy native surfaces on fronts, backs, sides, metal rails and undersides. Toaster's lever, front shell, chrome top and rear shell uncover its heaters and carriage; Mixer's speed switch and housing uncover its motor, while cup, cradle and shaft control access to the drip tray. No added retaining frames or peeking. Existing fixed trim leaves with native base assemblies for complete dismantling. Toast, milkshake surface and dials stay clear. Both solve with two free trays, no bonuses and peak overflow four. Spacing, every-screw touch views, phone/tablet direct taps and hints, rack/deep resume, reset, full dismantling, failure/retry and previous-layout recovery verified. Older attempts restart the changed layout without altering coins, lives or completed levels. Car/Rocket/Carousel, progression, tool quantities, music, controls and bonus/crash-recovery regressions passed: 45 distinct checks, zero failures. APK sources, certificate and packaged recipe verified. Opening artwork/scenes and other approved board designs unchanged. User approved the appearance. Signed APK: Logs/UnscrewWonders-ToasterMixerPlanning.apk. Validation: Logs/ToasterMixerValidation.json. Device testing is next.

Coffee Machine/Cash Register Car-format update (October 30): Toaster/Mixer device approval received. Level 15 Coffee Machine now has 153 screws across nine assemblies; Level 16 Cash Register has 162 across ten. Both use five mixed colors, native physical blocking, dull blocked heads, forgiving touch targets and compact controls. Added screws occupy real surfaces around the backs, sides, lids, casings and undersides. Tank, basket, brewing casing and carafe uncover the warmer, pump and circuit; latch, drawer and keyboard uncover coins, receipt parts and gears. Existing chassis/trim leave with native base assemblies for full dismantling. No added retaining frames or peeking. Water window, key numbers, receipt print and total display remain clear. Both solve with the two free trays, no bonuses and peak overflow four. Spacing, all-screw tap views, phone/tablet direct-tap and hint routes, rack/deep resume, reset, loss/retry and previous-layout recovery passed. Old unfinished layouts restart without changing coins, lives or completed levels. Approved Car/Toaster/Mixer, progression, music, quantity labels, controls and bonus/crash-recovery regressions passed: 45 distinct checks, zero failures. APK sources, certificate and packaged recipe verified; opening artwork/scenes and other approved board designs unchanged. Signed APK: Logs/UnscrewWonders-CoffeeRegisterPlanning.apk. Validation: Logs/CoffeeRegisterValidation.json. Device focus: compare planning difficulty, explore all sides, expose the pump/gears, check head taps after rotating, and resume a partly solved board. Device approval pending.

Jukebox/Soda Fountain Car-format update (October 30): Coffee Machine/Cash Register device approval received. Level 17 Jukebox now has 192 screws and Level 18 Soda Fountain 198, each across ten assemblies and five mixed colors. Existing paint, song cards, selectors and handle styling are preserved. Screws occupy real front/back panels, arch, tap hardware, chrome shelf, inner mechanisms and underside. Native console/crown/grille/window and tap/fascia/manifold/coil/drain/rear-panel layers provide blocking. Old Fountain mounting discs were replaced by narrow ivory edges attached to each head; the edges have no colliders and keep red screws distinct on cherry paint. No invented retaining frames or peeking. Both solve with the two free trays, no bonuses and peak overflow four. Spacing, all-screw touch views, native phone/tablet direct-tap and hint solutions, rack/deep resume, reset, full dismantling, failure/retry, previous-layout recovery and real Diner PLAY-button pointer checks passed. Older unfinished layouts restart without changing coins, lives or completed levels. Approved Car/Coffee/Register, progression, music, quantities, controls and bonus/crash-recovery regressions passed. Final result: 45 distinct checks passed. Two full clears initially hit the default 180-second test-runner limit; both reruns passed with a 300-second test-only timeout. Gameplay timing and APK code were unchanged by that adjustment. APK sources, signing certificate and packaged recipe verified; opening artwork/scenes and other approved board designs unchanged. Signed APK: Logs/UnscrewWonders-JukeboxSodaPlanning.apk. Validation: Logs/JukeboxSodaValidation.json. Device focus: compare planning difficulty, rotate to back/underside/shelf surfaces, expose records/speaker/pump, check red visibility and touch response, and resume partway through. Device approval pending.

### Pinball and test-coin verification — October 30, 2026

All 58 distinct checks passed. Pinball completes on native phone/tablet views with two free trays and no tools, peak overflow four; every screw has a tappable view. Rack/deep resume, old-layout recovery, full dismantling, reset, failure/retry and progression passed. Test-coin initial grant, repeatable refill, larger-balance preservation, real Settings click and unfinished-run preservation passed. Purchase, crash-recovery and approved-board regressions passed. Phone Settings and Pinball phone/tablet/rear/underside renders were inspected. Opening artwork/scenes and first eighteen approved board designs are unchanged. APK source and signing verified; zero build errors.

APK: [Pinball and test-coins build](../Logs/UnscrewWonders-PinballTesting.apk). Evidence: Logs/PinballValidation.json. User/Lundyn device approval is next.


### Regular Build and Run test coins — October 30, 2026

The first implementation compiled coins only for Editor/Development Build. The user uses regular Unity Build and Run, so Home Settings could omit the option. Test coins now follow Assets/Resources/WorkshopPlaytest.json (testCoinsEnabled=true during internal testing), independent of the Development Build checkbox. The initial 10,000 minimum, repeated refill and existing saves/rewards/prices are preserved. Disable the setting for a public non-development release. All 18 targeted checks passed; non-development APK built with zero errors, configuration packing, runtime code, signing and source hashes verified. APK: [Build and Run test-coins fix](../Logs/UnscrewWonders-BuildRunTestCoins.apk). Device confirmation pending.

### Rectangular Pinball — October 30, 2026

Pinball now has a 4.8-deep by 2.82-wide rectangular cabinet, a seven-degree sloped playfield and upright rear score display. Round hardware and cobalt/gold/chrome finishes are preserved. All five screw colors appear on each of ten assemblies; 204 screws total. Tray colors/orders vary, and verified free routes peak at four overflow spaces. Portrait and landscape framing keep the toy clear of controls; every screw passed screen-bound, UI and touch checks. All 31 distinct checks passed, including full phone/tablet solutions, saves, retry, previous-layout recovery and preservation regressions. An incompatible old Pinball attempt starts fresh while currency, lives and completed levels remain saved.

APK: [Rectangular Pinball](../Logs/UnscrewWonders-RectangularPinball.apk). Preview: [phone](../Logs/RectangularPinballPortraitFinal.png), [landscape](../Logs/RectangularPinballLandscapeFinal.png). Verification: Logs/RectangularPinballValidation.json. Opening screen, other approved board designs and working test coins remain unchanged. Device approval is next.

## Car replay pilot — October 30, 2026

Three new authored replay variations preserve the approved campaign Car and physical screw mounts. Different individual screw colors and tray orders create distinct planning. Per-variation progress, zero-move/mid-run resume, retries and 8/3-coin rewards are implemented. All 40 distinct automated checks passed; device review pending. See [Car replay details and short test checklist](CAR_REPLAY_PILOT.md). APK: Logs/UnscrewWonders-CarReplayPilot.apk. Opening and other approved boards are unchanged.


## Persistent Unity test coins — November 10, 2026

User requested enough coins for repeated bonus testing and confirmed seeing 10,000 coins on the active Unity Home screen. Assets/Resources/WorkshopPlaytest.json now includes editorCoinRefill alongside testCoinsEnabled. When both flags are true, the editor restores a minimum 10,000 wallet on startup/recompilation and Play-mode entry; spending still deducts until the next session/refill. Balances above 10,000 remain intact. The automatic hook skips batch tests. Existing manual Home/Settings refill remains, and the Unity Tools/ScrewPuzzle/Testing/Refill Test Coins menu uses the same guarded wallet function. Disable both flags before public release. No new APK was built in this task.

