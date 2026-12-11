# Toy zoom

Every toy now has a zoom slider above the holding rack, from 70% to 160%. Drag right to inspect screws and left to see more of the toy. RESET beside the slider restores 100%; Reset View and Restart also restore 100%. Opening another board starts at 100%.

The camera magnification changes around the toy's existing screen position. The trays, rack and buttons retain their size. At high zoom, parts of the toy may extend outside the playing area; zoom out to bring them back into view.

Phone check:

1. On each toy, move the slider left and right. The toy should change size without rotating or removing a screw.
2. Zoom in on small screws and tap normally. Rotate to inspect the back, top and underside.
3. Zoom out until the whole toy is visible. Confirm the slider and rack remain easy to reach.
4. Tap RESET beside the slider, then try Reset View and Restart. Each should return zoom to 100%.
5. Check both the unfolded Z Flip7 inner display and the larger Z Fold7 display.

Build a fresh APK through **Tools > ScrewPuzzle > Build 3D Workshop Android Test**. Earlier APKs do not include zoom or the expanded 27-screw gumball level.

Validation: all six selected Unity cases passed (`Logs/zoom.xml`), covering the six-board zoom controls, full original-toy playthroughs, gumball playthrough/replay and storage requirements, and rendered layout. The final handle-size correction and 1080 × 2520 Android preview both passed their rerun (`Logs/zoom-final.xml`). Physical-phone testing remains pending.

The Android build succeeded (`Logs/zoom-android.log`). Ready-to-install APK: `Logs/UnscrewWonders-Zoom.apk`. It includes the 27-screw gumball expansion and has not been installed automatically. An unfinished gumball run from the old layout restarts because its screw layout changed; the other toys' layouts are unchanged.
