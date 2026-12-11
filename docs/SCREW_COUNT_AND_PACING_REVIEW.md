# Screw-count and pacing review: proposed increase plan

November 21, 2026. Review complete. The Car 72 and Whac-A-Mole 150 pilots passed device testing. Robot 84 and Train 96 passed device testing. Airplane 96 and Gumball 102 passed device testing. Jack 108 and Phone 114 passed device testing. Duck 114 and Ferris Wheel 120 are implemented and automatically verified, awaiting device testing; all other target counts below remain proposals. The audit and current-count columns capture the pre-pilot baseline. See CAR72_WHAC150_PILOT.md for versioning and test evidence. Ticket Redemption Counter passed user testing at 150 screws. The user requested longer boards and a longer full-game playthrough, while keeping Radio welcoming, the opening unchanged and saved progress intact.

## What was checked

Loaded all 48 registered campaign boards in collection order in an isolated Unity test project and measured their current fresh-attempt layouts. Captured each rendered toy, part names/counts and color totals. Also sampled 19 older seed-0 layouts for compatibility planning. Challenge Lab and optional replay variations are excluded from the 48-board total. The audit passed. No game, recipe, scene, opening or production preference changes were made.

The legacy sample is a count/selection audit, not a replay test of every old checkpoint or seed. Human no-bonus timing data has not been supplied; accelerated automated run times are not estimates of player clear time. Proposed placement still requires mesh, touch-target and route validation.

## Findings

There are six count drops within collections:

| Collection | Handoff | Current change |
| --- | --- | --- |
| Toy Shop | Toy Telephone → Wind-up Duck | 90 → 84 (-6) |
| Retro Diner | Retro Toaster → Milkshake Mixer | 96 → 90 (-6) |
| Retro Diner | Soda Fountain → Waffle Iron | 114 → 90 (-24) |
| Vintage Arcade | Tabletop Basketball → Whac-A-Mole | 150 → 120 (-30) |
| Music Room | Drum Kit → Accordion | 135 → 132 (-3) |
| Music Room | Accordion → Saxophone | 132 → 126 (-6) |

The two largest drops occur when collections extend beyond their original six boards: Basketball 150 → Whac-A-Mole 120, and Soda Fountain 114 → Waffle Iron 90. Seaside stays at 135 for all six boards; several other stretches are flat. Counts alone do not measure difficulty, but these drops reduce the required removal actions.

Some older saved layouts are denser than current fresh layouts: Car 84 versus 54, Robot 90 versus 60, Train 108 versus 66, and other legacy variants. Use the current fresh-layout baseline when comparing new targets; retain legacy layouts for their existing unfinished attempts.

## Recommended targets

Keep Radio exactly at 30 screws with its three-color introduction. Increase the rest in controlled steps, remove within-collection count drops, and use 150 as the mature-board baseline already tested on Basketball and Ticket Counter. Broad finales can go higher. Plateaus are acceptable when planning complexity grows; do not force a count increase onto thin or crowded surfaces.

| Collection | Current removals | Proposed removals | Increase | Proposed count progression |
| --- | ---: | ---: | ---: | --- |
| Toy Shop | 882 | 1,170 | +288 | 30 → 72 → 84 → 90 → 96 → 102 → 108 → 114 → 114 → 120 → 120 → 120 |
| Retro Diner | 1,281 | 1,650 | +369 | 120 → 126 → 126 → 132 → 132 → 138 → 138 → 144 → 144 → 150 → 150 → 150 |
| Vintage Arcade | 1,560 | 1,800 | +240 | 150 → 150 → 150 → 150 → 150 → 150 → 150 → 150 → 150 → 150 → 150 → 150 |
| Music Room | 783 | 918 | +135 | 150 → 150 → 150 → 150 → 150 → 168 |
| Seaside Workshop | 810 | 978 | +168 | 150 → 156 → 162 → 162 → 168 → 180 |

Across the existing 48 boards, this first-pass proposal adds **1,200 screw removals**, from **5,316 to 6,516**: approximately **22.6% more actions**. Actual time improvement must be measured in the pilots. These are not final caps or promised duration gains. Each collection has a coherent ramp or plateau; a collection's opening need not equal the previous collection's finale because collections are separate paths. Future collection extensions should avoid restarting at a lower count than their preceding board.

### Board-by-board proposals

#### Toy Shop

| Board | Toy | Current | Proposed | Added | Placement / constraint |
| ---: | --- | ---: | ---: | ---: | --- |
| 1 | Radio | 30 | 30 | 0 | Keep the welcoming three-color, 30-screw opening unchanged. |
| 2 | Race Car | 54 | 72 | +18 | Near/far body panels, hood, trunk, inner side and underside; retain wheel and bumper counts. |
| 3 | Toy Robot | 60 | 84 | +24 | Chest/back, shoulder housings, palms and feet; keep the face clear. |
| 4 | Toy Train | 66 | 90 | +24 | Boiler sides, cab, tender and underside; avoid crowding wheel rims. |
| 5 | Toy Airplane | 72 | 96 | +24 | Upper/lower wing faces, fuselage panels and tail roots; avoid the propeller tips. |
| 6 | Gumball Machine | 78 | 102 | +24 | Cabinet sides, rear, base and mechanism panels; preserve the clear globe. |
| 7 | Jack-in-the-Box | 84 | 108 | +24 | Box walls, rear, inner lid and bottom; keep the clown readable. |
| 8 | Toy Telephone | 90 | 114 | +24 | Base rear/underside and bell housing; preserve dial labels and receiver readability. |
| 9 | Wind-up Duck | 84 | 114 | +30 | Torso rear/sides, under-wing surfaces and belly plate; keep bill/eyes clear. |
| 10 | Toy Ferris Wheel | 84 | 120 | +36 | Gondola panels, hub, rear supports and base; avoid narrow spokes. |
| 11 | Wind-up Rocket | 90 | 120 | +30 | Body sections, hatch panels, broad fin faces and underside; avoid the nose point. |
| 12 | Wind-up Carousel | 90 | 120 | +30 | Canopy panels, rear deck and base underside; keep horses and thin poles clear. |

#### Retro Diner

| Board | Toy | Current | Proposed | Added | Placement / constraint |
| ---: | --- | ---: | ---: | ---: | --- |
| 1 | Retro Toaster | 96 | 120 | +24 | Front/rear casing, bottom and broad rim areas; preserve bread and slot visibility. |
| 2 | Milkshake Mixer | 90 | 126 | +36 | Base, rear motor housing and service covers; avoid the narrow mixing shaft. |
| 3 | Coffee Machine | 96 | 126 | +30 | Case sides/rear and drip-tray underside; preserve the cup/pour opening. |
| 4 | Cash Register | 102 | 132 | +30 | Drawer front/rear, case sides and underside; keep keys/readout readable. |
| 5 | Retro Jukebox | 108 | 132 | +24 | Rear cabinet, side cheeks and speaker panels; retain the approved silhouette. |
| 6 | Soda Fountain | 114 | 138 | +24 | Base, side panels, rear and upper housing; retain red-screw contrast rims. |
| 7 | Waffle Iron | 90 | 138 | +48 | Outer shells, waffle-plate rims, heating beds and lower housing; protect hinge/handle spacing. |
| 8 | Countertop Scale | 105 | 144 | +39 | Case rear/sides, bowl outer rim and base underside; keep the dial clear. |
| 9 | Tabletop Fan | 120 | 144 | +24 | Base, motor cover and stand panels; avoid packing the thin guard wires. |
| 10 | Pie Display Case | 120 | 150 | +30 | Roof, sides, rear and base; keep the pies visible through the doors. |
| 11 | Ice Cream Cart | 120 | 150 | +30 | Freezer lids, rear/side panels and underfloor; preserve the ice-cream motif. |
| 12 | Diner Booth | 120 | 150 | +30 | Table underside, bench exteriors, seat backs and rear/base surfaces. |

#### Vintage Arcade

| Board | Toy | Current | Proposed | Added | Placement / constraint |
| ---: | --- | ---: | ---: | ---: | --- |
| 1 | Pinball Machine | 120 | 150 | +30 | Playfield borders, side/rear cabinet and base; preserve the long rectangular shape. |
| 2 | Arcade Cabinet | 126 | 150 | +24 | Side walls, rear service panel, lower cabinet and bezel; retain control visibility. |
| 3 | Skee-Ball | 132 | 150 | +18 | Outer lane walls, target rear, base and rails; keep the ball path clear. |
| 4 | Air Hockey | 138 | 150 | +12 | Side aprons, goal panels, corner housings and underside; avoid filling the playfield. |
| 5 | Claw Machine | 144 | 150 | +6 | Roof, rear, side frames, console and base; preserve the visible prize window. |
| 6 | Tabletop Basketball | 150 | 150 | 0 | Already at 150: keep count; use as a reference for the expansion handoff. |
| 7 | Whac-A-Mole | 120 | 150 | +30 | Front/rear doors, play-deck border, cabinet shell and base; keep mole wells and hammer rack clear. |
| 8 | Dance Arcade Machine | 120 | 150 | +30 | Platform surfaces/undersides, speaker backs and service door; retain readable arrows. |
| 9 | Motorcycle Racing Cabinet | 120 | 150 | +30 | Rear monitor panel, broad base/underside and bike body panels; keep handlebar mounts seated. |
| 10 | Foosball Table | 120 | 150 | +30 | End panels, outer aprons, braces and underside; avoid crowding small player bodies. |
| 11 | Prize Wheel | 120 | 150 | +30 | Rear cabinet, console back, pedestal and base; preserve pointer and rim readability. |
| 12 | Ticket Redemption Counter | 150 | 150 | 0 | Already at 150 and user-approved: keep as the tested higher-count reference. |

#### Music Room

| Board | Toy | Current | Proposed | Added | Placement / constraint |
| ---: | --- | ---: | ---: | ---: | --- |
| 1 | Record Player | 120 | 150 | +30 | Case exterior, lid rear/underside and base; keep the record and controls readable. |
| 2 | Electric Guitar | 126 | 150 | +24 | Body front/back and cavity covers; leave the neck/frets and thin details spacious. |
| 3 | Drum Kit | 135 | 150 | +15 | Drum shells, rear/side faces and broad stand bases; preserve head logos and thin stands. |
| 4 | Accordion | 132 | 150 | +18 | End cases, rear panels and base; avoid crowding keys and bellows. |
| 5 | Saxophone | 126 | 150 | +24 | Body rear, bell exterior, bow and broad linkage covers; neck/small keys need strict spacing checks. |
| 6 | Grand Piano | 144 | 168 | +24 | Broad lid top/underside, rear case and base; keep the keyboard readable. |

#### Seaside Workshop

| Board | Toy | Current | Proposed | Added | Placement / constraint |
| ---: | --- | ---: | ---: | ---: | --- |
| 1 | Sailboat | 135 | 150 | +15 | Hull/decks, keel, broad sail panels and underside; avoid thin mast/rigging. |
| 2 | Lighthouse | 135 | 156 | +21 | Tower bands, lantern base, broad roof panels and grounds/base. |
| 3 | Submarine | 135 | 162 | +27 | Hull rear/underside, hatch rings and broad fin faces; avoid the periscope. |
| 4 | Diving Helmet | 135 | 162 | +27 | Helmet dome rear/sides, collar and breastplate; preserve the visor opening. |
| 5 | Tugboat | 135 | 168 | +33 | Hull sides, rear deck, cabin roof and underfloor; keep the chimney/railings uncluttered. |
| 6 | Treasure Chest | 135 | 180 | +45 | Broad lid, rear/side panels and underside; preserve the lock and decorative bands. |

## First pilot: one early board and one later board

### Car: 54 → 72 (+18; approximately 33%)

Retain all thirteen assemblies and the current flush, staggered format. Add three screws to each of Near Side, Far Side, Inner Side, Hood, Trunk and Underside Service. Leave the four wheel faces, bumpers/nose and compact top-service section at their current counts. This is a placement budget to prototype, not final coordinates.

### Whac-A-Mole: 120 → 150 (+30; 25%)

Add six screws each to Front Service Door, Rear Service Door, Play Deck, Cabinet Shell and Base and Feet. Place deck additions around the well borders; do not crowd the mole wells, hammer rack or small cam pieces. Retain twelve assemblies. This directly repairs the 150 → 120 count drop after Basketball.

These two pilots compare a welcoming early-game step with a mature board. Waffle Iron 90 → 138 is the next high-priority handoff pilot after calibration; its +53% target makes surface/readability validation especially important. Guitar, Saxophone, Fan and other narrow-detail models require stricter placement checks. If a target cannot fit comfortably, revise the collection targets coherently instead of shrinking touch targets or introducing a new isolated count drop.

## Calibration and rollout

1. Prototype Car and Whac-A-Mole in a development build. Compare current and proposed no-bonus clear times with the same testers; record first-run time, a replay time if practical, retries, rotations, missed taps, tools wanted/used and whether the board became repetitive. Do not add a forced timer or artificial delays.
2. The pilot should increase removal actions and measured play time while remaining enjoyable and readable. Set human timing bands from these results; no unsupported minimum-minute target is imposed now. If 150 still clears too quickly, assess selected 165/180 profiles where surfaces support them.
3. Recalibrate the full target table before implementing the remaining boards. Follow with complete collection passes in small development batches: Toy Shop, Retro Diner, remaining Arcade, Music Room and Seaside. Address the large Diner/Arcade expansion handoffs early.
4. Partial pilot builds can temporarily contain an unfinished count curve. Promote a coherent full collection profile before launch; do not treat a two-board pilot as the final campaign curve. Keep Basketball and Ticket Counter at their already-approved 150 unless later evidence warrants a separate proposal.
5. Future board plans must include the preceding count, a surface-based screw budget, color/order balance and a duration-test checkpoint before model authoring. Avoid inheriting a fixed 120-screw template by default.

## Engineering and saved-progress requirements

- Keep stable level IDs, existing completion/unlock keys, original migration cap (36), collection paths, rewards, inventory, lives and cosmetics. Count changes must not reset progress or award a second first-clear/discovery reward.
- Add a versioned layout/profile for new attempts. Preserve the currently published geometry, coordinates, colors, tray orders and seed meanings for unfinished old attempts. A player finishes or restarts that old attempt before moving onto the new profile. Reserve genuinely unused per-board seed ranges after auditing all selectors.
- Do not overwrite spatial-colors-v1 or another published recipe/signature. Route saved signatures and layout seeds to their frozen model/recipe; new profiles get their own data/version. If geometry must change, retain the old builder rather than mutating a shared model used by an old save.
- Keep the approved silhouettes/materials and current comfortable visual/tap targets. Prefer broad fronts, backs, sides and undersides; use real surface mounts, staggered spacing and readable contrast. Model scaling or target adjustments require a new-layout review.
- Keep five varied colors on non-Radio boards. Each color's count must be divisible by three and exactly equal its tray-order demand. Vary pairings and avoid monochrome clusters. Totals need not split equally between five colors when the board total does not permit that.
- Preserve physical blocking only, dull blocked-head feedback and the approved lack of peeking. Do not add invisible prerequisites to make a higher count feel harder.
- Prove at least two legitimate no-bonus routes with two free trays and five default overflow holes, targeting at most four occupied overflow slots on the authored routes. Extra tools remain optional.
- Run native pointer/hint clears, mesh support/spacing and all-around accessibility checks; phone/tablet UI fit; new/old mid-run saves and cold resume; actual finish screen/Next; reward-once; replay; bonuses/inventory; overflow rescue/loss; lives and shop/ad regressions as affected. Explicitly validate ordinary tray accounting before terminal recovery so the recovery fix does not hide a broken new recipe.

## Evidence and visuals

- Runtime inventory: Logs/ScrewCountPlanning/Inventory.json. Proposal/rollups: Logs/ScrewCountPlanning/ProposedCounts.json. Audit result: Logs/ScrewCountPlanning/InventoryTests.xml.
- Current model contact sheets: [Toy Shop](</C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/ScrewCountPlanning/toy-shop-contact.png>), [Retro Diner](</C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/ScrewCountPlanning/retro-diner-contact.png>), [Vintage Arcade](</C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/ScrewCountPlanning/vintage-arcade-contact.png>), [Music Room](</C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/ScrewCountPlanning/music-room-contact.png>), [Seaside Workshop](</C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/ScrewCountPlanning/seaside-workshop-contact.png>). These show current models, not proposed placements. Front views do not establish hidden-surface capacity.
- Legacy seed-0 samples are retained in Inventory.json; they are alternatives for existing saves and are not added to the campaign action total. Full save compatibility testing remains required during implementation.

Status: review and proposal only. No board counts, models, opening assets, recipes, save formats or player progress were changed.

Preservation verification: all 1277 Assets/Packages/ProjectSettings files match the pre-review baseline. The audit utility ran only in an isolated test copy; production preferences were not edited. See Logs/ScrewCountPlanning/Preservation.json. No new APK is needed for this planning-only review.
