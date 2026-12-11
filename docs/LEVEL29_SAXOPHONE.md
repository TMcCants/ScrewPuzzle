# Level 29 — Saxophone

User approved Accordion testing and requested Saxophone next, with mixed screw colors and more planning. The opening and all 28 approved boards are preserved.

## Instrument and puzzle

A brass alto saxophone with a tapered hollow body, swept U bow, curved neck, black mouthpiece and reed, flared open bell/rolled lip, pearl key cups, brass hinge banks, chrome linkages, palm keys, octave saddle and bell brace. Actual tone holes expose the linkage mounts after the key cups and banks come off. Existing Music Room backdrop and score remain in use.

126 flush screws across fourteen assemblies: upper cups 9, lower cups 9, upper bank 12, lower bank 12, bell 12, body 12, neck 9, bow 9, upper linkage 9, lower linkage 9, octave saddle 6, bell brace 6, palm keys 6 and bow spring 6. In the base palette, blue and purple have 27 screws each and red/yellow/green have 24; saved replay palettes relabel screws and orders together. There are 42 three-screw orders. Seven matching spatial pairs remain across 247 nearby pairs; every assembly includes at least four colors. Contrast shadow/ivory rims keep yellow readable against brass.

Upper-first and lower-first authored routes both use two free trays, no tools and at most four of five overflow holes. Each opening cup assembly has five starting-color screws and four waiting-color screws. Other completely exposed assemblies require at least five non-starting screws. The first hidden hinge bank supplies the next matches. Subsequent bell, neck/octave, body, bow and linkage choices reward rotating and managing overflow. Both preferred-hint variants have also been simulated to completion. All obstructions come from actual rendered parts and screws; no invisible locks, added cages or peeking.

Stable ID music-room-005 follows Accordion. Even saved seeds prefer upper-first hints and odd seeds lower-first. Six saved color variants retain their meanings. Attempt state, waiting screws, tool effects and expanded trays use the existing persistence/journal system. Economy, lives, stock and five-default/eight-maximum overflow limits are unchanged.

## Verification

Surface seating, spacing, dependency topology and route geometry passed. All 18 distinct targeted checks passed using the latest result per case (Logs/SaxophoneValidation.json). Coverage includes four complete Saxophone campaign/replay clears on phone/tablet, all six live saved palettes, zero-move/mid-game resume, swipe-to-visible locked/unlocked PLAY, rescue/retry, tools/expanded trays and their saved/reset states, two approved Accordion clears, and shared Home/navigation/music/inventory checks across all 29 boards. Human device testing remains pending.

The first surface audit caught a mouthpiece fastener touching decorative reed geometry; it was moved to the actual ligature center. Bell cross sections now follow the local bend so the rolled lip seats on the opening. A copied palette-count assertion was updated to follow replay color relabeling rather than assuming blue always retains the larger count. The fifth Music Room card needs the existing list to scroll; the navigation fixture now performs a real UI drag before raycasting and tapping PLAY. The game selector/layout did not need modification.

## Internal Android build

Logs/UnscrewWonders-Saxophone.apk: 67,302,007 bytes; package com.lunyxinteractivestudios.screwpuzzle, version 0.9.0/code 6, ARM64, API 25/36 and all 35 scenes. Build succeeded with zero errors and thirteen warnings (the existing OnMouse performance advisory plus twelve SDK remote-manifest messages). Signature verified against the existing Android debug certificate. SHA-256: CED1B993D013E9E1DB27F1672FE8C64A48D4BF9103B1884FBAA9C5B3DFE93D4B.

Preservation: 559/564 baseline files unchanged; only five shared registration/bootstrap/HUD files changed. All 297 non-meta files under Scripts, Resources and Scenes match both isolated test copies and the builder. See Logs/SaxophonePreservation.json and Logs/SaxophoneCopyAudit.json.

## Device check

1. Update without uninstalling; after Accordion, scroll down in Music Room to Saxophone or use Next Level.
2. Inspect the bell rim, mouthpiece, key cups, rear octave mechanism and bow. Check flush screws, reachable taps and yellow contrast.
3. Try upper-first/lower-first planning with two free trays, then replay/hints. Judge the later bell, body and bow choices.
4. Leave/resume with waiting screws; try tools/extra trays, retry and complete. Confirm the approved opening and boards still behave correctly.

November 20, 2026 — User reported all testing passed and approved Saxophone. Grand Piano is Level 30; the Saxophone model, screw positions, recipe and opening are unchanged.
