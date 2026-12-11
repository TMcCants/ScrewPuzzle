# Level 30 — Grand Piano

User approved Saxophone testing and requested Grand Piano next with mixed screw colors and more planning. Preserve the opening and all 29 approved boards.

## Instrument and puzzle

Ebony grand piano with a curved asymmetric wing rim, raised polished lid and prop, ivory/ebony keyboard, gold fallboard lettering, open brass harp casting, copper/steel strings, maple soundboard, felt hammers/dampers, tapered legs/brass casters and a three-pedal lyre. The lid, fallboard, string frame and action are actual removable parts. Existing Music Room backdrop/score and approved HUD are retained.

144 mesh-seated screws across fifteen assemblies: lid 12, fallboard 12, harp frame 12, key action 12, rim/case 12, keyboard 12, bass strings 9, treble strings 9, hammer rail 9, pedal lyre 9, front legs 9, rear leg 9, damper rail 6, pedal trapwork 6 and soundboard 6. The broad instrument supplies the surface area rather than crowding small components. Base counts are red/blue/green 30 each and yellow/purple 27 each; replay palettes relabel screws/orders together. There are 48 three-screw orders. Three matching pairs remain across 188 audited spatial neighbors, with at least four colors per assembly.

Lid-first and fallboard-first routes each use two free trays, no tools and at most four of five overflow holes. Both opening assemblies have eight starting-color screws and four waiting-color screws. Other fully exposed assemblies require at least five non-starting screws. The harp/action banks provide the next matches; later choices involve strings/soundboard, hammer/damper rails, keyboard/case, legs and lyre/trapwork. Both preferred-hint variants also have simulated complete routes. Only rendered parts and screws block extraction; no invisible covers, cages or peeking.

Stable ID music-room-006 follows Saxophone and completes the planned six-board Music Room. Even seeds prefer lid-first hints and odd seeds fallboard-first. Six saved palette meanings are stable. Existing attempt persistence, journal, inventory, prices, rewards, lives and five-default/eight-maximum overflow behavior remain unchanged. New installs/Build and Run include all 36 scenes.

## Verification

Surface mounts, spacing, physical dependencies, both routes, collection/progression registration and six palette simulations passed. All 18 distinct targeted checks passed (Logs/GrandPianoValidation.json): four complete Grand Piano campaign/replay clears on phone/tablet, all six live saved palettes, zero-move/mid-game resume, swipe-to-visible locked/unlocked PLAY, rescue/retry, tools/expanded trays with saved/reset states, two approved Saxophone clears and shared Home/navigation/music/inventory checks across all 30 boards. Human device testing remains pending.

The initial geometry audit found two pedal mounts too close, and lower fallboard bolts behind the case edge. The pedal mounting positions were separated and the fallboard moved forward above the keys so both intended openings are physically free. A harp mount was moved inside the raised lid's projection. Geometry was re-audited before authoring the final recipe.

## Internal Android build

Logs/UnscrewWonders-GrandPiano.apk: 67,389,797 bytes; package com.lunyxinteractivestudios.screwpuzzle, version 0.9.0/code 6, ARM64, API 25/36 and all 36 scenes. Build succeeded with zero errors and thirteen existing warnings (twelve SDK remote-manifest messages and one OnMouse performance advisory). Signature verified against the existing Android debug certificate. SHA-256: 04F123179FE3011BF4C00BAA8D3416F8E8D09D353A08A8667DCA3BAE102B0233.

Preservation: 569/574 baseline files unchanged; only five shared registration/bootstrap/HUD files changed. All 302 non-meta files under Scripts, Resources and Scenes match both isolated test copies and the builder. See Logs/GrandPianoPreservation.json and Logs/GrandPianoCopyAudit.json.

## Device check

1. Update without uninstalling; after Saxophone, scroll down in Music Room to Grand Piano or use Next Level.
2. Rotate around the lid, keyboard, legs, underside and pedals. Check readable colors, seated screws and comfortable taps.
3. Try lid-first and fallboard-first planning with two free trays. Judge the strings/action reveals and later rack choices.
4. Leave/resume with waiting screws, use bonuses, retry and complete. Confirm return to Music Room, replay rewards and the unchanged approved opening/boards.

November 20, 2026 — User reported testing passed and approved Grand Piano. The Music Room collection polish preserves its model, screw positions, colors and recipe, and the opening remains unchanged.

## December 10 board-review visibility correction

Inner string-bank bolts now mount on exposed supported tuning rails instead of sitting behind decorative hammer shanks. Harp, lid, lower action and case-edge mounting positions also clear unintended overlaps. Curved case heads follow the real surface normal. All 144 screw IDs/colors, 15 assemblies and solution recipes are preserved. This source change is held for the user's consolidated review release; no new Android build was produced.

New regression coverage checks five samples across every accessible head against rendered geometry on both routes, including colliderless decoration, plus actual gameplay/resume and mounting geometry checks. Final results are recorded separately after completion.

Targeted validation: rendered interior visibility audit passed with zero findings on both routes; geometry/mounts passed with 144 screws, 15 assemblies and preserved color-mixing quality; the complete normal-tap phone campaign passed, including saved resume. Results: Logs/GrandPianoInteriorFinalTests.xml (3 passed; alternate-route gameplay also completed, but its fresh-wallet reward assertion incorrectly expected a replay reward). The wallet tracks rewarded levels separately from the completion flag used to select a palette; this fixture correctly earns the first-clear reward. The assertion is corrected and being rerun independently. Preview: Logs/GrandPiano-ExposedInterior-Detail.png.

Final alternate-route rerun passed (Logs/GrandPianoAlternateFinalTests.xml). Together with the three passing checks in Logs/GrandPianoInteriorFinalTests.xml, all four targeted checks now pass: rendered visibility, geometry, native phone taps/resume/completion, and alternate-route resume/completion/reward. Device verification awaits the combined release.
