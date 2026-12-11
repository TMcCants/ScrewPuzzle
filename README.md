# ScrewPuzzle

The locked V0.5 art direction is documented in
[`docs/VISUAL_DIRECTION.md`](docs/VISUAL_DIRECTION.md).

A small, expandable Unity puzzle game built as both a commercial learning project and a complete game-shipping exercise.

## Current Product Direction

The game begins with a simple screw/sort puzzle core, uses restoration as the immediate payoff, and deliberately postpones the larger collection/meta layer until later iterations.

**Core progression philosophy:**

> Puzzle first → restoration payoff second → collection/meta layer later.

## Core Level Sequence

1. The player sees a broken object.
2. The player solves the screw/sort puzzle by removing legal screws, managing limited tray space, and clearing matching sets.
3. Panels or components release as progress is made so the object visibly responds to the player's actions.
4. The puzzle reaches completion when all required screws/components are cleared.
5. The object restores or reassembles.
6. The restored object briefly comes to life for a satisfying completion moment.

Examples of completion beats:

- Vintage radio lights up and plays a short sound/static cue.
- Toy robot wakes up.
- Old camera flashes.
- Small CRT television flickers on.
- Toy car rolls forward.

## Starter Object Family

The first object set is intentionally compact and mechanically readable:

- Vintage radio — planned first object / Level 1
- Toy robot
- Old camera
- Small CRT television
- Toy car

## Development Philosophy

This project is intended to teach game development by ownership rather than by requiring every line of code to be written manually.

The working rhythm is:

**Vale builds → Vale explains → Tamika documents → Tamika modifies → review together.**

The goal is for Tamika to understand the codebase well enough to explain its systems, safely modify them, and eventually extend the game independently.

## V0.1 Technical Foundation

The first playable vertical slice is now implemented for Unity 6. It includes:

- one portrait radio level
- nine colored screws
- per-screw blocking dependencies
- a five-slot tray
- match-three clearing
- a full-tray loss state
- restart controls
- staged radio-part release
- a final restoration and radio pulse effect

The level uses simple generated shapes so gameplay can be tested before permanent art exists.

## V0.2 Multi-Level Foundation — Complete

The radio and toy-car levels now share the same prototype builder and gameplay systems. A reusable
`LevelDefinition` owns tray capacity, match size, screw colors, screw positions, blocker indexes,
and object-specific completion messages. Each object keeps its own visual construction and final
restoration effect. A level-selection screen and one-value local save unlock the toy car after the
radio is completed.

## V0.5 Production Visual Pass — Complete

V0.5 replaced the prototype presentation with the locked warm-workshop art direction. It includes
production radio and toy-car artwork, reusable hardware and interface styling, level-select cards,
the Lunyx app icon and loading screen, gameplay visual feedback, audio controls, and Android-safe
portrait presentation. All Android test scenarios passed on September 21, 2026.

## V0.6 Toy Robot Level — Complete

The production toy robot is integrated as Level 3 with twelve screws, four repair stages, two
dependency tiers, persistent local progression, and a three-card level-select flow. The complete
Radio → Toy Car → Toy Robot journey and both win/loss paths have passed Unity regression testing.
Android version `0.6.0` (version code `3`) passed all functional and visual scenarios on a physical device on September 22, 2026. See
[`docs/V06_ROADMAP.md`](docs/V06_ROADMAP.md) for the locked scope and acceptance criteria.

## V0.7 Navigation and First-Time Experience — Complete

Phase 1 adds shared in-level navigation across all three restorations: Resume, Restart, confirmed
return to Level Select, result-screen escape routes, and Android Back-button handling. Version
`0.7.0` (Android version code `4`) includes first-play guidance for genuinely new Level 1 players.
Tamika confirmed all test scenarios passed on her computer and physical Android phone on
September 27, 2026. All three automated Edit Mode tray-rule tests also passed that day. See
[`docs/V07_ROADMAP.md`](docs/V07_ROADMAP.md) for the locked behavior map and acceptance criteria.

## V0.8 Old Camera — Complete

Level 4 adds twelve screws and four repair stages. Toy Robot unlocks
Old Camera, whose restoration ends with lens focus and a local flash. Level Select shows four
cards. Tamika confirmed all prototype test scenarios passed on both her PC and physical
Android phone on September 27, 2026. Layered leather-and-brass production camera artwork is now
integrated. Tamika also confirmed all final production-art test scenarios passed on both PC
and physical Android phone on September 27, 2026, completing V0.8. See
[`docs/V08_ROADMAP.md`](docs/V08_ROADMAP.md) for scope, save compatibility, and acceptance checks.

## Open and Play

### Separate 3D Radio experiment

Use **Tools → ScrewPuzzle → Open 3D Radio Test** to try a separate rotating-radio scene.
It combines exposed-screw taps and drag rotation with four color-assigned three-hole trays, two free and two test-unlock trays,
and Restart. Each plate releases after its three screws are collected, revealing the next layer. A smaller front plate adds three blue screws behind the outer plate (15 screws and 5 plates total).
Screws turn and lift before tray flight, and plate release includes a small wobble and optional sound.
It has no saved progression yet. The existing
2D levels remain intact. See [the experiment guide](docs/RADIO_3D_EXPERIMENT.md) for PC checks
and the dedicated Android test-build command.

### Main game

V0.9 is in progress: a playable CRT Television prototype is now Level 5. It has fifteen screws,
five repair stages, and a screen-flicker completion effect. Old Camera unlocks Television and
the selector now has five cards. All prototype test scenarios were reported passed. Production
CRT artwork is integrated and needs its final PC/phone regression pass.
See [the V0.9 roadmap](docs/V09_ROADMAP.md) for test routes and acceptance checks.

1. Add this repository folder as a project in Unity Hub.
2. Open it with Unity `6000.3.23f1` or a compatible Unity 6 editor.
3. Open `Assets/Scenes/Loading.unity` to test the complete startup flow, or open
   `Assets/Scenes/LevelSelect.unity` to skip directly to level selection.
4. Set the Game view to a portrait ratio such as `9:16`.
5. Press Play.

Level 1 begins unlocked. Completing the radio unlocks Toy Car; completing Toy Car unlocks Toy
Robot. Unlocks save on the local device. Completing Radio opens Toy Car directly, completing
Toy Car opens Toy Robot directly, completing Toy Robot unlocks and opens Old Camera, and
completing Old Camera unlocks and opens CRT Television. Completing Television returns to Level Select.

Radio and Toy Car use the safe red → blue → yellow route. Toy Robot uses first red → blue or yellow
→ the remaining middle color → final red. Mixed-color choices can fill the tray and demonstrate the
loss state.

Read [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md) before changing gameplay rules and [`docs/UNITY_SETUP.md`](docs/UNITY_SETUP.md) before replacing the generated prototype visuals.

### Separate 3D Toy Car experiment

Use **Tools → ScrewPuzzle → Open 3D Toy Car Test** for the second rotating 3D board. It has 15 screws, five removable panels, an inner side layer and the shared color trays, animation and sound. Use **Build 3D Toy Car Android Test** for its separate phone APK. See [the toy-car test guide](docs/TOY_CAR_3D_EXPERIMENT.md).

### Combined 3D Workshop

The Workshop now includes Radio, Toy Car and Toy Robot, each with saved completion
and replay. See [the toy robot test guide](docs/TOY_ROBOT_3D_EXPERIMENT.md).

Use **Tools → ScrewPuzzle → Open 3D Workshop** to choose Radio, Toy Car or Toy Robot. All boards have a **BOARDS** button; unfinished visits resume automatically; Restart begins a fresh puzzle. **Build 3D Workshop Android Test** creates one test app containing the selector and all three boards. See [the navigation test guide](docs/3D_WORKSHOP_NAVIGATION.md).

Workshop puzzle variety: Radio provides the introductory layout; Toy Car uses staggered screws and reordered colors; Toy Robot has 18 screws and a deeper six-plate puzzle. See [the variety test guide](docs/WORKSHOP_PUZZLE_VARIETY.md).
## Current project roadmap

See [Unscrew Wonders roadmap](docs/ROADMAP.md) for current priorities, planned profile frames, economy decisions, and completed milestones. Update its statuses when approved work starts, finishes, or is deferred.
