# Level 27 — Drum Kit

User approved Guitar testing and requested Drum Kit next in Music Room, preserving the opening and all 26 approved board designs.

## Board and planning

Cherry-red bass drum, snare, rack tom and floor tom, ivory skins/chrome tension hoops, a brass hi-hat pair and crash cymbal, chrome tripod stands and a rear kick pedal/beater. The shells are hollow meshes with inner mounting beds, a snare strainer, tom tension frame and pedal return spring. Existing Music Room art/music and approved layout are retained.

135 mesh-seated screws across fifteen assemblies: snare head 9, rack head 9, floor head 12, bass front 12, bass rear 12, bass shell 15, snare shell 9, rack shell 9, floor shell 12, hi-hat stand 6, crash stand 6, kick pedal 9, snare strainer 6, tom tension 6 and pedal spring 3. Each color has exactly 27 screws and nine three-screw orders. Four matching spatial neighbors remain across 148 audited pairs; parts with enough area mix at least four colors, while the small three-bolt spring bed uses three.

Two authored routes let the player begin with the snare or rack-tom head. Both opening heads have five starting-color fasteners and four waiting-color fasteners. Inner shell mounts provide the next matches. Other initially removable assemblies require more than four non-starting screws. Only eight opening yellow matches are initially free; beginning blue matches must be chosen with the intended drum in mind. Both complete routes use two free color trays, no bonuses and peak at four occupied overflow holes.

Heads reveal inner shell mounts, then the strainer/tension frame. The crash cymbal naturally covers part of the floor head; bass front/rear access and the kick pedal supply later choices. No arbitrary screw locks, added cages or peeking. The physical geometry was adjusted to eliminate a bass/floor-tom cycle, and two pedal fasteners were separated before authoring.

## Progress and persistence

Stable ID music-room-003, Level 27 after Guitar. Existing Level 26 winners unlock it automatically. Music Room has three released cards; future levels are roadmap entries, not placeholders. Normal Build and Run and internal APK contain all 33 scenes.

Six saved palette variants relabel screws/orders together. Even seeds use snare-first preferred hints; odd seeds use rack-tom-first preferred hints. Unfinished attempts retain seed, colors, removed screws, waiting screws, tools and extra trays. Prices, 15/3 coin rewards, persistent inventory, lives and five default/eight maximum overflow holes are unchanged.

## Verification

All 18 distinct targeted checks passed using the latest result for each case (Logs/DrumKitValidation.json). Includes mounts/spacing, both physical routes, opening counts, six live palettes, four complete phone/tablet campaign and replay routes, zero-move/mid-game resume, retry, tools, actual locked/unlocked PLAY, two approved Guitar clears, and shared Home/navigation/inventory/music checks. Human device testing remains pending.

Preservation audit: 539/544 baseline runtime/resource/scene files are unchanged; only five shared registration/bootstrap/HUD files changed. All 287 non-meta files under Scripts, Resources and Scenes match both isolated test copies and the Android builder. Opening artwork and every approved board model, recipe and scene are unchanged. See Logs/DrumKitPreservation.json and Logs/DrumKitCopyAudit.json.

Signed internal APK: Logs/UnscrewWonders-DrumKit.apk, 66,890,555 bytes; package com.lunyxinteractivestudios.screwpuzzle, version 0.9.0/code 6, ARM64, API 25/36, all 33 scenes. Signature verified against the existing Android debug certificate. Build succeeded with zero errors and twelve SDK remote-manifest warnings. SHA-256: DAC03D23903C4B3961F0AC2DCC29975F38535369252FD1D24352C4D0F4B10EF0.

The geometry audit initially found a tight pedal pair and a bass/floor-shell cycle. The pedal positions were separated, the floor tom/crash were spaced apart, and the floor-shell lugs were angled upward so their real removal paths clear neighboring drums. A copied completion assertion was corrected from twelve to fifteen released assemblies. Full phone testing also caught and corrected replay palette application and rotation framing. The music fixture now explicitly restores focus, and the tablet fixture restores/verifies its fixed resolution after entering Play mode; these address test-window state without altering approved music or boards.

## Device check

1. Update without uninstalling; complete Guitar, then open Music Room → Drum Kit or Next Level.
2. Rotate around the rims, cymbal mounts, rear bass head and kick pedal. Check readable colors, flush screws and comfortable taps.
3. Plan a snare-first or rack-tom-first opening with two free trays. Try replay and hints; judge the later floor/bass/pedal choices.
4. Leave/resume with waiting screws, use tools/expanded overflow, then retry and complete. Confirm the opening and approved boards are preserved.

November 20, 2026 — User reported testing passed and approved Drum Kit. Accordion is Level 28; the Drum Kit model, positions, colors, recipe and opening remain unchanged.
