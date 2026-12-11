# Retro Diner expansion — six-board plan

Planning only. No game code, opening art, approved board, save data or APK changes were made. The user approved planning six additions and safe progression on November 20, 2026. These board concepts are proposals for review before authoring.

## Collection target and correction

There are five current collections, not six. Twelve boards per collection yields 60 boards, not 72. The earlier chat count was incorrect.

| Collection | Approved at planning start | Target | Additions originally planned |
| --- | ---: | ---: | ---: |
| Toy Shop | 12 | 12 | 0 |
| Retro Diner | 6 | 12 | 6 |
| Vintage Arcade | 6 | 12 | 6 |
| Music Room | 6 | 12 | 6 |
| Seaside Workshop | 6 | 12 | 6 |
| Total | 36 | 60 | 24 |

This Retro Diner batch would bring the game to 42 boards. The remaining three expansions would add another 18.

## Proposed lineup

The six approved Diner boards remain Toaster, Milkshake Mixer, Coffee Machine, Cash Register, Jukebox and Soda Fountain. All six additions are distinct objects, not repeat versions of those boards.

| Diner board | Proposed object | Visual direction | Planning emphasis |
| --- | --- | --- | --- |
| 7 | Waffle Iron | Butter-yellow enamel, charcoal cooking plates, chrome hinge and handle | Gentle step beyond Soda Fountain. Choose a lid/hinge or base opening; uncover plate fasteners while managing the next tray colors. |
| 8 | Countertop Scale | Seafoam body, ivory dial, brass pointer and stainless weighing bowl | Bowl, platform, dial housing and underside create different access routes. Opening one side should expose useful choices on another. |
| 9 | Tabletop Fan | Coral motor housing, ivory blades and chrome stand/guard | Explore front, back, tilt joint and base. The real fan guard and motor housing provide readable physical obstruction; no added enclosure around the toy. |
| 10 | Pie Display Case | Aubergine trim, warm wood shelves, brass fittings and clear display panels | Follow door/frame/shelf dependencies. Keep transparent decoration from becoming an unexplained invisible blocker; structural pieces must make blocked access clear. |
| 11 | Ice Cream Cart | Turquoise and ivory cabinet, navy wheels and chrome handles | Two alternative openings through lid hardware or service-side panels, then wheels/chassis. Mix colors across both ends so clearing one area does not complete every order. |
| 12 | Diner Booth | Burgundy upholstery, ivory tabletop and chrome supports | Collection finale: seat backs, cushions, table and supports with front/rear/underside choices. Difficulty comes from choosing the next assembly and managing overflow. |

These are visual/puzzle intentions, not already-authored or verified puzzles. Start with Waffle Iron, test it, then build one board at a time. Review boards 7–8 as a small batch before locking the pressure target for 9–12; finish with a collection polish pass.

## Common design rules

- Preserve the approved compact play layout, large readable objects, staggered seated screws and five varied screw colors.
- Use the Soda Fountain color-mix standard: avoid same-color clusters and repeated color pairings. Keep each color distinguishable against the object's finishes.
- Let actual surface area determine screw count. No mandatory increase per board and no doubling/tripling to make a board last longer.
- Use actual object parts and screw interference for blocking. No arbitrary locks, added blocker squares or peeking.
- Author at least two workable opening routes per new board. Validate a complete solution with two free color trays and five overflow holes, without coins, ads, purchased tools or extra holes.
- Raise planning pressure gradually through layer access, tray order and meaningful color choices. A beginner's wrong choice may fail, but the validated free route must not require filling overflow or buying a rescue.
- Retain all existing inventory, prices, gifts, lives, eight-hole drill limit and rewards unless separately approved. Do not promise new milestones, gifts or bonus rewards in this plan.

## Recommended progression

Treat the additions as **Retro Diner boards 7–12** in the collection. Do not renumber existing Levels 1–36. Keep every original board's ID, scene, recipe, completion and unfinished run intact.

1. Completing Soda Fountain (`retro-diner-006`, existing Level 18) unlocks Waffle Iron (`retro-diner-007`). Existing Soda Fountain winners qualify automatically; no replay of the first six is required.
2. Unlock boards 8–12 sequentially from completion of the preceding new board. Reserve stable IDs `retro-diner-008` through `retro-diner-012` for these additions.
3. After Soda Fountain, the primary Next action can continue to Diner board 7. Vintage Arcade remains available under its existing unlock rule, so players may continue the original campaign instead.
4. Next within the new Diner path follows 7 → 8 → 9 → 10 → 11 → 12. Finishing board 12 returns to the Diner catalog with 12-of-12 completion when applicable; offer Vintage Arcade if the player wants to continue there.
5. Existing players in Arcade, Music Room or Seaside retain access and their current unfinished attempt. Do not redirect Home Continue away from an unfinished run or interrupt their current campaign to force them back to Diner.
6. If a returning player has no unfinished run, prefer their original campaign frontier while original content remains. Show a NEW BOARDS badge on Retro Diner. Once the original campaign is complete, the earliest unlocked incomplete addition becomes a Continue destination.
7. During staged release, show the actual number of playable boards (for example 6 OF 7), with an expansion notice if useful. Never show unbuilt boards as playable, mark them complete, or lock existing collections because Diner now has more boards. Once all six ship, use completed-out-of-12 status.
8. Existing icon/frame milestone requirements remain at their current numeric thresholds. In particular, Diner's existing six-board reward remains earned; it must not silently become a twelve-board requirement.

Display the additions with collection-relative labels, such as “Retro Diner • Board 7,” so players are not sent from Level 18 to a misleading new global Level 37 and then back to 19. The existing 1–36 labels remain unchanged. If the current registry still needs unique integer Number values during implementation, append 37–42 internally; those values must not define unlocks or the new cards' primary labels.

## Save compatibility and implementation preparation

Current completion and run keys use stable board IDs, which is a useful foundation. Unlocking and Next currently depend on a global integer/order in WorkshopLevelProgress and WorkshopLevels. Simply inserting six entries or raising UnlockedThrough to 37 would be unsafe: it could relock later content or unlock unrelated boards.

Before shipping the first addition:

- Introduce explicit stable-ID unlocks and collection-path successors, separately from displayed numbers and registry insertion order.
- Migrate existing unlocked access from the current 36-board mapping into a versioned additive record. Retain the old numeric value as a backup; never reinterpret it against a reordered registry.
- Derive the new board-7 entitlement from Soda Fountain's existing completion flag. Derive the next additions from their own prerequisites.
- Leave all old completion/run/replay/last-level keys and run signatures unchanged. Preserve action history, rotation, rack contents, bonus effects, inventory, wallet, purchase/ad receipts, lives and selected profile cosmetics.
- Make migration repeatable without adding progress, tools or currency twice. Do not remove unlocks already earned, including currently unlocked-but-unplayed boards.
- Route Home Continue, Next, replay, catalog PLAY buttons, collection totals and collection completion independently of a raw Number <= highest-number check.

No migration, label change or progress write is being performed in this planning pass.

## Acceptance checks for the first implementation

- Fresh player: Diner 7 stays locked until Soda Fountain is complete; that completion opens Diner 7 and retains Arcade's existing entry access, without opening unrelated later Arcade levels.
- Existing Level-18 winner: sees Diner 7 immediately, with the first six completion records unchanged.
- Existing Arcade/Music/Seaside player: all previously unlocked boards remain accessible, current save resumes exactly, and Continue stays with their current run/frontier.
- Existing all-36 winner: all 36 remain completed and replayable; Diner 7 is offered without replaying an old board.
- Subsequent additions unlock only from their own predecessor; completing them never jumps the original global unlock frontier.
- Earned six-board Diner cosmetics stay unlocked. No old first-clear rewards or free gifts are paid a second time.
- Staged 7/8/…/12-board catalogs show accurate counts; new cards are reachable on phone/tablet and do not displace current saved runs.
- Upgrade/migration repeat, clean install, cold resume, replay, Next and final collection return all pass before an APK is handed over.

## Next concrete step

Review this lineup and progression plan with the user. Once accepted, implement the stable-ID progression extension and Waffle Iron together, verify legacy-save compatibility and the two free routes, then deliver a test APK. Keep the other five concepts as planned content until their own authoring/testing passes.


Implementation update: the user approved this plan and Waffle Iron authoring. Board 7 is now implemented and automatically verified; native phone testing is pending. The five remaining additions are still planned. See docs/RETRO_DINER_BOARD7_WAFFLE_IRON.md.


Current implementation update: Waffle Iron passed user testing. Countertop Scale (Diner board 8) is implemented and automatically verified, awaiting phone review. Retro Diner has eight playable boards; four planned additions remain. See docs/RETRO_DINER_BOARD8_COUNTERTOP_SCALE.md.

November 20, 2026: Nine Diner boards playable; Fan verified and awaiting phone review. Pie Display Case, Ice Cream Cart and Diner Booth remain planned.

November 20, 2026: Tabletop Fan passed user testing. Pie Display Case is now implemented as Diner board 10 and in verification; Ice Cream Cart and Diner Booth remain planned.

November 20, 2026: Pie Display Case passed user testing. Ice Cream Cart is implemented as Diner board 11 and in verification. Diner Booth is the final planned addition for this collection.

November 20, 2026: Ice Cream Cart passed user testing. Diner Booth is implemented as board 12 and in verification. All six additions now exist, completing twelve playable Retro Diner boards; finale user review remains pending.

November 21, 2026: Diner Booth passed user testing. All twelve boards are individually approved; the collection-wide polish pass is now in progress. Existing designs and saves remain protected.
