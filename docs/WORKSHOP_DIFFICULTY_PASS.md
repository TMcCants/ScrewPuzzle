# Difficulty progression after the radio

Lundyn approved the harder gumball board and the lives/countdown system. This pass
raises the car, robot, train, and airplane toward that benchmark. The introductory
radio, accepted gumball layout, five-life limit, 15-minute recovery, and Game Over
on the fifth stored screw are unchanged.

| Board | Rack spaces needed on its intended opening route | Visible planning problem |
| --- | --- | --- |
| Radio | Unchanged introduction | Learn matching and rotation |
| Car | 2 | Side safety frame covers the far side; far-side braces hold the bonnet and motor guard |
| Robot | 3 | Chest fasteners release the back and shoulder braces; optional arm moves use storage |
| Train | 3 | Boiler frame holds the far side and tender; later frames cover cab, wheels, and chassis; nose moves are optional |
| Airplane | 4 | Wing frame holds the far wing, which retains the nose and spring guard; cockpit and landing gear follow; tail moves are optional |
| Gumball | 4, unchanged | Existing crank/globe retaining frame and optional base screws |

Retaining covers and connecting bars have real visible meshes and colliders.
They disappear with the assembly that owns them. No assembly-order rule is added
to screw accessibility. All boards still use the two free trays and five rack spaces.

The train and airplane still permute screw colors and physical sockets by saved
seed. Their supplied solutions require three and four rack spaces respectively.
Hints on these four boards prefer the revised route and turn toward a required
part even when it is on the far side; optional visible screws should not lure a
hint into filling the rack. The radio and gumball retain their existing hint policy.

Changed colors/cover signatures restart old unfinished runs on the four changed
boards. Completion records and lives remain intact. Radio and gumball runs are unaffected.

## Lundyn's comparison

1. Keep the radio as the easy baseline, then play car → robot → train → airplane.
2. Try without hints first. Note where choosing a part requires a pause to plan.
3. Check whether every blocked screw has a visible cover in its way.
4. Inspect optional rear, arm, nose, and tail moves before spending rack space.
5. Resume partway through, finish with two free trays, and try hints on a second run.
6. Compare the airplane with the accepted gumball board. Report any sudden jump
   in difficulty, frustrating guesswork, or obviously skippable challenge.

## Initial automated checks

`Logs/difficulty-layouts.xml`: the four-board physical tap-through test passed,
including storage bottlenecks, saving/resuming at each bottleneck, free-tray
completion, and restart restoring the visible guards. Two additional cases audited
1,000 train seeds and 1,000 airplane seeds for deterministic generation, matching
color totals, and safe three-/four-space solutions.

`Logs/difficulty-preview.xml`: front and rear renders of all four boards passed
and were visually inspected (`Logs/Difficulty-*-Front.png`, `Logs/Difficulty-*-Rear.png`).

`Logs/difficulty-regression.xml`: all 24 regression cases passed, including the
revised boards' completion/restart/resume flows, hints across all five original
toys, bonus-tray presentation, orbit/vertical access, the radio interaction tests,
the unchanged gumball first-run/replay, and life-timer unit checks. Combined with
the three layout checks and visual case, all 28 targeted checks passed. See
`Logs/WorkshopDifficultyVerification.json` for the per-case results.

## APK

`Logs/UnscrewWonders-Difficulty-20261025.apk` built successfully with zero errors.
Its signing certificate matches the previous Workshop test app, and the copied
runtime source files match the working project. Install over the previous APK;
automatic installation has not been performed. Unfinished runs on the four
changed boards restart for the new layouts; completed-board records and lives persist.
