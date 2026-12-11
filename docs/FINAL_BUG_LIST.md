# Unscrew Wonders: final bug list

Started December 6, 2026. Source inspection is not a fresh gameplay test. Configuration findings are tracked separately in `GOOGLE_PLAY_LAUNCH_AUDIT.md`.

## Reported issues and sign-offs

| ID | Status | Report / next evidence |
| --- | --- | --- |
| BUG-001 | Awaiting details; severity unassigned | The user previously found small issues across tested boards. Board names, reproduction steps and actual/expected behavior have not yet been supplied. Do not invent defects or mark this closed. Request each board and what happened; reproduce before assigning a fix. |
| NAME-001 | App name verified; reported location awaiting clarification | Confirmed spelling **Unscrew Wonders**. Unity product name, build-menu name and current APK label match. User could not change a name somewhere; determine whether it is a chat, installed app or Console field. No restart/deletion needed. |
| HARP-001 | Fixed; preserve regression | Last-row screws were obscured by a cap. User confirmed the fix earlier; all three Harp visibility/legacy-save cases passed in `Logs/DocksideCraneGeometryPaletteTests.xml`. Do not redesign the fixed board. |
| SIGNOFF-001 | Approved | Dockside Crane phone review: plays well and feels harder than Outboard Motor. User confirmation December 6, 2026. |
| SIGNOFF-002 | Explicit approval unrecorded | Reel-to-Reel Recorder: earlier message said phone testing was beginning. Ask for its outcome when collecting final feedback; not evidence of a defect. |

## Severity and closure

- P0: crash/freeze, lost saves, impossible board, missing/duplicate paid delivery. Block wider testing/release until fixed and verified.
- P1: inaccessible/obscured screws, unreliable taps/navigation, wrong rewards/lives or broken resume. Fix before a general gameplay beta.
- P2: cosmetic/readability/polish with a usable workaround. Review and schedule; do not let this hide a P1 interaction problem.

For each real issue record board/device/OS, reproduction steps, expected and actual result, frequency, severity, fix and verification. Keep speculative checks out of the confirmed-defect count. As of this audit, no newly reproduced gameplay defect has been established; BUG-001 remains open pending details.

## Candidate regression checklist (not yet executed)

- Fresh install: name/icon, opening, Radio coaching and realistic starting wallet/tool stock.
- Progression: five collections of twelve, unlocks, Home/Back/Next/Replay and end-of-content states.
- Every shipping board: readable and tappable front/rear/side/top screws, no dependency cycles, a free-tray completion route.
- Save/resume: full rack, tool use, completion, background, force-stop, relaunch and exactly-once rewards.
- Lives/economy: cap/refill, first clears/replays, inventory spending, gifts, failure/cancel and offline behavior.
- Ads if included: sample IDs, earned/early-close/failure/offline, audio/input recovery and durable single delivery.
- Play install/update: release signing, version code, 16 KB compatibility, fresh and existing saves under an explicit migration plan.
- Devices: safe areas, portrait/tablet layout, sustained performance/heat/loading on representative available phones.
