# Guided first-board tutorial

The Radio (`toy-shop-001`) now has a visible, non-blocking four-step lesson:

1. Drag the Radio at least 20 degrees.
2. Tap an accessible screw matching an open tray. A pulsing ring follows a visible eligible screw; it never rotates the model for the player or makes a blocked screw available.
3. Clear a three-screw match in a tray.
4. Read the goal (clear every screw and uncover hidden layers), then choose LET'S PLAY.

SKIP is available throughout. The lesson shows automatically only on the Radio and only while the existing tutorial preference is unfinished. Completion or Skip stores the existing `ScrewPuzzle.Workshop3D.Tutorial.v1` preference, preserving prior players' settings and cloud-save compatibility.

Replay: Home > Settings > How to Play > PLAY GUIDED TUTORIAL. This opens the Radio's saved attempt and restarts the lesson without resetting its screws, progression, inventory, coins or attempt identity. Returning to other boards does not start the lesson.

The tutorial card and highlight do not intercept model taps or drags; only Skip and LET'S PLAY consume input. The compact one-line coaching is hidden while the card is active. The tutorial is independent of the collapsible Help panel and its timeout. It uses actual puzzle counts and rotation events; it never removes screws, clears trays, grants items, completes a board or changes ad/bonus behavior.

Validation includes real action-driven progression, Skip persistence, no tutorial on other boards, replay through Settings with existing Radio progress, phone/tablet screenshots, and the Phone label rendering regression. Results: Logs/GuidedTutorialTests.xml and Logs/GuidedTutorialFinalTests.xml.

Version 11 (0.9.5) includes this tutorial and the previously verified front-only Phone number fix. The Clock report still needs the tester's board/level identification. No Clock model has been guessed or changed.

All 4 initial tutorial/Phone checks passed; the final highlighted-screw tap test also passed. Phone and tablet screenshots were visually inspected.

Version 11 Android bundle built successfully (0 errors). Signature, package/version, billing/AD_ID permissions, non-development configuration and native 16 KB alignment checks passed in Logs/TutorialVerification.json.

Version 12 (0.9.6): replaces the cream tutorial panel with an opaque dark teal backing, cream body text, gold step heading and outline, and a shadow. Text is slightly larger; LET'S PLAY is gold with dark lettering. Panel position, puzzle input, steps, Skip and replay behavior remain intact.

Version 12 phone/tablet previews were visually checked and both existing tutorial UI tests passed (Logs/TutorialContrastTests.xml). Final source matches the isolated Android builder.
