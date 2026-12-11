# Challenge Lab: five-color prototype

An optional test cabinet in Vintage Arcade compares a denser puzzle with the approved campaign. It is not Level 20: the campaign still has 19 levels. The Radio, opening screen, existing board models, artwork and music remain unchanged.

## Play

Install [the test APK](../Logs/UnscrewWonders-ChallengeLab45.apk) over the existing app, then open Vintage Arcade → Challenge Lab → Try Prototype. Vintage Arcade must already be unlocked by completing Level 18. Completed experiments offer Replay; unfinished attempts offer Resume.

The larger cabinet has 45 screws across 15 assemblies: nine each of red, blue, yellow, green and the new purple. Five playable faces—front, left, right, back and top—each contain three removable layers and nine screws. Each layer physically covers the next on that face. Players must rotate the cabinet and plan colors across faces. Blocking comes from physical geometry.

There are still two free trays and five waiting holes. A verified solution reaches four occupied waiting holes without opening a bonus tray; this is an observed route, not a proven minimum. Filling all five ends the attempt and costs one life. The existing five-life cap and 15-minute recovery remain in place.

Prototype completion and saved attempts are separate from campaign progress. Playing it does not replace the normal Home Continue destination. Purple was appended as color ID 4, preserving existing color IDs.

## Phone test checklist

- Try different starting sections. Does choosing a route feel meaningful?
- Check that all five colors, especially purple, are clear against the cabinet.
- Play with the two free trays. Report whether the challenge feels satisfying or repetitive.
- Leave with screws in the rack and resume; verify the exact attempt returns.
- Fill all five waiting holes: the attempt should end and deduct one life once.
- Finish and replay. Confirm normal campaign progress and another saved board remain intact.

## Evidence

The prototype has automated checks for physical blocking through a complete solution on phone and tablet layouts, color totals, tray routing, save/resume, loss/retry, pointer navigation and campaign isolation. Final regression results are recorded in `Logs/Challenge45Verification.json`. Real-device feedback is pending.

![Cabinet](art/ChallengeLab45_Phone.png)

![Purple tray](art/ChallengeLab45_Purple.png)

![Optional selector card](art/ChallengeLab45_Arcade.png)

Final validation: 109/109 regression tests and 2/2 visual checks passed. APK signing verified; build cache matches current runtime source. Device testing remains pending.

Spacing revision: panel screws now use triangular edge placements with staggered inner layers. Joystick and circuit details moved clear of fasteners. All eight targeted checks passed, including full phone/tablet tap solutions and rendered playthrough. Updated APK: Logs/UnscrewWonders-ChallengeLab45-Spaced.apk.

## Toy-focused HUD trial

Challenge Lab alone now uses a four-bin row at the top, with color rims and three visible screw sockets instead of color names or per-bin counters. Five compact waiting holes sit below. A larger cabinet occupies the central play space, with a vertical zoom slider on the left and a reset-view icon above it.

The gear opens Settings containing SFX, Music, Restart and How to Play. The back arrow and the loss/completion exit return to Home. Lives and their recovery countdown remain on Home; the gameplay badge is hidden. Existing save/resume and five-color puzzle rules are unchanged. Approved campaign boards continue using their previous layout pending device approval of this trial.

Phone checks: tray colors and holes are readable; screws animate into the right socket; gear and audio toggles work; vertical zoom and reset work; Back saves and opens Home; lives are visible there; reopening the prototype restores the same attempt. Test rotation and zoom on a small phone before approving a wider rollout.

![Toy-focused phone layout](art/ChallengeLab45_ToyFocused.png)

![Gameplay Settings](art/ChallengeLab45_Settings.png)

Toy-focused APK: [UnscrewWonders-ChallengeLab-ToyFocused.apk](../Logs/UnscrewWonders-ChallengeLab-ToyFocused.apk). Targeted verification passed 9/9 checks, including the full rendered solution, phone/tablet taps, audio toggles, Home navigation and save/resume. APK signature verified against the existing test signing certificate. Runtime source hashes match the isolated build cache. Physical-device review is pending.

Final toy-focused verification: 110/110 regression checks and 1/1 final rendered-playthrough check passed. APK ready for device review.

## All-sides iteration (current)

The cabinet is framed slightly smaller to leave side margins for future offers. The vertical zoom control now sits at the lower-left beneath the toy. A short drag-to-turn cue disappears after a rotation gesture. No offers or monetization have been added.

The 45 screws are evenly distributed across front, left, right, rear and top: nine per face in three physically stacked removable panels. Colors remain balanced at nine each, with the same two free trays and five waiting holes. The prototype's solution and cover data were updated to match these real panels. Hints can turn to another face; ordinary dragging reveals those same screws. Rear screws cannot be tapped through the cabinet.

This geometry changes the prototype save signature, so an unfinished attempt from an earlier Challenge Lab build restarts. Campaign saves, approved boards, opening screen and normal collection progress remain unchanged.

Device checklist: notice and find the side screws without Hint; turn fully around to the back; tilt to see the top; complete using two free trays; check lower-left zoom/reset and compact tray readability; leave and resume a new attempt; verify another campaign save remains intact.

All-sides validation: complete phone/tablet tap solutions, balanced colors, physical cover audit at each move, rack/life loss, resume/replay, compact Settings/Home controls and rendered gameplay passed. Manual drag and rear-occlusion verification also passed after fixing a test-only Unity domain-reload setup issue. There are ten distinct passing targeted checks across the final and repaired focused runs. APK signing verified and runtime source hashes match the build cache. No existing approved art or scenes changed.

[Download all-sides test APK](../Logs/UnscrewWonders-ChallengeLab-AllSides.apk)

![All-sides opening view](art/ChallengeLab45_AllSides.png)

![Rear face](art/ChallengeLab45_Back.png)

![Top face](art/ChallengeLab45_Top.png)

Rounded tray polish: compact tray rims, interiors, shadows and bonus lids now use a larger corner radius. Toy framing and layout are unchanged. Rendered full-playthrough check passed (Logs/ChallengeRoundedTrays.xml). Preview: docs/art/ChallengeLab45_RoundedTrays.png.
