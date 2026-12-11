# Music Room and Seaside Workshop expansion

December 3, 2026: User approved six additional boards in each collection and this lineup. Current status on December 6: Violin, Trumpet, Harp, Clarinet and Music Box are phone-approved; the Harp fix is confirmed. Reel-to-Reel Recorder is implemented and under phone review. Fishing Reel is phone-approved as Seaside board 7. Ship’s Wheel is phone-approved as board 8. Anchor Winch is phone-approved as board 9. Marine Compass is phone-approved as board 10. Outboard Motor is phone-approved as board 11. Dockside Crane is implemented as board 12, passed 58 targeted checks and is ready for phone review.

| Board | Music Room | Seaside Workshop |
| --- | --- | --- |
| 7 | Violin | Fishing Reel |
| 8 | Trumpet | Ship’s Wheel |
| 9 | Harp | Anchor Winch |
| 10 | Clarinet | Marine Compass |
| 11 | Music Box | Outboard Motor |
| 12 | Reel-to-Reel Recorder | Dockside Crane |

## Violin implementation

Stable level ID: music-room-007. Board ID: violin. Registry number 49 is internal; the visible label is MUSIC BOARD 7.

The amber violin has four strings, ebony fingerboard, chin rest and tailpiece, maple bridge, open sound holes, a removable spruce belly, maple back, rib garland, neck, pegbox with tuning pegs, bass bar and soundpost bed. Twelve removable assemblies carry 108 screws. Rotation reveals back and side mounts; removing the belly exposes interior bracing. The recipe uses five colors across the board and the standard six replay palette permutations.

Completing Grand Piano unlocks Violin and preserves the original Seaside entry entitlement. Grand Piano’s Next button opens Violin. With Trumpet added, Violin’s Next button continues to Trumpet, then Harp; Harp returns to Music Room. Seaside remains available from Home. Existing stable IDs, completion keys and saved-run formats are retained. No planned boards are registered as playable.

## Automated verification

Nineteen final checks passed: Logs/ViolinFinalTests.xml (18) and Logs/ViolinFreshPlayerTests.xml (1).

- Phone pointer taps and tablet hint input each cleared all 108 screws with two free trays and no paid tray unlocks. Both runs resumed after removals 5 and 58, retaining the attempt and waiting rack.
- All 12 assemblies passed rendered-surface mount and screw-spacing audits.
- Actual completion buttons returned to Music Room with seven-of-seven status in the isolated test saves.
- Phone and tablet catalogs verified the Grand Piano gate, scrolled to the final card and entered Violin through the actual PLAY button. All six saved replay palettes matched live screw colors and hint order.
- Existing Seaside saved attempts and currency survived repeated progression migration. Ten existing Ticket Redemption progression checks and the original fresh-player unlock check passed.
- All eleven affected runtime files matched the test copy and Android builder byte for byte (Logs/ViolinCopyAudit.json).

Screenshots: docs/art/MusicRoom_Violin_Phone.png and MusicRoom_Violin_Tablet.png. The shelf thumbnail is rendered from the in-game model.

User phone testing passed: the violin plays well and is approved. Trumpet is the next authorized board. Android build and package verification are recorded separately in Logs/ViolinAndroidBuild.json and Logs/ViolinApkVerification.json when complete.


Android test APK: Logs/UnscrewWonders-Violin.apk, 84,825,892 bytes. Build succeeded with zero errors and 13 warnings. All 56 build scenes include Violin. Package, ARM64, API 36 target and signature verification passed; signing certificate matches previous test APKs. SHA-256: 4E1E401C411E882606044B470B9CD82C324427746ED7EC2CC4FBB93639496F7C. See Logs/ViolinValidation.json.


## Difficulty direction

User explicitly requires increasing difficulty as the collection advances. Compare each addition with its predecessor using physical access, competing colors, dependencies, route decisions and measured overflow pressure. Screw count alone is insufficient. Keep a verified route using two free trays and no bonuses; paid tools must remain optional. Record proof and get phone feedback before advancing to the next object.

Once an authored route reaches four waiting screws, later boards should increase dependency depth, competing local choices and planning across assemblies instead of requiring a fifth waiting screw or paid trays. The violin’s measured authored route peak is three; both trumpet routes peak at four. This is a difficulty design measure, with phone feedback still needed to judge the overall feel.


## Trumpet implementation

See [Music Room board 8: Trumpet](MUSIC_ROOM_BOARD8_TRUMPET.md). Stable ID music-room-008, internal registry number 50. Completing Violin unlocks Trumpet without changing the original Seaside frontier or existing saves. Music Room now has nine playable boards.


## Next difficulty mechanics

The user asked whether to introduce a sixth color or another challenge while authorizing Harp. Current recommendation: keep five colors for Harp and first increase layered physical access, use all five colors in each assembly, and validate both openings with two free trays and no bonuses. Treat a sixth color as a separate playtest decision because it changes unmatched-color pressure and phone readability; preserve existing palettes and saved attempts. Do not add it globally to approved boards.


## Harp implementation

See [Music Room board 9: Concert Harp](MUSIC_ROOM_BOARD9_HARP.md). Stable ID music-room-009, internal registry number 51. The staged pillar mechanism and five-color assemblies provide the next intended difficulty step while retaining the two-free-tray route. A sixth color is deferred to its own playtest rather than applied to approved content.


December 4, 2026: User reported thoroughly testing all current boards and deferred small issues to actual-user testing. The user confirmed the goal of twelve boards per collection and authorized Clarinet as Music Room board 10. No specific new Harp difficulty comparison or itemized issue list was supplied. Existing approved content stays preserved.


## Clarinet implementation

December 4, 2026: Clarinet is implemented as Music Room board 10 (music-room-010), passed 28 targeted checks and is ready for phone review. The user reported thoroughly testing all previous boards and deferred small issues to user testing. Music Room now has ten playable boards; Music Box and Reel-to-Reel Recorder remain planned for boards 11 and 12. See [Clarinet](MUSIC_ROOM_BOARD10_CLARINET.md).


## Music Box implementation

Music Box is implemented as Music Room board 11 (music-room-011), passed 36 targeted checks and is ready for phone review. User confirmed the Harp visibility fix and liked Clarinet. Music Room now has eleven playable boards; Reel-to-Reel Recorder remains planned as board 12. See [Music Box](MUSIC_ROOM_BOARD11_MUSIC_BOX.md).


## Music Room finale

December 4, 2026: Music Box is user-approved. Reel-to-Reel Recorder is implemented as Music Room board 12 (music-room-012) and in verification. Music Room now has twelve playable boards; the six Seaside additions remain planned. See [Recorder finale](MUSIC_ROOM_BOARD12_REEL_RECORDER.md).

Recorder finale verification complete: 41 targeted checks passed, both 180-screw live routes cleared with two free trays/no bonuses, and the signed Android test APK is ready at Logs/UnscrewWonders-ReelRecorder.apk. Music Room now has 12 playable boards. Recorder human phone approval remains pending. Seaside still has six playable boards, with six additions remaining under the agreed twelve-per-collection plan. See MUSIC_ROOM_BOARD12_REEL_RECORDER.md.


December 4 planning update: the user is testing Recorder on their phone. The approved six Seaside objects are retained; detailed proposed difficulty progression and adjustable screw budgets are recorded in SEASIDE_WORKSHOP_BOARDS7_12_PLAN.md. Implementation has not started.



December 5 Fishing Reel handoff: all 23 targeted checks passed, both 144-screw live clears succeeded with two free trays and no bonuses, and the signed APK is ready at Logs/UnscrewWonders-FishingReel.apk. Seaside has seven playable boards. Fishing Reel and Recorder human phone approvals remain pending. See SEASIDE_BOARD7_FISHING_REEL.md.




December 5 Ship’s Wheel handoff: Fishing Reel is phone-approved. Ship’s Wheel has 153 screws across 17 assemblies, passed 30 unique targeted checks and both free-tray live clears, and has a verified APK at Logs/UnscrewWonders-ShipsWheel.apk. Seaside now has eight playable boards. Wheel and Recorder human phone approvals remain pending; boards 9–12 remain planned. See SEASIDE_BOARD8_SHIPS_WHEEL.md.


December 6 Anchor Winch handoff: Ship’s Wheel is phone-approved. Anchor Winch has 162 screws across 18 assemblies, passed 37 unique targeted checks and both free-tray live clears, and has a verified APK at Logs/UnscrewWonders-AnchorWinch.apk. Seaside has nine playable boards. Winch and Recorder human phone approvals remain pending; Marine Compass, Outboard Motor and Dockside Crane remain planned. See SEASIDE_BOARD9_ANCHOR_WINCH.md.


December 6 Marine Compass handoff: Anchor Winch is phone-approved. Marine Compass has 171 screws across 19 assemblies, passed 44 unique targeted checks and both free-tray live clears, and has a verified APK at Logs/UnscrewWonders-MarineCompass.apk. Seaside has ten playable boards. Compass and Recorder human phone approvals remain pending. Outboard Motor and Dockside Crane remain planned. See SEASIDE_BOARD10_MARINE_COMPASS.md.


December 6 Outboard Motor handoff: Marine Compass is phone-approved. Outboard Motor has 180 screws across 20 assemblies, passed 51 unique targeted checks and both free-tray live clears, and has a verified APK at Logs/UnscrewWonders-OutboardMotor.apk. Seaside has eleven playable boards. Motor and Recorder human phone approvals remain pending. Dockside Crane remains planned. See SEASIDE_BOARD11_OUTBOARD_MOTOR.md.


December 6 Dockside Crane handoff: all five collections now have twelve playable boards, for sixty total. Outboard Motor is phone-approved. Dockside Crane has 189 screws across 21 assemblies, passed 58 unique targeted checks and both free-tray live clears, and has a verified APK at `Logs/UnscrewWonders-DocksideCrane.apk`. Dockside Crane and Reel-to-Reel Recorder human phone approvals remain pending. See `SEASIDE_BOARD12_DOCKSIDE_CRANE.md`. Earlier dated handoff notes describe their status at that time.
