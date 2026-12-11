# Harp final-row visibility fix

December 4, 2026. The user reported that a cap hides the harp's last row of screws and requested an immediate fix.

## Cause and correction

The tuning gears had a 0.055-unit center opening around a roughly 0.097-unit colored screw-head radius. The pedal action cams also had effectively closed centers. The colored heads were mounted on the beds behind those caps. Center-only accessibility and flush-mount checks did not catch the surrounding rendered caps covering the colored face.

The fix enlarges both center openings to 0.135 units while retaining their outer diameter, thickness, location and mounting beds. Screw names, counts, colors, tray orders, recipes and board IDs are retained. The only changed pre-existing source file is WorkshopHarpBoard.cs, with two geometry parameter changes.

## Regression coverage

A new test samples eight points around each exposed colored face on all twelve tuning-gear screws and nine pedal-mechanism screws. It confirmed the original occlusion and covers phone and tablet layouts. Existing geometry/route, full-clear and control checks are included. A checkpoint fixture records an 86-removal attempt with the original cap-build save signature to verify resume compatibility.

All 11 final targeted checks passed in Logs/HarpCapFixFinalTests.xml, including:

- Phone and tablet visibility: eight colored-face samples on all twelve tuning-gear and nine pedal-mechanism screws (336 checks).
- A checkpoint saved with the original cap-build signature resumed all 86 removals with the same attempt ID and palette.
- All 135 screw mounts and colors remain unchanged (maximum numerical position difference 0.00000073 units); the saved-run signature is byte-identical.
- Both 135-screw live clears completed using two free trays, no bonuses and no lives lost, including mid-board resume and actual Next navigation to Clarinet.
- Existing geometry, authored routes and phone/tablet controls checks passed.

Preservation audit: 1,474 of 1,475 baseline asset/settings files are unchanged. WorkshopHarpBoard.cs is the sole changed pre-existing file. Reversing only the two aperture parameters reproduces its original hash exactly. Test and builder copies match the fixed source. New regression tests, a pre-fix save fixture and documentation were added.

Android test APK: Logs/UnscrewWonders-HarpVisibilityFix.apk, 85,227,798 bytes. Build succeeded with zero errors and 13 existing toolchain warnings; 59 scenes include Clarinet. Package, ARM64, API 36 target and signature verification passed; the certificate matches the prior Clarinet APK. SHA-256: AFB1D4F6666DD8D1A073163C5E8FB252198BDDE0444C0C74A82DE351F52DBA83.

See Logs/HarpCapFixValidation.json. Before/after screenshots: docs/art/Harp_FinalRow_Before.png, Harp_FinalRow_After.png and Harp_FinalRow_Tablet_After.png. Human phone retesting is pending.


December 4, 2026: User confirmed the harp issue is fixed, likes the clarinet and authorized Music Box as board 11.
