# Toy Shop difficulty baseline

This pass adds a learning goal to each shop card and board-specific help. It keeps the current layouts as a baseline for Lundyn's next playthrough. No ads, purchases or boosters are needed to complete these boards.

| Order | Toy | Screws / assemblies | Learning goal | What to observe |
| --- | --- | --- | --- | --- |
| 1 | Radio | 18 / 6 | Match colors | Does matching and releasing a panel make sense without coaching? |
| 2 | Race car | 15 / 5 | Explore | Does she find the roof and underside screws and use rotation comfortably? |
| 3 | Robot | 18 / 6 | Plan ahead | Does she anticipate the chest and core layers? |
| 4 | Train | 27 / 9 | Make space | Does she deliberately save rack spaces and complete tray orders? |
| 5 | Airplane | 27 / 9 | Peel layers | Does she plan across successive assemblies instead of hunting for a tappable screw? |
| 6 | Gumball machine | 27 / 9 | Rack challenge | Does she understand the two required storage stages and then unscrew the three gumballs? |

## What the current code establishes

- Train and airplane share the same randomized layout family. Their physical shapes differ, but the airplane is not yet a proven increase in logical difficulty.
- That shared family has a solution without holding-rack storage. Storage is an option on those boards, not a forced lesson.
- Gumball requires at least two storage spaces and remains solvable with the two free trays. Its three gumballs add nine screws, but screw count alone does not establish difficulty.
- Replay changes colors (and physical sockets for train/airplane), so label first attempts and replays separately.
- Zoom is available throughout. Missed taps, obscured screws and poor color contrast are usability findings, not successful difficulty.

## First pass

Use the two free trays, allow zoom and rotation, and avoid coaching unless she asks. Start timing at the first interaction and stop at the celebration; exclude interruptions. If she stops or uses a hint, record it rather than forcing a repeat. A phone stopwatch and these notes are sufficient; no new account or telemetry is required.

| Toy | First attempt / replay | Active time | Restarts | Hints | Highest rack use (0–5) | Fun (1–5) | Confusing or frustrating moment |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Radio | | | | | | | |
| Race car | | | | | | | |
| Robot | | | | | | | |
| Train | | | | | | | |
| Airplane | | | | | | | |
| Gumball | | | | | | | |

After each board ask: **What made you pause—choosing a move, finding a screw, or getting the tap to register?** Also note whether the next tray and automatic rack transfers made sense.

## Tuning decisions after this pass

1. Fix any input or visibility blocker before using its completion time to judge difficulty. General screw visibility remains on the final-refinement list; a blocker comes first.
2. Keep radio/car welcoming. If either causes confusion, simplify the introduction or layout rather than adding more instructions.
3. If robot/train require no planning, introduce a small verified storage decision on one board at a time.
4. Give airplane a distinct layout only after comparing its results with train. A modest storage requirement is a candidate, not yet implemented.
5. Adjust gumball according to whether the rack creates satisfying choices or merely forces an obvious sequence.
6. Verify every changed layout with two free trays, then repeat only the affected board before expanding scope.

Send back the six rows or a short account of where she hesitated. These observations will drive the first mechanical balancing pass. Screw layouts, tray orders and saved-run signatures are unchanged by this learning-guide update.

## Validation and build

- All five selected baseline checks passed in `Logs/progression-baseline.xml`, including 1,000 train/airplane seeds, the exhaustive family audit, gumball storage requirements, original-toy playthroughs and the phone-size shop preview.
- All three gumball regression checks passed in `Logs/progression-gumball.xml`, including normal door/crank taps, completion, resume/replay and the corrected pink/mint/lavender lock messages.
- Android build: `Logs/UnscrewWonders-LearningPass.apk` (successful build log: `Logs/learning-pass-android.log`). Install over the existing Workshop test app. It has not been installed automatically or published to GitHub.
